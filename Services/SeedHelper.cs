using System.Security.Cryptography;
using System.Text;

namespace Task6.Services;

public static class SeedHelper
{
    public static long HashSeedText(string seedText)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(seedText);
        byte[] hash = SHA256.HashData(bytes);
        return BitConverter.ToInt64(hash, 0);
    }

    public static long CombineWithPage(long userSeed, int pageNumber)
    {
        unchecked
        {
            return userSeed * 6364136223846793005L + pageNumber;
        }
    }

    public static int ToRandomSeed(long value)
    {
        unchecked
        {
            int folded = (int)(value ^ (value >> 32));
            if (folded == int.MinValue)
            {
                return int.MaxValue;
            }

            return folded;
        }
    }
}
