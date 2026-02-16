using System;
using System.Text;

namespace _19221_ZI.Cryptography
{
    public static class BLAKEHash
    {
        private static readonly uint[] ConstantU = {
            0x243F6A88, 0x85A308D3, 0x13198A2E, 0x03707344, 0xA4093822, 0x299F31D0, 0x082EFA98, 0xEC4E6C89,
            0x452821E6, 0x38D01377, 0xBE5466CF, 0x34E90C6C, 0xC0AC29B7, 0xC97C50DD, 0x3F84D5B5, 0xB5470917
        };

        private static readonly uint[] InitialV = {
            0x6A09E667, 0xBB67AE85, 0x3C6EF372, 0xA54FF53A, 0x510E527F, 0x9B05688C, 0x1F83D9AB, 0x5BE0CD19
        };

        private static readonly byte[] RawSigma = {
            0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15, 14,10,4,8,9,15,13,6,1,12,0,2,11,7,5,3,
            11,8,12,0,5,2,15,13,10,14,3,6,7,1,9,4, 7,9,3,1,13,12,11,14,2,6,5,10,4,0,15,8,
            9,0,5,7,2,4,10,15,14,1,11,12,6,8,3,13, 2,12,6,10,0,11,8,3,4,13,7,5,15,14,1,9,
            12,5,1,15,14,13,4,10,0,7,6,3,9,2,8,11, 13,11,7,14,12,1,3,9,5,0,15,4,8,6,2,10,
            6,15,14,9,11,3,0,8,12,2,13,7,1,4,10,5, 10,2,8,4,7,6,1,5,15,11,9,14,3,12,13,0
        };

        public static string HashToHex(byte[] data)
        {
            byte[] digest = ComputeDigest(data);
            StringBuilder hex = new StringBuilder(digest.Length * 2);
            foreach (byte b in digest) hex.AppendFormat("{0:x2}", b);
            return hex.ToString();
        }

        private static byte[] ComputeDigest(byte[] message)
        {
            uint[] _chain = (uint[])InitialV.Clone();
            uint[] _salt = { 0, 0, 0, 0 };

            byte[] padded = CreatePadding(message);
            int totalBlocks = padded.Length / 64;

            for (int i = 0; i < totalBlocks; i++)
            {
                ulong bitCount = (i == totalBlocks - 1) ?
                    (ulong)message.Length * 8 : (ulong)(i + 1) * 512;

                byte[] block = new byte[64];
                Buffer.BlockCopy(padded, i * 64, block, 0, 64);

                ExecuteCompression(_chain, block, _salt, bitCount,
                    (i == totalBlocks - 1) && (message.Length % 64 == 0));
            }

            byte[] final_ = new byte[32];
            for (int i = 0; i < 8; i++)
            {
                byte[] b = BitConverter.GetBytes(_chain[i]);
                if (BitConverter.IsLittleEndian) Array.Reverse(b);
                Buffer.BlockCopy(b, 0, final_, i * 4, 4);
            }
            return final_;
        }

        private static void ExecuteCompression(uint[] h, byte[] block, uint[] s, ulong t, bool isLast)
        {
            uint[] v = new uint[16];
            uint[] m = new uint[16];

            for (int i = 0; i < 16; i++)
            {
                m[i] = (uint)((block[i * 4] << 24) | (block[i * 4 + 1] << 16) |
                              (block[i * 4 + 2] << 8) | (block[i * 4 + 3]));
            }

            Array.Copy(h, 0, v, 0, 8);
            v[8] = s[0] ^ ConstantU[0]; v[9] = s[1] ^ ConstantU[1];
            v[10] = s[2] ^ ConstantU[2]; v[11] = s[3] ^ ConstantU[3];
            v[12] = ConstantU[4]; v[13] = ConstantU[5];
            v[14] = ConstantU[6]; v[15] = ConstantU[7];

            uint t0 = (uint)t;
            uint t1 = (uint)(t >> 32);

            if (!isLast)
            {
                v[12] ^= t0; v[13] ^= t0; v[14] ^= t1; v[15] ^= t1;
            }

            for (int r = 0; r < 14; r++)
            {
                int rowOffset = (r % 10) * 16;
                MixingG(v, 0, 4, 8, 12, m[RawSigma[rowOffset + 0]], m[RawSigma[rowOffset + 1]]);
                MixingG(v, 1, 5, 9, 13, m[RawSigma[rowOffset + 2]], m[RawSigma[rowOffset + 3]]);
                MixingG(v, 2, 6, 10, 14, m[RawSigma[rowOffset + 4]], m[RawSigma[rowOffset + 5]]);
                MixingG(v, 3, 7, 11, 15, m[RawSigma[rowOffset + 6]], m[RawSigma[rowOffset + 7]]);
                MixingG(v, 0, 5, 10, 15, m[RawSigma[rowOffset + 8]], m[RawSigma[rowOffset + 9]]);
                MixingG(v, 1, 6, 11, 12, m[RawSigma[rowOffset + 10]], m[RawSigma[rowOffset + 11]]);
                MixingG(v, 2, 7, 8, 13, m[RawSigma[rowOffset + 12]], m[RawSigma[rowOffset + 13]]);
                MixingG(v, 3, 4, 9, 14, m[RawSigma[rowOffset + 14]], m[RawSigma[rowOffset + 15]]);
            }

            for (int i = 0; i < 8; i++) h[i] ^= s[i % 4] ^ v[i] ^ v[i + 8];
        }

        private static void MixingG(uint[] v, int a, int b, int c, int d, uint x, uint y)
        {
            v[a] = v[a] + v[b] + (x ^ ConstantU[0]);
            v[d] = (v[d] ^ v[a]) >> 16 | (v[d] ^ v[a]) << 16;
            v[c] = v[c] + v[d];
            v[b] = (v[b] ^ v[c]) >> 12 | (v[b] ^ v[c]) << 20;
            v[a] = v[a] + v[b] + (y ^ ConstantU[1]);
            v[d] = (v[d] ^ v[a]) >> 8 | (v[d] ^ v[a]) << 24;
            v[c] = v[c] + v[d];
            v[b] = (v[b] ^ v[c]) >> 7 | (v[b] ^ v[c]) << 25;
        }

        private static byte[] CreatePadding(byte[] msg)
        {
            int originalLen = msg.Length;
            int padSize = 64 - ((originalLen + 9) % 64);
            if (padSize == 0) padSize = 64;

            byte[] res = new byte[originalLen + padSize + 9];
            Buffer.BlockCopy(msg, 0, res, 0, originalLen);
            res[originalLen] = 0x80;
            res[res.Length - 9] |= 0x01;

            ulong bits = (ulong)originalLen * 8;
            for (int i = 0; i < 8; i++)
                res[res.Length - 8 + i] = (byte)(bits >> (56 - i * 8));

            return res;
        }

        public static bool Verify(byte[] data, string targetHash) =>
            string.Equals(HashToHex(data), targetHash, StringComparison.OrdinalIgnoreCase);
    }
}