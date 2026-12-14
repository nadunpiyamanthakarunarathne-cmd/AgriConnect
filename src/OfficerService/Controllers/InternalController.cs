using Microsoft.AspNetCore.Mvc;
using OfficerService.Services;
using AgriConnect.Shared.Contracts.Internal;
using AgriConnect.Shared.Contracts.Security;

namespace OfficerService.Controllers;

[ApiController, Route("internal/quotations"), ServiceKeyAuthorize]
public class InternalController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Receive(QuotationMessage message, [FromServices] ICaseService cases)
    {
        await cases.AddQuotationAsync(message);
        return Ok();
    }
}
