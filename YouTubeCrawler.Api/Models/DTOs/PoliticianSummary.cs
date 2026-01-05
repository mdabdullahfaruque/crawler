namespace YouTubeCrawler.Api.Models.DTOs;

public class PoliticianSummary
{
    public string Name { get; set; } = string.Empty;
    public int TotalComments { get; set; }
    public DateTime LastUpdated { get; set; }
}
