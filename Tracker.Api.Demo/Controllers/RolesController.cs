using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tracker.Api.Demo.Database;
using Tracker.Api.Demo.DTOs;
using Tracker.AspNet.Attributes;

namespace Tracker.Api.Demo.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class RolesController(DatabaseContext dbContext) : ControllerBase
{
    [HttpGet]
    [Track(["roles"])]
    public async Task<IActionResult> GetAll([FromQuery] int take, [FromQuery] int skip)
    {
        var roles = await dbContext.Roles
            .OrderByDescending(o => o.CreatedAt)
            .Skip(skip)
            .Take(take)
            .Select(o => new RoleDto(o.Id, o.Name))
            .ToListAsync();
        return Ok(roles);
    }
}
