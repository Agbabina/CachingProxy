
using CachingProxy.Data;
using CachingProxy.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpClient<ProxyService>();
builder.Services.AddScoped<ProxyRequestLogService>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=cachingproxy.db";

builder.Services.AddDbContext<ProxyDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

app.MapControllers();
app.MapGet("/", () => "Caching Proxy is running!");

app.Run();
