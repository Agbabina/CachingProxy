namespace CachingProxy.Services
{
    public class ProxyService
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;

        public ProxyService(HttpClient httpClient, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.configuration = configuration;
        }

        public async Task<string> ForwardRequestAsync(string path)
        {
            string baseUrl = configuration["ApiSettings:BaseUrl"]
                ?? throw new InvalidOperationException("ApiSettings:BaseUrl is missing from configuration.");

            // Safely combine baseUrl and path without worrying about double/missing slashes
            var fullUrl = new Uri(new Uri(baseUrl), path);

            return await httpClient.GetStringAsync(fullUrl);
        }
    }
}
