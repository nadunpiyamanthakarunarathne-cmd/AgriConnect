using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgriConnect.Shared.Contracts;

namespace AgriConnect.Admin.Web.Services;

public class ApiUnauthorizedException : Exception { }

/// <summary>Typed HTTP client: the ONLY place the web app talks to the API (through the gateway).</summary>
public class AdminApiClient(HttpClient http, IHttpContextAccessor accessor)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private void Authorize()
    {
        var token = accessor.HttpContext?.User.FindFirst("access_token")?.Value;
        http.DefaultRequestHeaders.Authorization = token is null ? null : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<LoginResponse?> LoginAsync(string username, string password)
    {
        var res = await http.PostAsJsonAsync("api/admin/login", new LoginRequest { Username = username, Password = password }, Json);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<LoginResponse>(Json) : null;
    }

    public Task<AnalyticsSummaryDto?> GetSummaryAsync() => GetAsync<AnalyticsSummaryDto>("api/admin/analytics/summary");

    public Task<PagedResult<UserDto>?> GetUsersAsync(UserRole? role, AccountStatus? status, string? search, int page) =>
        GetAsync<PagedResult<UserDto>>($"api/admin/users?page={page}&pageSize=10" +
            (role.HasValue ? $"&role={role}" : "") + (status.HasValue ? $"&status={status}" : "") +
            (string.IsNullOrWhiteSpace(search) ? "" : $"&search={Uri.EscapeDataString(search)}"));

    public async Task<string?> ChangeStatusAsync(int id, AccountStatus status, string? reason)
    {
        Authorize();
        var res = await http.PutAsJsonAsync($"api/admin/users/{id}/status",
            new UpdateStatusRequest { Status = status, Reason = reason }, Json);
        if (res.StatusCode == HttpStatusCode.Unauthorized) throw new ApiUnauthorizedException();
        if (res.IsSuccessStatusCode) return null;
        try { return (await res.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("error").GetString(); }
        catch { return "The request failed."; }
    }

    public Task<PagedResult<TransactionDto>?> GetTransactionsAsync(string? eventType, string? source, DateTime? from, DateTime? to, int page) =>
        GetAsync<PagedResult<TransactionDto>>($"api/admin/transactions?page={page}&pageSize=15" +
            (string.IsNullOrWhiteSpace(eventType) ? "" : $"&eventType={Uri.EscapeDataString(eventType)}") +
            (string.IsNullOrWhiteSpace(source) ? "" : $"&source={Uri.EscapeDataString(source)}") +
            (from.HasValue ? $"&from={from.Value:yyyy-MM-dd'T'HH:mm:ss}" : "") +
            (to.HasValue ? $"&to={to.Value:yyyy-MM-dd'T'HH:mm:ss}" : ""));

    public Task<PagedResult<AuditLogDto>?> GetAuditLogsAsync(int page) =>
        GetAsync<PagedResult<AuditLogDto>>($"api/admin/audit-logs?page={page}&pageSize=15");

    private async Task<T?> GetAsync<T>(string url)
    {
        Authorize();
        var res = await http.GetAsync(url);
        if (res.StatusCode == HttpStatusCode.Unauthorized) throw new ApiUnauthorizedException();
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<T>(Json);
    }
}
