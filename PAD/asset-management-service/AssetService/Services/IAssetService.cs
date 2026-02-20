using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using AssetService.Models;

namespace AssetService.Services
{
    public interface IAssetService
    {
        Task<AssetItem> Upload(IFormFile file, string uploader, string tags);
        Task<List<AssetItem>> List();
        Task<AssetItem> Get(Guid id);
        Task<(byte[] data, string contentType, string downloadName)> Download(Guid id);
        Task<AssetItem> UpdateMeta(Guid id, string name, string tags);
        Task<bool> Delete(Guid id);
    }
}
