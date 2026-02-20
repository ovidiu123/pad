using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AssetService.Services;

namespace AssetService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assets;

        public AssetsController(IAssetService assets)
        {
            _assets = assets;
        }

        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok(new
            {
                serviceName = "Asset Management Service",
                status = "Running",
                timestamp = DateTime.UtcNow
            });
        }

        [HttpPost("upload")]
        [RequestSizeLimit(50_000_000)] // 50MB
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string uploader, [FromForm] string tags)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                var item = await _assets.Upload(file, uploader, tags);
                sw.Stop();
                return Ok(new { asset = item, uploadMs = sw.ElapsedMilliseconds });
            }
            catch (Exception ex)
            {
                sw.Stop();
                return BadRequest(new { error = ex.Message, uploadMs = sw.ElapsedMilliseconds });
            }
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var items = await _assets.List();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var item = await _assets.Get(id);
            if (item == null) return NotFound(new { message = "Asset not found." });
            return Ok(item);
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var (data, contentType, downloadName) = await _assets.Download(id);
            if (data == null) return NotFound(new { message = "File not found." });

            return File(data, contentType, downloadName);
        }

        public class UpdateMetaRequest
        {
            public string Name { get; set; }
            public string Tags { get; set; }
        }

        [HttpPatch("{id}/meta")]
        public async Task<IActionResult> UpdateMeta(Guid id, [FromBody] UpdateMetaRequest req)
        {
            var item = await _assets.UpdateMeta(id, req?.Name, req?.Tags);
            if (item == null) return NotFound(new { message = "Asset not found." });
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _assets.Delete(id);
            return Ok(new { deleted = ok });
        }
    }
}
