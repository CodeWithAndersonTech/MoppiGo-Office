namespace MoppiGo.Office.Models.ViewModels;

public class RegionServiceStatsViewModel
{
    public int RegionId { get; set; }
    public string RegionName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public int ActiveServicesCount { get; set; }
    public int InactiveServicesCount { get; set; }
    public int TotalServicesCount { get; set; }
}

public class RegionServiceDetailViewModel
{
    public int RegionId { get; set; }
    public string RegionName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public List<RegionServiceItem> Services { get; set; } = new();
}

public class RegionServiceItem
{
    public int PartnerServiceId { get; set; }
    public int SystemServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceDescription { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public bool HasPrice { get; set; }
    public bool IsActive { get; set; }
}




