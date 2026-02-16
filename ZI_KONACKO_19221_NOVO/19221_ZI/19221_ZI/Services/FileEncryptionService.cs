using _19221_ZI.Models;
using System.Security.Cryptography;

namespace _19221_ZI.Services
{
    public class FileEncryptionService
    {
        private readonly CryptoService _cryptoService;
        private readonly ILogger _logger;

        public FileEncryptionService(CryptoService cryptoService, ILogger logger)
        {
            _cryptoService = cryptoService;
            _logger = logger;
        }

        public void EncryptAndSaveFile(
            string sourcePath,
            string outputPath,
            string key,
            CryptoService.EncryptionMethod method)
        {
            try
            {
                _logger.Log($"Starting encryption of file: {sourcePath}");

                byte[] fileData = File.ReadAllBytes(sourcePath);
                _logger.Log($"File read: {fileData.Length} bytes");

                byte[] encryptedData = _cryptoService.EncryptFile(fileData, key, method, out string? iv);
                _logger.Log($"File encrypted: {encryptedData.Length} bytes");

                string hash = _cryptoService.ComputeHash(fileData);
                _logger.Log($"Hash computed: {hash}", LogLevel.Success);

                var metadata = FileMetadata.Create(
                    sourcePath,
                    method.ToString(),
                    "BLAKE",
                    hash,
                    iv);

                string metadataJson = metadata.ToJson();
                byte[] metadataBytes = System.Text.Encoding.UTF8.GetBytes(metadataJson);

                using (var fs = new FileStream(outputPath, FileMode.Create))
                {
                    byte[] lengthBytes = BitConverter.GetBytes(metadataBytes.Length);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(lengthBytes);
                    fs.Write(lengthBytes, 0, 4);

                    fs.Write(metadataBytes, 0, metadataBytes.Length);

                    fs.Write(encryptedData, 0, encryptedData.Length);
                }

                _logger.Log($"File saved: {outputPath}", LogLevel.Success);
            }
            catch (Exception ex)
            {
                _logger.Log($"Encryption error: {ex.Message}", LogLevel.Error);
                throw;
            }
        }

        public FileMetadata DecryptAndSaveFile(
            string encryptedPath,
            string outputPath,
            string key,
            CryptoService.EncryptionMethod method)
        {
            try
            {
                _logger.Log($"Starting decryption of file: {encryptedPath}");

                using (var fs = new FileStream(encryptedPath, FileMode.Open))
                {
                    byte[] lengthBytes = new byte[4];
                    fs.Read(lengthBytes, 0, 4);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(lengthBytes);
                    int metadataLength = BitConverter.ToInt32(lengthBytes, 0);

                    byte[] metadataBytes = new byte[metadataLength];
                    fs.Read(metadataBytes, 0, metadataLength);
                    string metadataJson = System.Text.Encoding.UTF8.GetString(metadataBytes);
                    var metadata = FileMetadata.FromJson(metadataJson);

                    _logger.Log($"Metadata read: {metadata.FileName}, Size: {metadata.FileSize} bytes");

                    byte[] encryptedData = new byte[fs.Length - fs.Position];
                    fs.Read(encryptedData, 0, encryptedData.Length);

                    byte[] decryptedData = _cryptoService.DecryptFile(encryptedData, key, method, metadata.IV);
                    _logger.Log($"File decrypted: {decryptedData.Length} bytes");

                    string computedHash = _cryptoService.ComputeHash(decryptedData);
                    bool hashMatches = computedHash == metadata.Hash;

                    if (hashMatches)
                    {
                        _logger.Log("Hash verification: PASSED", LogLevel.Success);
                    }
                    else
                    {
                        _logger.Log($"Hash verification: FAILED! Expected: {metadata.Hash}, Got: {computedHash}", LogLevel.Warning);
                    }

                    File.WriteAllBytes(outputPath, decryptedData);
                    _logger.Log($"Decrypted file saved: {outputPath}", LogLevel.Success);

                    return metadata;
                }
            }
            catch (CryptographicException ex)
            {
                _logger.Log($"Decryption failed - wrong key: {ex.Message}", LogLevel.Error);
                throw new InvalidOperationException("Decryption failed. The provided key is incorrect.", ex);
            }
            catch (Exception ex)
            {
                _logger.Log($"Decryption error: {ex.Message}", LogLevel.Error);
                throw;
            }
        }
    }
}
