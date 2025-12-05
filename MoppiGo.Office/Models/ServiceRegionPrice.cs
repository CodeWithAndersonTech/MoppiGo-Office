namespace MoppiGo.Office.Models;

public class ServiceRegionPrice
{
    public int ServiceId { get; set; }
    public int RegionId { get; set; }
    public decimal? Price { get; set; }
    public Region? Region { get; set; }
}





