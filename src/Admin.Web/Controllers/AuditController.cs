using AgriConnect.Admin.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Admin.Web.Controllers;

[Authorize]
public class AuditController(AdminApiClient api) : Controller
{
    public async Task<IActionResult> Index(int page = 1) => View(await api.GetAuditLogsAsync(page));
}
