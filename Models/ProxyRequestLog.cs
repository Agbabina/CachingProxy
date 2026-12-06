
namespace CachingProxy.Models;

public class ProxyRequestLog
{
    public int Id { get; set; }
    public string Path { get; set; } = string.Empty;
    public string OriginUrl { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public long ResponseTimeMs { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
}
