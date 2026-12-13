using AgriConnect.Admin.Web.Models;
using AgriConnect.Admin.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Admin.Web.Controllers;

[Authorize]
public class TransactionsController(AdminApiClient api) : Controller
{
    public async Task<IActionResult> Index(string? eventType, string? source, DateTime? from, DateTime? to, int page = 1)
    {
        // the "to" date is inclusive: search up to the last moment of that day
        DateTime? toInclusive = to?.Date.AddDays(1).AddSeconds(-1);
        return View(new TransactionsViewModel
        {
            EventType = eventType, Source = source, From = from, To = to,
            Result = await api.GetTransactionsAsync(eventType, source, from?.Date, toInclusive, page)
        });
    }
}
