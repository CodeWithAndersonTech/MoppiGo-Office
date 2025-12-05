namespace MoppiGo.Office.Models.ViewModels;

public class RegionServiceViewModel
{
    public int RegionId { get; set; }
    public string RegionName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public List<ServicePriceInfo> Services { get; set; } = new();
}

public class ServicePriceInfo
{
    public int PartnerServiceId { get; set; }
    public int SystemServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public bool HasPrice { get; set; }
}




