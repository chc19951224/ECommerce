namespace ECommerce.Api.Contracts.Request.Product;

public class CreateProductRequest
{
    public int CategoryId { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public List<IFormFile> Images { get; set; } = new();
}
