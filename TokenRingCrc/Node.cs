using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace TokenRingCrc
{
    public class Node
    {
        private readonly RingNetwork _network;
        private readonly BlockingCollection<TokenRingFrame> _inputQueue = new BlockingCollection<TokenRingFrame>();
        private readonly ConcurrentQueue<TransmissionRequest> _pendingRequests = new ConcurrentQueue<TransmissionRequest>();

        public int Id { get; }

        public Node(int id, RingNetwork network)
        {
            Id = id;
            _network = network;
        }

        public bool EnqueueIncomingFrame(TokenRingFrame frame)
        {
            if (_inputQueue.IsAddingCompleted)
            {
                return false;
            }

            try
            {
                _inputQueue.Add(frame);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        public void EnqueueTransmissionRequest(TransmissionRequest request)
        {
            _pendingRequests.Enqueue(request);
        }

        public Task RunAsync(CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                try
                {
                    foreach (TokenRingFrame frame in _inputQueue.GetConsumingEnumerable(cancellationToken))
                    {
                        ProcessFrame(frame);
                    }
                }
                catch (OperationCanceledException)
                {
                }
            }, cancellationToken);
        }

        public void Complete()
        {
            _inputQueue.CompleteAdding();
        }

        private void ProcessFrame(TokenRingFrame frame)
        {
            if (frame.IsToken)
            {
                ProcessToken(frame);
                return;
            }

            if (frame.DestinationId == Id && frame.SourceId != Id)
            {
                ProcessAsDestination(frame);
                _network.SendToNext(Id, frame);
                return;
            }

            if (frame.SourceId == Id)
            {
                ProcessReturnedFrame(frame);
                return;
            }

            _network.SendToNext(Id, frame);
        }

        private void ProcessToken(TokenRingFrame token)
        {
            if (_pendingRequests.TryDequeue(out TransmissionRequest request))
            {
                TokenRingFrame frame = new TokenRingFrame
                {
                    RequestId = _network.GetNextRequestId(),
                    IsToken = false,
                    SourceId = Id,
                    DestinationId = request.DestinationId,
                    Data = request.Message,
                    OriginalData = request.Message,
                    Crc = CrcHelper.ComputeCrc(request.Message),
                    AddressRecognized = false,
                    FrameCopied = false,
                    AttemptNumber = 1,
                    MaxAttempts = request.MaxAttempts
                };

                _network.Log("");
                _network.Log($"===== TRANSMISSION #{frame.RequestId} STARTED: Node {Id} -> Node {request.DestinationId} =====");
                _network.Log($"Node {Id} captured token and created frame for Node {request.DestinationId}. Data=\"{request.Message}\", CRC={frame.Crc}");

                _network.SendToNext(Id, frame);
            }
            else
            {
                _network.SendToNext(Id, token);
            }
        }

        private void ProcessAsDestination(TokenRingFrame frame)
        {
            _network.Log($"Node {Id} is destination for transmission #{frame.RequestId} from Node {frame.SourceId}.");

            frame.AddressRecognized = true;

            bool crcValid = CrcHelper.Validate(frame.Data, frame.Crc);

            if (crcValid)
            {
                frame.FrameCopied = true;
                _network.Log($"Node {Id} validated CRC successfully for transmission #{frame.RequestId}. Data copied.");
            }
            else
            {
                frame.FrameCopied = false;
                _network.Log($"Node {Id} detected CRC ERROR for transmission #{frame.RequestId}. Data rejected.");
            }
        }

        private void ProcessReturnedFrame(TokenRingFrame frame)
        {
            _network.Log($"Node {Id} received back its own frame for transmission #{frame.RequestId}.");

            if (frame.AddressRecognized && frame.FrameCopied)
            {
                _network.Log($"Node {Id}: transmission #{frame.RequestId} SUCCESS to Node {frame.DestinationId}.");
                _network.Log($"===== TRANSMISSION #{frame.RequestId} FINISHED =====");
                _network.Log("");

                _network.MarkRequestCompleted();

                if (_network.AllRequestsCompleted())
                {
                    _network.Log("All transmission requests have been completed.");
                    _network.RequestStop();
                    return;
                }

                _network.Log($"Node {Id}: a new free token is released.");
                _network.SendToNext(Id, TokenRingFrame.CreateFreeToken());
                return;
            }

            if (frame.AttemptNumber < frame.MaxAttempts)
            {
                _network.Log($"Node {Id}: transmission #{frame.RequestId} FAILED. Retransmitting attempt {frame.AttemptNumber + 1}/{frame.MaxAttempts}.");

                TokenRingFrame retryFrame = frame.Clone();

                retryFrame.Data = retryFrame.OriginalData;
                retryFrame.Crc = CrcHelper.ComputeCrc(retryFrame.OriginalData);

                retryFrame.AddressRecognized = false;
                retryFrame.FrameCopied = false;
                retryFrame.AttemptNumber++;

                _network.SendToNext(Id, retryFrame);
            }
            else
            {
                _network.Log($"Node {Id}: transmission #{frame.RequestId} FAILED after {frame.MaxAttempts} attempts.");
                _network.Log($"===== TRANSMISSION #{frame.RequestId} FINISHED =====");
                _network.Log("");

                _network.MarkRequestCompleted();

                if (_network.AllRequestsCompleted())
                {
                    _network.Log("All transmission requests have been completed.");
                    _network.RequestStop();
                    return;
                }

                _network.Log($"Node {Id}: releasing new free token.");
                _network.SendToNext(Id, TokenRingFrame.CreateFreeToken());
            }
        }
        }
    }
