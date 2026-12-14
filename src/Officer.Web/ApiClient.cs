using System.Net.Http.Headers;

namespace Officer.Web;

// one place for all calls to the API; adds the login token automatically
public class ApiClient
{
    public HttpClient Http { get; }

    public ApiClient(HttpClient http, IHttpContextAccessor context)
    {
        Http = http;
        var token = context.HttpContext?.User.FindFirst("token")?.Value;
        if (token != null)
            Http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}
