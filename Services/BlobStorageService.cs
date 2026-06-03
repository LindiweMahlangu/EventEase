using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace EventEase.Services
{
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private const string ContainerName = "venue-images";

        public BlobStorageService(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }

        public async Task<string> UploadImageAsync(IFormFile imageFile)
        {
            // Get or create the container
            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);

            // Create the container if it doesn't exist, with public read access
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            // Generate a unique filename to avoid collisions
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(imageFile.FileName)}";

            var blobClient = containerClient.GetBlobClient(fileName);

            // Upload the file stream
            using (var stream = imageFile.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, new BlobHttpHeaders
                {
                    ContentType = imageFile.ContentType
                });
            }

            // Return the blob URL
            return blobClient.Uri.ToString();
        }

        public async Task DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            var uri = new Uri(imageUrl);
            // Extract the blob name from the URL (last segment)
            var blobName = uri.Segments.Last();

            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync();
        }
    }
}