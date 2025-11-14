using Microsoft.AspNetCore.Mvc;
using ServiceBusMessagePoster.Services;

namespace ServiceBusMessagePoster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExtractorController : ControllerBase
    {
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILogger<ExtractorController> _logger;

        public ExtractorController(IBlobStorageService blobStorageService, ILogger<ExtractorController> logger)
        {
            _blobStorageService = blobStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Accepts a JSON payload with correlationId (GUID) and a file, then uploads it to blob storage.
        /// </summary>
        /// <param name="correlationId">The correlation ID as a GUID</param>
        /// <param name="file">The file to process</param>
        [HttpPost]
        public async Task<IActionResult> ProcessFile([FromForm] Guid correlationId, [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file provided");
            }

            try
            {
                _logger.LogInformation("Processing file {FileName} with correlation ID {CorrelationId}",
                    file.FileName, correlationId);

                // Upload file to blob storage
                var blobUri = await _blobStorageService.UploadFileAsync("files", file, correlationId);

                return Ok(new
                {
                    correlationId,
                    fileName = file.FileName,
                    fileSize = file.Length,
                    blobUri = blobUri.ToString(),
                    message = "File processed and uploaded successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing file {FileName} with correlation ID {CorrelationId}",
                    file.FileName, correlationId);
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
