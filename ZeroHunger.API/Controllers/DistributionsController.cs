using Microsoft.AspNetCore.Mvc;
using ZeroHunger.BLL.Services;
using ZeroHunger.DAL.Models;

namespace ZeroHunger.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DistributionsController : ControllerBase
{
    private readonly DistributionService _service;

    public DistributionsController(
        DistributionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var distributions = await _service.GetAllAsync();

        return Ok(distributions);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var distribution = await _service.GetByIdAsync(id);

        if (distribution == null)
            return NotFound();

        return Ok(distribution);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Distribution distribution)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateAsync(distribution);

        if (result == null)
            return BadRequest(
                "Request not found or food has not been collected.");

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.DistributionId },
            result);
    }
}