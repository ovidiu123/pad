using System;

namespace AssetService.Models
{
    public class AssetItem
    {
        public Guid Id { get; set; }

        public string Uploader { get; set; }
        public string Name { get; set; }
        public string Tags { get; set; }

        public string OriginalFileName { get; set; }
        public string StoredFileName { get; set; }
        public string ContentType { get; set; }
        public long SizeBytes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
