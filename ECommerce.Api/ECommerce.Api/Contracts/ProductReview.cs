namespace ECommerce.Api.Contracts;

public class ProductReview
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public decimal Rate { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreateDatetime { get; set; }
    public DateTime UpdateDatetime { get; set; }
}
