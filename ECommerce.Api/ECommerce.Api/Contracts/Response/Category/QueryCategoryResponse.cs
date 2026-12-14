namespace ECommerce.Api.Contracts.Response.Category;

public class QueryCategoryResponse
{
    public int Id { get; set; }
    public int ImageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = string.Empty;
    public DateTimeOffset CreateTime { get; set; }
    public DateTimeOffset UpdateTime { get; set; }
}