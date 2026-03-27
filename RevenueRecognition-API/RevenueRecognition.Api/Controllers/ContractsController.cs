using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Domain.Models;
using RevenueRecognition.Infrastructure.Data;
using RevenueRecognition.Infrastructure.Services;
using RevenueRecognition.Api.DTOs;

namespace RevenueRecognition.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly ContractService _contractService;
    private readonly AppDbContext _context;

    public ContractsController(ContractService contractService, AppDbContext context)
    {
        _contractService = contractService;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetContracts()
    {
        var contracts = await _context.Contracts
            .Include(c => c.Software)
            .Select(c => new {
                c.Id,
                c.ClientId,
                SoftwareName = c.Software.Name,
                c.StartDate,
                c.EndDate,
                c.FinalPrice,
                c.IsPaid,
                c.IsSigned
            })
            .ToListAsync();

        return Ok(contracts);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateContract(CreateContractRequest request)
    {
        var id = await _contractService.CreateContractAsync(
            request.ClientId, request.SoftwareId, request.UpdateYears, request.Start, request.End);
        
        return Created("", new { Id = id });
    }
    
    [HttpPost("{id}/pay")]
    public async Task<IActionResult> PayContract(int id, [FromBody] PaymentRequestDto request)
    {
        try
        {
            await _contractService.RegisterPaymentAsync(id, request.Amount);
            return Ok(new { Message = "Płatność zaksięgowana pomyślnie." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
