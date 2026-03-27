using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Infrastructure.Data;

namespace RevenueRecognition.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class SoftwaresController : ControllerBase
{
    private readonly AppDbContext _context;

    public SoftwaresController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetSoftwares()
    {
        var softwares = await _context.Softwares.ToListAsync();
        return Ok(softwares);
    }
}