using Microsoft.AspNetCore.Mvc;
using ServiceBusMessagePoster.Models;
using ServiceBusMessagePoster.Services;

namespace ServiceBusMessagePoster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExtractorController : ControllerBase
    {
        private readonly IBlobStorageService _blobStorageService;
        private readonly IServiceBusService _serviceBusService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ExtractorController> _logger;

        public ExtractorController(IBlobStorageService blobStorageService, IServiceBusService serviceBusService, IConfiguration configuration, ILogger<ExtractorController> logger)
        {
            _blobStorageService = blobStorageService;
            _serviceBusService = serviceBusService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Accepts a JSON payload with correlationId (GUID) and a file, then uploads it to blob storage and posts a message to the Service Bus.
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

                var containerName = _configuration.GetValue<string>("StorageOptions:ContainerName") ?? "files";
                // Create Service Bus message
                var blobName = $"/{containerName}/{DateTime.UtcNow:O}-{file.FileName}";
                var extractorMessage = new SBExtractorMessage
                {
                    Message = new ExtractorMessageDetails
                    {
                        CorrelationId = correlationId.ToString(),
                        AttachmentUrls = new List<string> { blobName }
                    }
                };

                // Send message to Service Bus
                await _serviceBusService.SendMessageAsync("extractor", extractorMessage);

                return Ok(new
                {
                    correlationId,
                    fileName = file.FileName,
                    fileSize = file.Length,
                    blobUri = blobUri.ToString(),
                    message = "File processed, uploaded successfully, and message posted to Service Bus"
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
