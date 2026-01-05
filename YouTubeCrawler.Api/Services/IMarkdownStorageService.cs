using YouTubeCrawler.Api.Models;

namespace YouTubeCrawler.Api.Services;

public interface IMarkdownStorageService
{
    Task SaveCommentsAsync(string politicianName, List<Comment> comments);
    Task<string> GetStoredDataAsync(string politicianName);
    Task<List<string>> GetAllPoliticiansAsync();
}
