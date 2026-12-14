using System.Text.Json.Serialization;

namespace ECommerce.Api.Contracts.Response.Product
{
    public class QueryProductResponse
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }

        [JsonIgnore]
        public string ImagePath { get; set; } = string.Empty;
        public List<string> ImagePaths { get; set; } = new();
    }
}
