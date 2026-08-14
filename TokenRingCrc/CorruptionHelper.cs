using System;
using System.Text;

namespace TokenRingCrc
{
    public static class CorruptionHelper
    {
        public static string FlipOneRandomBitInString(string input, Random random)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            string bitString = CrcHelper.StringToBits(input);

            if (bitString.Length == 0)
            {
                return input;
            }

            int bitIndex = random.Next(bitString.Length);
            char[] bits = bitString.ToCharArray();
            bits[bitIndex] = bits[bitIndex] == '0' ? '1' : '0';

            string corruptedBitString = new string(bits);
            return BitsToString(corruptedBitString);
        }

        private static string BitsToString(string bits)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < bits.Length; i += 8)
            {
                string byteString = bits.Substring(i, 8);
                int value = Convert.ToInt32(byteString, 2);
                sb.Append((char)value);
            }

            return sb.ToString();
        }
    }
}