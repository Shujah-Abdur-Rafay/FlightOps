using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Controllers;

[ApiController]
[Route("api/admin/routes")]
[Authorize(Roles = "Admin")]
public class FixedRouteController : ControllerBase
{
    private readonly FlightOpsDbContext _context;

    public FixedRouteController(FlightOpsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetRoutes()
    {
        return Ok(await _context.FixedRoutes.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> AddRoute(FixedRoute route)
    {
        _context.FixedRoutes.Add(route);
        await _context.SaveChangesAsync();
        return Ok(route);
    }
}
