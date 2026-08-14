namespace TokenRingCrc
{
    public class TransmissionRequest
    {
        public int DestinationId { get; set; }
        public string Message { get; set; } = string.Empty;
        public int MaxAttempts { get; set; } = 3;

        public TransmissionRequest()
        {
        }

        public TransmissionRequest(int destinationId, string message, int maxAttempts = 3)
        {
            DestinationId = destinationId;
            Message = message;
            MaxAttempts = maxAttempts;
        }

        public override string ToString()
        {
            return $"Destination={DestinationId}, Message=\"{Message}\", MaxAttempts={MaxAttempts}";
        }
    }
}