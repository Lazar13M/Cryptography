using _19221_ZI.Cryptography;

namespace _19221_ZI.Cryptography
{
    public class CBCMode
    {
        private readonly XTEALogic _engine;
        private byte[] _iv;

        public CBCMode(XTEALogic engine, byte[] iv)
        {
            _engine = engine;
            _iv = (byte[])iv.Clone();
        }

        public byte[] Encrypt(byte[] data)
        {
            int padLen = 8 - (data.Length % 8);
            byte[] padded = new byte[data.Length + padLen];
            Array.Copy(data, padded, data.Length);
            for (int i = data.Length; i < padded.Length; i++) padded[i] = (byte)padLen;

            byte[] res = new byte[padded.Length];
            byte[] prev = _iv;

            for (int i = 0; i < padded.Length; i += 8)
            {
                byte[] block = new byte[8];
                Array.Copy(padded, i, block, 0, 8);
                for (int j = 0; j < 8; j++) block[j] ^= prev[j];
                _engine.Transform(block, true);
                Array.Copy(block, 0, res, i, 8);
                prev = block;
            }
            return res;
        }

        public byte[] Decrypt(byte[] data)
        {
            if (data.Length == 0 || data.Length % 8 != 0)
                throw new ArgumentException("Invalid encrypted data length.");

            byte[] res = new byte[data.Length];
            byte[] prev = _iv;
            for (int i = 0; i < data.Length; i += 8)
            {
                byte[] block = new byte[8];
                Array.Copy(data, i, block, 0, 8);
                byte[] originalEncrypted = (byte[])block.Clone();
                _engine.Transform(block, false);
                for (int j = 0; j < 8; j++) block[j] ^= prev[j];
                Array.Copy(block, 0, res, i, 8);
                prev = originalEncrypted;
            }

            int pVal = res[res.Length - 1];
            if (pVal < 1 || pVal > 8)
                throw new System.Security.Cryptography.CryptographicException("Invalid padding - wrong decryption key.");

            for (int i = res.Length - pVal; i < res.Length; i++)
            {
                if (res[i] != pVal)
                    throw new System.Security.Cryptography.CryptographicException("Invalid padding - wrong decryption key.");
            }

            byte[] final_ = new byte[res.Length - pVal];
            Array.Copy(res, final_, final_.Length);
            return final_;
        }
    }
}
