namespace MoppiGo.Office.Models;

public class PartnerService
{
    public int Id { get; set; }
    public int PartnerId { get; set; }
    public int SystemServiceId { get; set; }
    public bool IsActive { get; set; } = true;
    public SystemService? SystemService { get; set; }
}




