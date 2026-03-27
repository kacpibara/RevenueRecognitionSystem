using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.DTOs;
using RevenueRecognition.Domain.Models;
using RevenueRecognition.Infrastructure.Data;

namespace RevenueRecognition.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("individual")]
    public async Task<IActionResult> GetIndividualClients()
    {
        var clients = await _context.IndividualClients.ToListAsync();
        return Ok(clients);
    }

    [HttpGet("company")]
    public async Task<IActionResult> GetCompanyClients()
    {
        var clients = await _context.CompanyClients.ToListAsync();
        return Ok(clients);
    }
    
    [HttpPost("individual")]
    public async Task<IActionResult> AddIndividualClient(CreateIndividualClientRequest request)
    {
        var peselExists = await _context.IndividualClients
            .AnyAsync(c => c.Pesel == request.Pesel);

        if (peselExists)
        {
            return BadRequest("Klient z podanym numerem PESEL już istnieje w systemie.");
        }

        var client = new IndividualClient(request.Pesel)
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address
        };

        _context.IndividualClients.Add(client);
        await _context.SaveChangesAsync();

        return Created("", new { Id = client.Id });
    }
    
    [HttpPut("individual/{id}")]
    public async Task<IActionResult> UpdateIndividualClient(int id, UpdateIndividualClientRequest request)
    {
        var client = await _context.IndividualClients.FindAsync(id);
        
        if (client == null)
        {
            return NotFound($"Nie znaleziono klienta o ID: {id}");
        }

        client.FirstName = request.FirstName;
        client.LastName = request.LastName;
        client.Email = request.Email;
        client.PhoneNumber = request.PhoneNumber;
        client.Address = request.Address;

        await _context.SaveChangesAsync();

        return Ok("Dane klienta zostały zaktualizowane.");
    }

    [HttpDelete("individual/{id}")]
    public async Task<IActionResult> DeleteIndividualClient(int id)
    {
        var client = await _context.IndividualClients.FindAsync(id);
        
        if (client == null)
        {
            return NotFound($"Nie znaleziono klienta o ID: {id}");
        }
        
        client.IsDeleted = true;

        await _context.SaveChangesAsync();

        return NoContent(); 
    }
}