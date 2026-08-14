using System;
using System.Threading.Tasks;

namespace TokenRingCrc
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== TOKEN RING CRC ===");
            Console.WriteLine("CRC generator polynomial: 1011");
            Console.WriteLine();

            RingNetwork network = new RingNetwork(
                nodeCount: 10,
                faultyFromNodeId: 4,
                faultyToNodeId: 5,
                corruptionProbability: 0.6
            );

            network.EnqueueRequest(1, new TransmissionRequest(3, "TEST", 3));
            network.EnqueueRequest(2, new TransmissionRequest(7, "HELLO", 3));
            network.EnqueueRequest(6, new TransmissionRequest(9, "CRC", 3));
            network.EnqueueRequest(8, new TransmissionRequest(4, "RING", 3));

            network.Start();

            Console.WriteLine();
            Console.WriteLine("Simulation running until all transmission requests are completed...");
            Console.WriteLine();

            try
            {
                await Task.Delay(Timeout.Infinite, network.StopToken);
            }
            catch (TaskCanceledException)
            {
            }

            await network.StopAsync();

            Console.WriteLine();
            Console.WriteLine("Simulation finished.");
            Console.WriteLine("Press any key to close.");
            //Console.ReadKey();
        }
    }
}