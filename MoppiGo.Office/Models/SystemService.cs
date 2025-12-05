namespace MoppiGo.Office.Models;

public class SystemService
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public ServiceCategory? Category { get; set; }
}




