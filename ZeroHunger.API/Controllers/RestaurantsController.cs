using Microsoft.AspNetCore.Mvc;
using ZeroHunger.BLL.Services;
using ZeroHunger.DAL.Models;

namespace ZeroHunger.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RestaurantsController : ControllerBase
{
    private readonly RestaurantService _service;

    public RestaurantsController(RestaurantService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var restaurants = await _service.GetAllAsync();

        return Ok(restaurants);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var restaurant = await _service.GetByIdAsync(id);

        if (restaurant == null)
            return NotFound();

        return Ok(restaurant);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Restaurant restaurant)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateAsync(restaurant);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.RestaurantId },
            result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        Restaurant restaurant)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.UpdateAsync(id, restaurant);

        if (!result)
            return NotFound();

        return Ok("Restaurant updated successfully.");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound();

        return Ok("Restaurant deleted successfully.");
    }
}

