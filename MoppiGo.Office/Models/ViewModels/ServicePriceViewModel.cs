namespace MoppiGo.Office.Models.ViewModels;

public class ServicePriceViewModel
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceDescription { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public List<RegionPriceViewModel> RegionPrices { get; set; } = new();
}

public class RegionPriceViewModel
{
    public int RegionId { get; set; }
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public decimal? Price { get; set; }
}

public class RegionPriceInput
{
    public int RegionId { get; set; }
    public decimal? Price { get; set; }
}





