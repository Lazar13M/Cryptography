using System;

namespace _19221_ZI.Cryptography
{
    public class RC4Engine
    {
        private byte[] _s = new byte[256];

        public RC4Engine(byte[] key)
        {
            for (int i = 0; i < 256; i++) _s[i] = (byte)i;
            int j = 0;
            for (int i = 0; i < 256; i++)
            {
                j = (j + _s[i] + key[i % key.Length]) % 256;
                (_s[i], _s[j]) = (_s[j], _s[i]);
            }
        }

        public byte[] Process(byte[] data)
        {
            byte[] res = new byte[data.Length];
            int i = 0, j = 0;
            for (int k = 0; k < data.Length; k++)
            {
                i = (i + 1) % 256;
                j = (j + _s[i]) % 256;
                (_s[i], _s[j]) = (_s[j], _s[i]);
                res[k] = (byte)(data[k] ^ _s[(_s[i] + _s[j]) % 256]);
            }
            return res;
        }
    }
}
