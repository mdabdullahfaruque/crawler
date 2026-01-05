namespace YouTubeCrawler.Api.Models;

public class Politician
{
    public string Name { get; set; } = string.Empty;
    public string Party { get; set; } = "BNP";
    public List<Comment> Comments { get; set; } = new();
    public DateTime LastCrawled { get; set; }
    public int TotalComments => Comments.Count;
}
