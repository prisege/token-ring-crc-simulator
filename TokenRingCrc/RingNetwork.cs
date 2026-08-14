using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TokenRingCrc
{
    public class RingNetwork
    {
        private readonly List<Node> _nodes = new List<Node>();
        private readonly List<Task> _nodeTasks = new List<Task>();
        private readonly Random _random = new Random();
        private readonly object _consoleLock = new object();

        private readonly int _faultyFromNodeId;
        private readonly int _faultyToNodeId;
        private readonly double _corruptionProbability;

        private readonly CancellationTokenSource _internalStopCts = new CancellationTokenSource();

        private volatile bool _isStopping = false;
        private int _totalRequests = 0;
        private int _completedRequests = 0;
        private int _nextRequestId = 0;

        public IReadOnlyList<Node> Nodes => _nodes;
        public CancellationToken StopToken => _internalStopCts.Token;

        public RingNetwork(int nodeCount, int faultyFromNodeId, int faultyToNodeId, double corruptionProbability)
        {
            if (nodeCount < 10)
            {
                throw new ArgumentException("Network must contain at least 10 nodes.");
            }

            _faultyFromNodeId = faultyFromNodeId;
            _faultyToNodeId = faultyToNodeId;
            _corruptionProbability = corruptionProbability;

            for (int i = 1; i <= nodeCount; i++)
            {
                _nodes.Add(new Node(i, this));
            }
        }

        public void EnqueueRequest(int sourceNodeId, TransmissionRequest request)
        {
            Interlocked.Increment(ref _totalRequests);

            Node sourceNode = GetNodeById(sourceNodeId);
            sourceNode.EnqueueTransmissionRequest(request);
        }

        public int GetNextRequestId()
        {
            return Interlocked.Increment(ref _nextRequestId);
        }

        public void MarkRequestCompleted()
        {
            Interlocked.Increment(ref _completedRequests);
        }

        public bool AllRequestsCompleted()
        {
            return _totalRequests > 0 && _completedRequests >= _totalRequests;
        }

        public void RequestStop()
        {
            if (_isStopping)
            {
                return;
            }

            _isStopping = true;
            _internalStopCts.Cancel();
        }

        public void Start()
        {
            CancellationToken token = _internalStopCts.Token;

            foreach (Node node in _nodes)
            {
                _nodeTasks.Add(node.RunAsync(token));
            }

            Log("Network started.");
            Log($"Faulty cable configured on link {_faultyFromNodeId} -> {_faultyToNodeId}, corruption probability = {_corruptionProbability:P0}");

            GetNodeById(1).EnqueueIncomingFrame(TokenRingFrame.CreateFreeToken());
        }

        public async Task StopAsync()
        {
            _isStopping = true;

            foreach (Node node in _nodes)
            {
                node.Complete();
            }

            try
            {
                await Task.WhenAll(_nodeTasks);
            }
            catch (OperationCanceledException)
            {
            }

            Log("Network stopped.");
        }

        public void SendToNext(int currentNodeId, TokenRingFrame frame)
        {
            if (_isStopping)
            {
                return;
            }

            int nextNodeId = currentNodeId == _nodes.Count ? 1 : currentNodeId + 1;
            TokenRingFrame frameToSend = frame;

            if (!frame.IsToken && currentNodeId == _faultyFromNodeId && nextNodeId == _faultyToNodeId)
            {
                double value = _random.NextDouble();

                if (value < _corruptionProbability)
                {
                    string oldData = frame.Data;
                    string newData = CorruptionHelper.FlipOneRandomBitInString(frame.Data, _random);

                    frameToSend = frame.Clone();
                    frameToSend.Data = newData;

                    Log($"*** ERROR SIMULATION for Req #{frame.RequestId} on cable {currentNodeId} -> {nextNodeId}: one bit changed in payload. OldData=\"{oldData}\" NewData=\"{newData}\"");
                }
            }

            Thread.Sleep(50);

            if (!frameToSend.IsToken)
            {
                Log($"Node {currentNodeId} -> Node {nextNodeId} sent {frameToSend}");
            }

            bool delivered = GetNodeById(nextNodeId).EnqueueIncomingFrame(frameToSend);

            if (!delivered)
            {
                Log($"Shutdown in progress: frame from Node {currentNodeId} to Node {nextNodeId} was dropped safely.");
            }
        }

        public void Log(string message)
        {
            lock (_consoleLock)
            {
                if (string.IsNullOrEmpty(message))
                {
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
                }
            }
        }

        private Node GetNodeById(int id)
        {
            if (id < 1 || id > _nodes.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Invalid node id.");
            }

            return _nodes[id - 1];
        }
    }
}