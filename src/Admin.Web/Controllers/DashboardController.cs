using AgriConnect.Admin.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Admin.Web.Controllers;

[Authorize]
public class DashboardController(AdminApiClient api) : Controller
{
    public async Task<IActionResult> Index() => View(await api.GetSummaryAsync());
}
