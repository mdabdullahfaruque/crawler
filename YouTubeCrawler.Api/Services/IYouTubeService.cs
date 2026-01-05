using YouTubeCrawler.Api.Models;

namespace YouTubeCrawler.Api.Services;

public interface IYouTubeService
{
    Task<List<Comment>> GetCommentsForPoliticianAsync(string politicianName, int maxResults, string orderBy = "relevance");
}
