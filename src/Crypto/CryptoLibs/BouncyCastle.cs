// Copyright (C) 2017-2025 Ixian OU
// This file is part of Ixian Core - www.github.com/ProjectIxian/Ixian-Core
//
// Ixian Core is free software: you can redistribute it and/or modify
// it under the terms of the MIT License as published
// by the Open Source Initiative.
//
// Ixian Core is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// MIT License for more details.

namespace Delta.Crypto
{
    
    using Org.BouncyCastle.Crypto.Digests;

    class BouncyCastle : ICryptoLib
    {
        
        public const String Id = "bouncycastle";

        public const String Name = "BouncyCastle SHA3-512 FIPS-202";

        [ThreadStatic]
        private static Sha3Digest? Digest = null;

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

            if(BouncyCastle.Digest == null) BouncyCastle.Digest = new Sha3Digest(512);

            BouncyCastle.Digest.BlockUpdate(input, (Int32)offset, (Int32)count);

            Byte[] result = new Byte[64]; // 512 / 8 = 64

            BouncyCastle.Digest.DoFinal(result, 0);
            BouncyCastle.Digest.BlockUpdate(result, 0, result.Length);
            BouncyCastle.Digest.DoFinal(result, 0);

            return result;
        }

    }
    
}