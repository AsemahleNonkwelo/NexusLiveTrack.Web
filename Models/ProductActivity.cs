using Azure;
using Azure.Data.Tables;

namespace NexusLiveTrack.Web.Models
{
    public class ProductActivity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Electronics";

        public string RowKey { get; set; } =
            Guid.NewGuid().ToString();

        public string Activity { get; set; } = "";

        public DateTimeOffset? Timestamp { get; set; }

        public ETag ETag { get; set; }
    }
}