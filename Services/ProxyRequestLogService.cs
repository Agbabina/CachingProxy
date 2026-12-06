
using CachingProxy.Data;
using CachingProxy.Models;
using Microsoft.EntityFrameworkCore;

namespace CachingProxy.Services;

public class ProxyRequestLogService
{
    private readonly ProxyDbContext _context;

    public ProxyRequestLogService(ProxyDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(
        string path,
        string originUrl,
        int statusCode,
        long responseTimeMs)
    {
        var log = new ProxyRequestLog
        {
            Path = path,
            OriginUrl = originUrl,
            StatusCode = statusCode,
            ResponseTimeMs = responseTimeMs,
            RequestedAt = DateTime.UtcNow
        };

        _context.RequestLogs.Add(log);

        await _context.SaveChangesAsync();
    }

    public async Task<List<ProxyRequestLog>> GetAllAsync()
    {
        return await _context.RequestLogs
     .AsNoTracking()
     .OrderByDescending(log => log.RequestedAt)
     .Take(100) // Limit results to avoid memory spikes
     .ToListAsync();

    }
}
