namespace YouTubeCrawler.Api.Models;

public class Comment
{
    public string Id { get; set; } = string.Empty;
    public string Source { get; set; } = "YouTube";
    public string VideoId { get; set; } = string.Empty;
    public string VideoTitle { get; set; } = string.Empty;
    public string ChannelName { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int LikeCount { get; set; }
    public DateTime PublishedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
