using Microsoft.AspNetCore.Mvc;
using OfficerService.Services;
using Shared.Contracts;
using Shared.Contracts.Internal;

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
