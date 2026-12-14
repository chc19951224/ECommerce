namespace ECommerce.Api.Contracts;

public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string AvatarPath { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public DateTime CreateDatetime { get; set; }
    public DateTime UpdateDatetime { get; set; }
}