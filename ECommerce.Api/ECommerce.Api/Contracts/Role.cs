namespace ECommerce.Api.Contracts;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreateDatetime { get; set; }
    public DateTime UpdateDatetime { get; set; }
}