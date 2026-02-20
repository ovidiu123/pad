using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using AssetService.Data;
using AssetService.Models;

namespace AssetService.Services
{
    public class AssetServiceImpl : IAssetService
    {
        private readonly AssetDbContext _db;
        private readonly string _uploadDir;
        private readonly ILogger<AssetServiceImpl> _logger;

        // Allowed file extensions for upload
        private static readonly HashSet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", // Images
            ".mp3", ".wav", ".ogg", ".m4a", // Audio
            ".pdf", ".txt", ".md", ".json", // Documents
            ".zip", ".rar" // Archives
        };

        public AssetServiceImpl(AssetDbContext db, ILogger<AssetServiceImpl> logger)
        {
            _db = db;
            _logger = logger;
            _uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            Directory.CreateDirectory(_uploadDir);
        }

        public async Task<AssetItem> Upload(IFormFile file, string uploader, string tags)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty.");

            // Validate file size (max 50MB)
            const long maxFileSize = 50 * 1024 * 1024;
            if (file.Length > maxFileSize)
                throw new ArgumentException($"File size exceeds maximum allowed size of {maxFileSize / 1024 / 1024}MB.");

            // Validate file extension
            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                throw new ArgumentException($"File type '{extension}' is not allowed. Allowed types: {string.Join(", ", AllowedExtensions)}");
            }

            var id = Guid.NewGuid();
            var storedName = id.ToString("N") + extension;

            var path = Path.Combine(_uploadDir, storedName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var item = new AssetItem
            {
                Id = id,
                Uploader = uploader?.Trim() ?? "unknown",
                Name = Path.GetFileNameWithoutExtension(file.FileName),
                Tags = tags ?? "",
                OriginalFileName = file.FileName,
                StoredFileName = storedName,
                ContentType = file.ContentType ?? "application/octet-stream",
                SizeBytes = file.Length
            };

            _db.Assets.Add(item);
            await _db.SaveChangesAsync();

            return item;
        }

        public async Task<List<AssetItem>> List()
        {
            return await _db.Assets
                .OrderByDescending(a => a.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<AssetItem> Get(Guid id)
        {
            return await _db.Assets.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<(byte[] data, string contentType, string downloadName)> Download(Guid id)
        {
            var item = await Get(id);
            if (item == null) return (null, null, null);

            var path = Path.Combine(_uploadDir, item.StoredFileName);
            if (!File.Exists(path)) return (null, null, null);

            var bytes = await File.ReadAllBytesAsync(path);
            return (bytes, item.ContentType ?? "application/octet-stream", item.OriginalFileName);
        }

        public async Task<AssetItem> UpdateMeta(Guid id, string name, string tags)
        {
            var item = await Get(id);
            if (item == null) return null;

            if (!string.IsNullOrWhiteSpace(name))
                item.Name = name.Trim();
            if (tags != null)
                item.Tags = tags;

            await _db.SaveChangesAsync();
            return item;
        }

        public async Task<bool> Delete(Guid id)
        {
            var item = await Get(id);
            if (item == null) return false;

            _db.Assets.Remove(item);
            await _db.SaveChangesAsync();

            // Best-effort file delete
            try
            {
                var path = Path.Combine(_uploadDir, item.StoredFileName);
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete file {FileName} for asset {AssetId}", item.StoredFileName, id);
            }

            return true;
        }
    }
}
