using _19221_ZI.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace _19221_ZI.Services
{
    public class CryptoService
    {
        private readonly ILogger _logger;

        public CryptoService(ILogger logger)
        {
            _logger = logger;
        }

        public enum EncryptionMethod
        {
            RC4,
            XTEA_CBC
        }

        public byte[] EncryptFile(byte[] data, string key, EncryptionMethod method, out string? iv)
        {
            iv = null;
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);

            if (method == EncryptionMethod.RC4)
            {
                _logger.Log("Initializing RC4 engine...");
                var engine = new RC4Engine(keyBytes);
                return engine.Process(data);
            }
            else
            {
                _logger.Log("Initializing XTEA + CBC pipeline...");
                byte[] xteaKeyBytes = new byte[16];
                Array.Copy(keyBytes, xteaKeyBytes, Math.Min(keyBytes.Length, 16));

                byte[] ivBytes = new byte[8];
                using (var rng = RandomNumberGenerator.Create()) { rng.GetBytes(ivBytes); }
                iv = Convert.ToBase64String(ivBytes);

                var xteaEngine = new XTEALogic(xteaKeyBytes);
                var cbcProcessor = new CBCMode(xteaEngine, ivBytes);

                return cbcProcessor.Encrypt(data);
            }
        }

        public byte[] DecryptFile(byte[] data, string key, EncryptionMethod method, string? ivString)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);

            try
            {
                if (method == EncryptionMethod.RC4)
                {
                    var engine = new RC4Engine(keyBytes);
                    return engine.Process(data);
                }
                else
                {
                    byte[] xteaKeyBytes = new byte[16];
                    Array.Copy(keyBytes, xteaKeyBytes, Math.Min(keyBytes.Length, 16));

                    byte[] ivBytes = Convert.FromBase64String(ivString!);

                    var xteaEngine = new XTEALogic(xteaKeyBytes);
                    var cbcProcessor = new CBCMode(xteaEngine, ivBytes);

                    return cbcProcessor.Decrypt(data);
                }
            }
            catch (Exception ex) when (ex is ArgumentOutOfRangeException or IndexOutOfRangeException or OverflowException or ArgumentException)
            {
                _logger.Log($"Decryption failed - wrong key or corrupted data: {ex.Message}", LogLevel.Error);
                throw new CryptographicException("Decryption failed. The key is incorrect or the data is corrupted.", ex);
            }
        }

        public string ComputeHash(byte[] data)
        {
            try
            {
                _logger.Log("Computing BLAKE-256 integrity hash...");
                return BLAKEHash.HashToHex(data);
            }
            catch (Exception ex)
            {
                _logger.Log($"Hash Error: {ex.Message}", LogLevel.Error);
                throw;
            }
        }

        private byte[] DeriveKey(string password, int keySize)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                byte[] key = new byte[keySize];
                Array.Copy(hash, key, Math.Min(hash.Length, keySize));
                return key;
            }
        }
    }
}