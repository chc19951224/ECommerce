namespace ECommerce.Api.Contracts.Response.Product;

public class CreateProductResponse
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public List<string> ImagePaths { get; set; } = new();
}