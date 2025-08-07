using Microsoft.AspNetCore.Mvc;
using Threem.File.UploaderKit;
using Threem.File.UploaderKit.Interfaces;

namespace UploaderKitTestApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Consumes("multipart/form-data")]
    public class FileUploadController : ControllerBase
    {
        private readonly IFileUploader _fileUploader;
        private readonly ILogger<FileUploadController> _logger;

        public FileUploadController(
            IFileUploader fileUploader,
            ILogger<FileUploadController> logger)
        {
            _fileUploader = fileUploader;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
   [FromForm] IFormFile file,
   [FromQuery] string clientId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is required.");
            }

            await _fileUploader.UploadAsync(file, clientId, new Dictionary<string, object>
{
    { "status", "uploaded" },
    { "uploadedBy", "API" }
});

            return Ok(new { Message = "Upload successful" });
        }
    }
}
