// Copyright (C) 2017-2020 Ixian OU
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

// Copyright (C) 2026 SarahLunaDev
// Heavy optimised for Mining
namespace Delta.Crypto
{

    public class CryptoManager
    {

        public static ICryptoLib Library { get; private set; } = new BouncyCastle();

        // Initialize with a specific crypto library
        public static void InitCryptoLibrary(ICryptoLib crypto_lib)
        {
            CryptoManager.Library = crypto_lib;
        }

        public static Byte[] SHA3_512SQ(Byte[] input, UInt32 offset = 0, UInt32 count = 0)
        {
            return CryptoManager.Library.SHA3_512SQ(input, offset, count);
        }

        public static Byte[] StringToHash(String data)
        {
            Byte[] bytes = new Byte[data.Length / 2];
            for (Int32 i = 0; i < data.Length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(data.Substring(i, 2), 16);
            }
            return bytes;
        }

    }
}
