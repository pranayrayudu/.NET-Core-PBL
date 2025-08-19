using System.Security.Cryptography;
using System.Text;

namespace UrlShortenerNotion.Utilities
{
    public static class ShortIdGenerator
    {

        private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private const int DefaultLen = 7;

        public static string New(int length = DefaultLen)
        {
            var bytes = RandomNumberGenerator.GetBytes(length);
            var sb = new StringBuilder(length);
            for (int i = 0; i < length; i++)
                sb.Append(Alphabet[bytes[i] % Alphabet.Length]);
            return sb.ToString();
        }
    }
}
