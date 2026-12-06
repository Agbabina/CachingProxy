
using System.Diagnostics;
using CachingProxy.Services;
using Microsoft.AspNetCore.Mvc;

namespace CachingProxy.Controllers;

[ApiController]
[Route("proxy")]
public class ProxyController : ControllerBase
{
    private readonly ProxyService _proxyService;
    private readonly ProxyRequestLogService _logService;
    private readonly IConfiguration _configuration;

    public ProxyController(
        ProxyService proxyService,
        ProxyRequestLogService logService,
        IConfiguration configuration)
    {
        _proxyService = proxyService;
        _logService = logService;
        _configuration = configuration;
    }

    [HttpGet("{**path}")]
    public async Task<IActionResult> Forward(string? path)
    {
        path ??= string.Empty;

        var baseUrl = _configuration["ApiSettings:BaseUrl"]
            ?? throw new InvalidOperationException("Origin URL is missing.");

        var fullUrl = new Uri(
            new Uri(baseUrl.TrimEnd('/') + "/"),
            path);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var result = await _proxyService.ForwardRequestAsync(path);

            stopwatch.Stop();

            await _logService.LogAsync(
                path,
                fullUrl.ToString(),
                200,
                stopwatch.ElapsedMilliseconds);

            return Content(result, "application/json");
        }
        catch (HttpRequestException)
        {
            stopwatch.Stop();

            await _logService.LogAsync(
                path,
                fullUrl.ToString(),
                502,
                stopwatch.ElapsedMilliseconds);

            return StatusCode(502, new
            {
                message = "The origin server could not be reached."
            });
        }
    }

    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs()
    {
        var logs = await _logService.GetAllAsync();

        return Ok(logs);
    }
}
