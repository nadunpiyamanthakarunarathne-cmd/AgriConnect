using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Officer.Web.Models;

namespace Officer.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApiClient _api;
    public HomeController(ApiClient api) => _api = api;

    public async Task<IActionResult> Index() =>
        View(await _api.Http.GetFromJsonAsync<Dashboard>("api/officers/me/dashboard"));

    public async Task<IActionResult> Pending()
    {
        ViewData["Title"] = "Pending queue";
        return View("Cases", await _api.Http.GetFromJsonAsync<List<Case>>("api/verifications/pending"));
    }

    public async Task<IActionResult> Decided()
    {
        ViewData["Title"] = "Decided cases";
        return View("Cases", await _api.Http.GetFromJsonAsync<List<Case>>("api/verifications/decided"));
    }

    public async Task<IActionResult> Details(string id) =>
        View(await _api.Http.GetFromJsonAsync<Case>($"api/verifications/{Uri.EscapeDataString(id)}"));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(string id, string decision, string? comment)
    {
        var path = decision == "approve" ? "approve" : "reject";
        var response = await _api.Http.PostAsJsonAsync($"api/verifications/{Uri.EscapeDataString(id)}/{path}", new { comment });
        TempData["Message"] = response.IsSuccessStatusCode
            ? "Decision saved"
            : "Not saved. A comment is required to reject, and a decided case cannot change.";
        return RedirectToAction("Details", new { id });
    }

    public async Task<IActionResult> Recommendations() =>
        View(await _api.Http.GetFromJsonAsync<List<RecommendationItem>>("api/recommendations"));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Recommend(string title, string advice, string? farmerId)
    {
        await _api.Http.PostAsJsonAsync("api/recommendations", new { title, advice, farmerId });
        return RedirectToAction("Recommendations");
    }

    public async Task<IActionResult> Report() =>
        View(await _api.Http.GetFromJsonAsync<Report>("api/compliance/report"));
}
