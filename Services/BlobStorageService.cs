using Azure.Storage.Blobs;

namespace NexusLiveTrack.Web.Services
{
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;

        public BlobStorageService(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
        }

        public async Task<string> UploadImageAsync(
            Stream file,
            string fileName)
        {
            var container = _blobServiceClient
                .GetBlobContainerClient("product-images");

            await container.CreateIfNotExistsAsync();

            var blob = container.GetBlobClient(fileName);

            await blob.UploadAsync(file, overwrite: true);

            return blob.Name;
        }
    }
}
