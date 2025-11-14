using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace ServiceBusMessagePoster.Services
{
    /// <summary>
    /// Service for handling Azure Blob Storage operations.
    /// </summary>
    public interface IBlobStorageService
    {
        /// <summary>
        /// Uploads a file to Azure Blob Storage.
        /// </summary>
        /// <param name="containerName">The blob container name</param>
        /// <param name="file">The file to upload</param>
        /// <param name="correlationId">The correlation ID for tracking</param>
        /// <returns>The URI of the uploaded blob</returns>
        Task<Uri> UploadFileAsync(string containerName, IFormFile file, Guid correlationId);
    }

    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;
        private readonly ILogger<BlobStorageService> _logger;

        public BlobStorageService(BlobContainerClient containerClient, ILogger<BlobStorageService> logger)
        {
            _containerClient = containerClient;
            _logger = logger;
        }

        public async Task<Uri> UploadFileAsync(string containerName, IFormFile file, Guid correlationId)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    throw new ArgumentException("File is null or empty", nameof(file));
                }

                // Create a unique blob name using correlation ID and original filename
                var blobName = $"{DateTime.UtcNow:O}-{file.FileName}";

                _logger.LogInformation("Uploading file {FileName} to blob storage with correlation ID {CorrelationId}",
                    file.FileName, correlationId);

                // Upload the file
                using (var stream = file.OpenReadStream())
                {
                    var uploadOptions = new BlobUploadOptions
                    {
                        Metadata = new Dictionary<string, string>
                        {
                            { "correlationId", correlationId.ToString() },
                            { "originalFileName", file.FileName }
                        }
                    };  

                    await _containerClient.UploadBlobAsync(blobName, stream);
                }

                // Get the uploaded blob URI
                var blobClient = _containerClient.GetBlobClient(blobName);
                var blobUri = blobClient.Uri;

                _logger.LogInformation("File {FileName} uploaded successfully to {BlobUri}",
                    file.FileName, blobUri);

                return blobUri;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file {FileName} with correlation ID {CorrelationId}",
                    file.FileName, correlationId);
                throw;
            }
        }
    }
}
