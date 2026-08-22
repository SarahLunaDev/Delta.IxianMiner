// Copyright (C) 2026 SarahLunaDev

namespace Delta.Crypto
{

    using System.Security.Cryptography;

    //Sometimes not Supported use DotnetCrypto.IsSupportedPlatform
    class Dotnet : ICryptoLib
    {

        public const String Id = "dotnet";

        public const String Name = "DotNet SHA3-512 FIPS-202";

        [ThreadStatic]
        private static SHA3_512? Digest = null;

        // Small Helper function.
        public static Boolean IsSupportedPlatform { get { return SHA3_512.IsSupported; } }

        /// <summary>
        ///  Computes a (SHA3-512)^2 value of the given data. It is possible to calculate the hash for a subset of the input data by
        ///  using the `offset` and `count` parameters.
        /// </summary>
        /// <remarks>
        ///  The term (SHA3-512)^2 in this case means hashing the value twice - e.g. using SHA3-512 again on the computed hash value.
        /// </remarks>
        /// <param name="input">Source data for hashing.</param>
        /// <param name="offset">Byte offset into the data. Default = 0</param>
        /// <param name="count">Number of bytes to use in the calculation. Default, 0, means use all available bytes.</param>
        /// <returns>SHA3-512 squared hash of the input data.</returns>
        public Byte[] SHA3_512SQ(Byte[] input, UInt32 offset = 0, UInt32 count = 0)
        {
            if (count == 0) count = (UInt32)input.Length - offset;

            if(Dotnet.Digest == null)
            {
                Dotnet.Digest = SHA3_512.Create();
            }

            Byte[] result = new Byte[64];
            result = Dotnet.Digest.ComputeHash(input, (Int32)offset, (Int32)count);
            result = Dotnet.Digest.ComputeHash(result, 0, result.Length);

            return result;
        }

    }

}
