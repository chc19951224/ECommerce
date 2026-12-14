namespace ECommerce.Api.Contracts.Request.Category;

public class CreateCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public required IFormFile Image { get; set; }
}