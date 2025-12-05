namespace MoppiGo.Office.Models;

public class Partner
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? OAuthProvider { get; set; } // "Google", "Apple", null for regular login
    public string? OAuthProviderId { get; set; } // External provider user ID
}

