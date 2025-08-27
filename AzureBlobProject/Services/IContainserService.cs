namespace AzureBlobProject.Services
{
    public interface IContainserService
    {
        Task<List<string>> GetAllContainerAndBlobs();
        Task<List<string>> GetAllContainer();
        Task CreateContainer(string containerName);
        Task DeleteContainr(string containerName);
    }
}
