namespace YouTubeCrawler.Api.Models.DTOs;

public class CommentResponse
{
    public string PoliticianName { get; set; } = string.Empty;
    public int TotalCommentsRetrieved { get; set; }
    public DateTime RetrievedAt { get; set; }
    public List<Comment> Comments { get; set; } = new();
}
