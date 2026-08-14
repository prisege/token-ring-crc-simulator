namespace TokenRingCrc
{
    public class TokenRingFrame
    {
        public int RequestId { get; set; }

        public bool IsToken { get; set; }

        public int SourceId { get; set; }
        public int DestinationId { get; set; }

        public string Data { get; set; } = string.Empty;
        public string OriginalData { get; set; } = string.Empty;
        public string Crc { get; set; } = string.Empty;

        public bool AddressRecognized { get; set; }
        public bool FrameCopied { get; set; }

        public int AttemptNumber { get; set; } = 1;
        public int MaxAttempts { get; set; } = 3;

        public static TokenRingFrame CreateFreeToken()
        {
            return new TokenRingFrame
            {
                RequestId = 0,
                IsToken = true,
                SourceId = 0,
                DestinationId = 0,
                Data = string.Empty,
                OriginalData = string.Empty,
                Crc = string.Empty,
                AddressRecognized = false,
                FrameCopied = false,
                AttemptNumber = 1
            };
        }

        public TokenRingFrame Clone()
        {
            return new TokenRingFrame
            {
                RequestId = RequestId,
                IsToken = IsToken,
                SourceId = SourceId,
                DestinationId = DestinationId,
                Data = Data,
                OriginalData = OriginalData,
                Crc = Crc,
                AddressRecognized = AddressRecognized,
                FrameCopied = FrameCopied,
                AttemptNumber = AttemptNumber,
                MaxAttempts = MaxAttempts
            };
        }

        public override string ToString()
        {
            if (IsToken)
            {
                return "[FREE TOKEN]";
            }

            return $"[FRAME Req={RequestId}, Src={SourceId}, Dest={DestinationId}, Data=\"{Data}\", CRC={Crc}, AR={AddressRecognized}, FC={FrameCopied}, Attempt={AttemptNumber}/{MaxAttempts}]";
        }
    }
}