using Microsoft.AspNetCore.Mvc;
using YouTubeCrawler.Api.Models.DTOs;
using YouTubeCrawler.Api.Services;

namespace YouTubeCrawler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly IYouTubeService _youtubeService;
    private readonly IMarkdownStorageService _storageService;
    private readonly ILogger<CommentsController> _logger;

    public CommentsController(
        IYouTubeService youtubeService,
        IMarkdownStorageService storageService,
        ILogger<CommentsController> logger)
    {
        _youtubeService = youtubeService;
        _storageService = storageService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieve YouTube comments for a specific politician
    /// </summary>
    /// <param name="politicianName">Name of the politician</param>
    /// <param name="maxResults">Maximum number of comments to retrieve (1-500)</param>
    /// <param name="orderBy">Sort order: 'relevance' or 'time'</param>
    /// <returns>List of comments for the politician</returns>
    [HttpGet("youtube")]
    public async Task<ActionResult<CommentResponse>> GetYouTubeComments(
        [FromQuery] string politicianName,
        [FromQuery] int maxResults = 50,
        [FromQuery] string orderBy = "relevance")
    {
        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(politicianName))
            {
                return BadRequest("Politician name is required");
            }

            if (maxResults < 1 || maxResults > 500)
            {
                return BadRequest("MaxResults must be between 1 and 500");
            }

            if (orderBy != "relevance" && orderBy != "time")
            {
                return BadRequest("OrderBy must be 'relevance' or 'time'");
            }

            _logger.LogInformation($"Fetching comments for {politicianName}, maxResults: {maxResults}");

            // Fetch comments from YouTube
            var comments = await _youtubeService.GetCommentsForPoliticianAsync(politicianName, maxResults, orderBy);

            // Save to markdown file
            await _storageService.SaveCommentsAsync(politicianName, comments);

            // Return response
            var response = new CommentResponse
            {
                PoliticianName = politicianName,
                TotalCommentsRetrieved = comments.Count,
                RetrievedAt = DateTime.UtcNow,
                Comments = comments
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error fetching comments for {politicianName}");
            return StatusCode(500, $"An error occurred while fetching comments: {ex.Message}");
        }
    }
}
