
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using AzureBlobProject.Models;

namespace AzureBlobProject.Services
{
    public class BlobService : IBlobService
    {
        private readonly BlobServiceClient _blobClient;

        public BlobService(BlobServiceClient blobClient)
        {
            _blobClient = blobClient;
        }

        public async Task<bool> CreateBlob(string name, IFormFile file, string containerName, Blob blob)
        {
            var _containerClient = _blobClient.GetBlobContainerClient(containerName);
            var blobClient = _containerClient.GetBlobClient(name);
            var headers = new Azure.Storage.Blobs.Models.BlobHttpHeaders()
            {
                ContentType = file.ContentType
            };

            IDictionary<string, string> metadata = new Dictionary<string, string>();
            metadata.Add("Title", name);
            metadata["Comment"] = name;

            var result = await blobClient.UploadAsync(file.OpenReadStream(), headers);
            if (result != null)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteBlob(string name, string containerName)
        {
            var _containerClient = _blobClient.GetBlobContainerClient(containerName);
            var blobClient = _containerClient.GetBlobClient(name);
            return await blobClient.DeleteIfExistsAsync();
        }

        public async Task<string> GetBlob(string name, string containerName)
        {
            BlobContainerClient _containerClient = _blobClient.GetBlobContainerClient(containerName);
            var blobClient = _containerClient.GetBlobClient(name);
            if (blobClient != null)
            {
                return blobClient.Uri.AbsoluteUri;
            }
            return "";
        }

        public async Task<List<string>> GetAllBlobs(string containerName)
        {
            BlobContainerClient _containerClient = _blobClient.GetBlobContainerClient(containerName);
            var blobs = _containerClient.GetBlobsAsync();
            var BlobNames = new List<string>();
            await foreach (var item in blobs)
            {
                BlobNames.Add(item.Name);
            }
            return BlobNames;
        }

        public Task<List<Blob>> GetAllBlobsWithUri(string containerName)
        {
            throw new NotImplementedException();
        }
    }
}
