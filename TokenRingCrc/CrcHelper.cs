using System;
using System.Text;

namespace TokenRingCrc
{
    public static class CrcHelper
    {
        public const string Generator = "1011";

        public static string ComputeCrc(string data)
        {
            string dataBits = StringToBits(data);
            return ComputeCrcFromBits(dataBits, Generator);
        }

        public static bool Validate(string data, string crc)
        {
            string dataBits = StringToBits(data);
            string fullMessage = dataBits + crc;
            string remainder = Mod2Divide(fullMessage, Generator);
            return IsAllZeros(remainder);
        }

        public static string StringToBits(string text)
        {
            StringBuilder sb = new StringBuilder();

            foreach (char c in text)
            {
                sb.Append(Convert.ToString(c, 2).PadLeft(8, '0'));
            }

            return sb.ToString();
        }

        public static string ComputeCrcFromBits(string dataBits, string generator)
        {
            string paddedData = dataBits + new string('0', generator.Length - 1);
            return Mod2Divide(paddedData, generator);
        }

        private static string Mod2Divide(string dividend, string divisor)
        {
            char[] remainder = dividend.ToCharArray();
            int divisorLength = divisor.Length;

            for (int i = 0; i <= remainder.Length - divisorLength; i++)
            {
                if (remainder[i] == '1')
                {
                    for (int j = 0; j < divisorLength; j++)
                    {
                        remainder[i + j] = remainder[i + j] == divisor[j] ? '0' : '1';
                    }
                }
            }

            return new string(remainder, remainder.Length - (divisorLength - 1), divisorLength - 1);
        }

        private static bool IsAllZeros(string bits)
        {
            foreach (char bit in bits)
            {
                if (bit != '0')
                {
                    return false;
                }
            }

            return true;
        }
    }
}