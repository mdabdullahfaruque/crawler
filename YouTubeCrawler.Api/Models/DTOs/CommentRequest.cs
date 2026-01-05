namespace YouTubeCrawler.Api.Models.DTOs;

public class CommentRequest
{
    public string PoliticianName { get; set; } = string.Empty;
    public int MaxResults { get; set; } = 50;
    public string OrderBy { get; set; } = "relevance"; // "relevance" or "time"
}
