namespace ECommerce.Api.Contracts.DTOs.Category;

public class CreateCategoryDTO
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public required IFormFile Image { get; set; }
    public string ImagePath { get; set; } = string.Empty;
}