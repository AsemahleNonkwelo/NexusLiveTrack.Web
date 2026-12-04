
using Azure.Data.Tables;
using NexusLiveTrack.Web.Models;

namespace NexusLiveTrack.Web.Services
{
    public class TableStorageService
    {
        private readonly TableClient _tableClient;

        public TableStorageService(IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("StorageConnection");

            var serviceClient =
                new TableServiceClient(connectionString);

            _tableClient = serviceClient.GetTableClient(
                "ProductTracking");

            _tableClient.CreateIfNotExists();
        }

        public void AddActivity(string activity)
        {
            var record = new ProductActivity
            {
                Activity = activity
            };

            _tableClient.AddEntity(record);
        }
    }
}
