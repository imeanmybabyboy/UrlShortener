using System.Text;

namespace UrlShortener_v1.Services.UrlShortener
{
    public static class UrlShortenerService
    {
        private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string Encode(long id)
        {
            if (id == 0)
            {
                return Alphabet[0].ToString();
            }

            var result = new StringBuilder();

            while(id > 0)
            {
                int index = (int)(id % 62);
                result.Insert(0, Alphabet[index]);
                id /= 62;
            }

            return result.ToString();
        }
      
        public static long Decode(string shortUrl)
        {
            long id = 0;

            foreach (char c in shortUrl)
            {
                id = id * 62 + Alphabet.IndexOf(c);
            }

            return id;
        }
    }
}
