using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Controllers;

[ApiController]
[Route("api/admin/routes")]
[Authorize(Roles = "Admin")]
public class AdminRoutesController : ControllerBase
{
    private readonly FlightOpsDbContext _db;

    public AdminRoutesController(FlightOpsDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var routes = await _db.FixedRoutes.ToListAsync();
        return Ok(routes);
    }

    [HttpPost]
    public async Task<IActionResult> Create(FixedRoute route)
    {
        _db.FixedRoutes.Add(route);
        await _db.SaveChangesAsync();
        return Ok(route);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, FixedRoute updated)
    {
        if (id != updated.Id)
            return BadRequest("ID mismatch.");

        _db.Entry(updated).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var route = await _db.FixedRoutes.FindAsync(id);
        if (route == null) return NotFound();

        _db.FixedRoutes.Remove(route);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
