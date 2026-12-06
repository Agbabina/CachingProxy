
using CachingProxy.Data;
using CachingProxy.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient<ProxyService>();

builder.Services.AddScoped<ProxyRequestLogService>();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? "Data Source=cachingproxy.db";

builder.Services.AddDbContext<ProxyDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

var portIndex = Array.IndexOf(args, "--port");
var originIndex = Array.IndexOf(args, "--origin");

if (portIndex == -1 || portIndex + 1 >= args.Length)
    throw new ArgumentException("Missing --port argument.");

if (originIndex == -1 || originIndex + 1 >= args.Length)
    throw new ArgumentException("Missing --origin argument.");

if (!int.TryParse(args[portIndex + 1], out var port) ||
    port is < 1 or > 65535)
    throw new ArgumentException("Invalid port number.");

if (!Uri.TryCreate(args[originIndex + 1], UriKind.Absolute, out var origin) ||
    (origin.Scheme != Uri.UriSchemeHttp &&
     origin.Scheme != Uri.UriSchemeHttps))
    throw new ArgumentException("Invalid origin URL.");

app.Urls.Add($"http://localhost:{port}");

app.MapControllers();

app.MapGet("/", () => "Caching Proxy is running!");

app.Run();
