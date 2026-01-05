using System.Text;
using YouTubeCrawler.Api.Models;

namespace YouTubeCrawler.Api.Services;

public class MarkdownStorageService : IMarkdownStorageService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<MarkdownStorageService> _logger;
    private readonly string _basePath;

    public MarkdownStorageService(IConfiguration configuration, ILogger<MarkdownStorageService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        _basePath = _configuration["DataStorage:BasePath"] ?? "./data";

        // Ensure the data directory exists
        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }

        var youtubeDir = Path.Combine(_basePath, "youtube");
        if (!Directory.Exists(youtubeDir))
        {
            Directory.CreateDirectory(youtubeDir);
        }
    }

    public async Task SaveCommentsAsync(string politicianName, List<Comment> comments)
    {
        try
        {
            var fileName = SanitizeFileName(politicianName);
            var filePath = Path.Combine(_basePath, "youtube", $"{fileName}.md");

            var markdown = GenerateMarkdown(politicianName, comments);

            await File.WriteAllTextAsync(filePath, markdown);

            _logger.LogInformation($"Saved {comments.Count} comments for {politicianName} to {filePath}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error saving comments for {politicianName}");
            throw;
        }
    }

    public async Task<string> GetStoredDataAsync(string politicianName)
    {
        try
        {
            var fileName = SanitizeFileName(politicianName);
            var filePath = Path.Combine(_basePath, "youtube", $"{fileName}.md");

            if (!File.Exists(filePath))
            {
                _logger.LogWarning($"No stored data found for {politicianName}");
                return string.Empty;
            }

            return await File.ReadAllTextAsync(filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving stored data for {politicianName}");
            throw;
        }
    }

    public async Task<List<string>> GetAllPoliticiansAsync()
    {
        try
        {
            var youtubeDir = Path.Combine(_basePath, "youtube");

            if (!Directory.Exists(youtubeDir))
            {
                return new List<string>();
            }

            var files = Directory.GetFiles(youtubeDir, "*.md");
            var politicians = files
                .Select(f => Path.GetFileNameWithoutExtension(f))
                .Select(name => name.Replace("-", " "))
                .ToList();

            return await Task.FromResult(politicians);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving politician list");
            throw;
        }
    }

    private string GenerateMarkdown(string politicianName, List<Comment> comments)
    {
        var sb = new StringBuilder();

        // Header
        sb.AppendLine($"# Comments for {politicianName}");
        sb.AppendLine();
        sb.AppendLine($"**Last Updated**: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");
        sb.AppendLine($"**Total Comments**: {comments.Count}");
        sb.AppendLine($"**Source**: YouTube");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();

        // Comments
        for (int i = 0; i < comments.Count; i++)
        {
            var comment = comments[i];

            sb.AppendLine($"## Comment #{i + 1}");
            sb.AppendLine($"- **Video**: [{comment.VideoTitle}](https://youtube.com/watch?v={comment.VideoId})");
            sb.AppendLine($"- **Channel**: {comment.ChannelName}");
            sb.AppendLine($"- **Author**: @{comment.Author}");
            sb.AppendLine($"- **Published**: {comment.PublishedAt:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"- **Likes**: {comment.LikeCount}");
            sb.AppendLine();
            sb.AppendLine("**Comment Text**:");
            sb.AppendLine($"> {comment.Text.Replace("\n", "\n> ")}");
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private string SanitizeFileName(string fileName)
    {
        // Replace spaces with hyphens and remove invalid characters
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = string.Join("", fileName.Split(invalidChars));
        sanitized = sanitized.Replace(" ", "-").ToLower();
        return sanitized;
    }
}
