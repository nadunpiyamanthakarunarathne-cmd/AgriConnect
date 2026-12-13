using AgriConnect.Admin.Web.Models;
using AgriConnect.Admin.Web.Services;
using AgriConnect.Shared.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Admin.Web.Controllers;

[Authorize]
public class UsersController(AdminApiClient api) : Controller
{
    public async Task<IActionResult> Index(UserRole? role, AccountStatus? status, string? search, int page = 1)
    {
        var vm = new UsersViewModel
        {
            Role = role, Status = status, Search = search,
            Result = await api.GetUsersAsync(role, status, search, page),
            Message = TempData["Message"] as string, Error = TempData["Error"] as string
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, AccountStatus status, string? reason, string? returnUrl)
    {
        var error = await api.ChangeStatusAsync(id, status, reason);
        if (error is null) TempData["Message"] = $"Account updated: {status}.";
        else TempData["Error"] = error;
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction(nameof(Index));
    }
}
