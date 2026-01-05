using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using YouTubeCrawler.Api.Models;

namespace YouTubeCrawler.Api.Services;

public class YouTubeService : IYouTubeService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<YouTubeService> _logger;
    private readonly Google.Apis.YouTube.v3.YouTubeService _youtubeClient;

    public YouTubeService(IConfiguration configuration, ILogger<YouTubeService> logger)
    {
        _configuration = configuration;
        _logger = logger;

        var apiKey = _configuration["YouTubeAPI:ApiKey"];
        
        _youtubeClient = new Google.Apis.YouTube.v3.YouTubeService(new BaseClientService.Initializer()
        {
            ApiKey = apiKey,
            ApplicationName = "YouTubeCrawler"
        });
    }

    public async Task<List<Comment>> GetCommentsForPoliticianAsync(string politicianName, int maxResults, string orderBy = "relevance")
    {
        try
        {
            var comments = new List<Comment>();

            // Step 1: Search for videos related to the politician
            var searchRequest = _youtubeClient.Search.List("snippet");
            searchRequest.Q = $"{politicianName} Bangladesh";
            searchRequest.Type = "video";
            searchRequest.Order = orderBy == "time" ? SearchResource.ListRequest.OrderEnum.Date : SearchResource.ListRequest.OrderEnum.Relevance;
            searchRequest.MaxResults = Math.Min(10, maxResults / 10); // Get up to 10 videos
            searchRequest.RegionCode = "BD"; // Bangladesh region

            var searchResponse = await searchRequest.ExecuteAsync();

            if (searchResponse.Items == null || !searchResponse.Items.Any())
            {
                _logger.LogWarning($"No videos found for politician: {politicianName}");
                return comments;
            }

            // Step 2: Get comments from each video
            foreach (var video in searchResponse.Items)
            {
                if (comments.Count >= maxResults)
                    break;

                var videoId = video.Id.VideoId;
                var videoTitle = video.Snippet.Title;
                var channelName = video.Snippet.ChannelTitle;

                try
                {
                    // Get comments for this video
                    var commentThreadRequest = _youtubeClient.CommentThreads.List("snippet");
                    commentThreadRequest.VideoId = videoId;
                    commentThreadRequest.TextFormat = CommentThreadsResource.ListRequest.TextFormatEnum.PlainText;
                    commentThreadRequest.Order = CommentThreadsResource.ListRequest.OrderEnum.Relevance;
                    commentThreadRequest.MaxResults = Math.Min(100, maxResults - comments.Count);

                    var commentThreadResponse = await commentThreadRequest.ExecuteAsync();

                    if (commentThreadResponse.Items != null)
                    {
                        foreach (var commentThread in commentThreadResponse.Items)
                        {
                            var topLevelComment = commentThread.Snippet.TopLevelComment;
                            var snippet = topLevelComment.Snippet;

                            var comment = new Comment
                            {
                                Id = topLevelComment.Id,
                                Source = "YouTube",
                                VideoId = videoId,
                                VideoTitle = videoTitle,
                                ChannelName = channelName,
                                Author = snippet.AuthorDisplayName,
                                Text = snippet.TextDisplay,
                                LikeCount = (int)(snippet.LikeCount ?? 0),
                                PublishedAt = snippet.PublishedAtDateTimeOffset?.DateTime ?? DateTime.UtcNow,
                                UpdatedAt = snippet.UpdatedAtDateTimeOffset?.DateTime
                            };

                            comments.Add(comment);

                            if (comments.Count >= maxResults)
                                break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Comments might be disabled for this video
                    _logger.LogWarning($"Could not retrieve comments for video {videoId}: {ex.Message}");
                }
            }

            _logger.LogInformation($"Retrieved {comments.Count} comments for {politicianName}");
            return comments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving comments for politician: {politicianName}");
            throw;
        }
    }
}
