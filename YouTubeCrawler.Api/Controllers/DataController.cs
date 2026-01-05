using Microsoft.AspNetCore.Mvc;
using YouTubeCrawler.Api.Services;

namespace YouTubeCrawler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataController : ControllerBase
{
    private readonly IMarkdownStorageService _storageService;
    private readonly ILogger<DataController> _logger;

    public DataController(
        IMarkdownStorageService storageService,
        ILogger<DataController> logger)
    {
        _storageService = storageService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieve stored markdown data for a specific politician
    /// </summary>
    /// <param name="politicianName">Name of the politician</param>
    /// <returns>Markdown content</returns>
    [HttpGet("{politicianName}")]
    public async Task<ActionResult<string>> GetStoredData(string politicianName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(politicianName))
            {
                return BadRequest("Politician name is required");
            }

            var data = await _storageService.GetStoredDataAsync(politicianName);

            if (string.IsNullOrEmpty(data))
            {
                return NotFound($"No stored data found for {politicianName}");
            }

            return Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error retrieving stored data for {politicianName}");
            return StatusCode(500, $"An error occurred while retrieving data: {ex.Message}");
        }
    }
}
