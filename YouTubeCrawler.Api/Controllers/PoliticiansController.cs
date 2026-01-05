using Microsoft.AspNetCore.Mvc;
using YouTubeCrawler.Api.Models.DTOs;
using YouTubeCrawler.Api.Services;

namespace YouTubeCrawler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PoliticiansController : ControllerBase
{
    private readonly IMarkdownStorageService _storageService;
    private readonly ILogger<PoliticiansController> _logger;

    public PoliticiansController(
        IMarkdownStorageService storageService,
        ILogger<PoliticiansController> logger)
    {
        _storageService = storageService;
        _logger = logger;
    }

    /// <summary>
    /// Get list of all tracked politicians
    /// </summary>
    /// <returns>List of politicians with their data summaries</returns>
    [HttpGet]
    public async Task<ActionResult<List<string>>> GetPoliticians()
    {
        try
        {
            var politicians = await _storageService.GetAllPoliticiansAsync();
            return Ok(politicians);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving politicians list");
            return StatusCode(500, $"An error occurred while fetching politicians: {ex.Message}");
        }
    }
}
