// Memory Library - Signature Parsing Utilities
// Created by Voll
namespace Memory;

public static class Utils
{
    /// <summary>
    /// Parses a signature string like "48 8B ? ? 90" into byte array and mask.
    /// '?' or '??' are wildcards.
    /// </summary>
    public static (byte[] pattern, bool[] mask) ParseSig(string sig)
    {
        var parts = sig.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var pattern = new byte[parts.Length];
        var mask = new bool[parts.Length];

        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] == "?" || parts[i] == "??")
            {
                pattern[i] = 0;
                mask[i] = false;
            }
            else
            {
                pattern[i] = Convert.ToByte(parts[i], 16);
                mask[i] = true;
            }
        }

        return (pattern, mask);
    }
}
