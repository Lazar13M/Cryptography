using System.Text.Json;
using System.Text.Json.Serialization;

namespace _19221_ZI.Models
{
    public class FileMetadata
    {
        [JsonPropertyName("fileName")]
        public string FileName { get; set; } = "";

        [JsonPropertyName("fileSize")]
        public long FileSize { get; set; }

        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { get; set; }

        [JsonPropertyName("encryptionAlgorithm")]
        public string EncryptionAlgorithm { get; set; } = "";

        [JsonPropertyName("hashAlgorithm")]
        public string HashAlgorithm { get; set; } = "";

        [JsonPropertyName("hash")]
        public string Hash { get; set; } = "";

        [JsonPropertyName("iv")]
        public string? IV { get; set; }

        [JsonPropertyName("encryptedDate")]
        public DateTime EncryptedDate { get; set; }

        public static FileMetadata Create(string filePath, string encryptionAlgorithm, string hashAlgorithm, string hash, string? iv = null)
        {
            var fileInfo = new FileInfo(filePath);
            return new FileMetadata
            {
                FileName = fileInfo.Name,
                FileSize = fileInfo.Length,
                CreatedDate = fileInfo.CreationTime,
                EncryptionAlgorithm = encryptionAlgorithm,
                HashAlgorithm = hashAlgorithm,
                Hash = hash,
                IV = iv,
                EncryptedDate = DateTime.Now
            };
        }

        public string ToJson()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(this, options);
        }

        public static FileMetadata FromJson(string json)
        {
            return JsonSerializer.Deserialize<FileMetadata>(json) ?? throw new InvalidOperationException("Failed to deserialize metadata");
        }
    }
}
