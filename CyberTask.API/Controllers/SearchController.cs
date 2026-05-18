using System.Security.Claims;
using CyberTask.API.CQRS.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CyberTask.API.Controllers;

[ApiController]
[Route("api/search")]
[Authorize]
public class SearchController(SearchQuery query) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string q = "") =>
        Ok(await query.ExecuteAsync(q, CurrentUserId));
}
