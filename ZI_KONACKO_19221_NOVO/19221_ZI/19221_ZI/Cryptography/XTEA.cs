using System;

namespace _19221_ZI.Cryptography
{
    public class XTEALogic
    {
        private readonly uint[] _key;
        private const uint Delta = 0x9E3779B9;

        public XTEALogic(byte[] keyBytes)
        {
            _key = new uint[4];
            for (int i = 0; i < 4; i++)
                _key[i] = BitConverter.ToUInt32(keyBytes, i * 4);
        }

        public void Transform(byte[] block, bool encrypt)
        {
            uint v0 = BitConverter.ToUInt32(block, 0);
            uint v1 = BitConverter.ToUInt32(block, 4);
            unchecked
            {
                if (encrypt)
                {
                    uint sum = 0;
                    for (int i = 0; i < 32; i++)
                    {
                        v0 += (((v1 << 4) ^ (v1 >> 5)) + v1) ^ (sum + _key[sum & 3]);
                        sum += Delta;
                        v1 += (((v0 << 4) ^ (v0 >> 5)) + v0) ^ (sum + _key[(sum >> 11) & 3]);
                    }
                }
                else
                {
                    uint sum = Delta * 32;
                    for (int i = 0; i < 32; i++)
                    {
                        v1 -= (((v0 << 4) ^ (v0 >> 5)) + v0) ^ (sum + _key[(sum >> 11) & 3]);
                        sum -= Delta;
                        v0 -= (((v1 << 4) ^ (v1 >> 5)) + v1) ^ (sum + _key[sum & 3]);
                    }
                }
            }
            Buffer.BlockCopy(BitConverter.GetBytes(v0), 0, block, 0, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(v1), 0, block, 4, 4);
        }
    }
}
