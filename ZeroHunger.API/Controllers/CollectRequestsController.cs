using Microsoft.AspNetCore.Mvc;
using ZeroHunger.BLL.Services;
using ZeroHunger.DAL.Models;

namespace ZeroHunger.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CollectRequestsController : ControllerBase
{
    private readonly CollectRequestService _service;

    public CollectRequestsController(
        CollectRequestService service)
    {
        _service = service;
    }


    // 1. Get all collect requests
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requests = await _service.GetAllAsync();

        return Ok(requests);
    }


    // 2. Get pending requests
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        var result = await _service.GetPendingAsync();

        return Ok(result);
    }


    // 3. Get urgent requests
    [HttpGet("urgent")]
    public async Task<IActionResult> GetUrgent()
    {
        var result = await _service.GetUrgentAsync();

        return Ok(result);
    }


    // 4. Get requests by restaurant
    [HttpGet("restaurant/{restaurantId}")]
    public async Task<IActionResult> GetByRestaurant(
        int restaurantId)
    {
        var result = await _service
            .GetByRestaurantAsync(restaurantId);

        return Ok(result);
    }


    // 5. Get requests by employee
    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployee(
        int employeeId)
    {
        var result = await _service
            .GetByEmployeeAsync(employeeId);

        return Ok(result);
    }


    // 6. Assign employee to request
    [HttpPost("{requestId}/assign/{employeeId}")]
    public async Task<IActionResult> AssignEmployee(
        int requestId,
        int employeeId)
    {
        var result = await _service.AssignEmployeeAsync(
            requestId,
            employeeId);

        if (!result)
            return NotFound(
                "Request or Employee not found.");

        return Ok(
            "Employee assigned successfully.");
    }


    // 7. Get completed request count
    [HttpGet("completed/count")]
    public async Task<IActionResult> GetCompletedCount()
    {
        var result = await _service.GetCompletedCountAsync();

        return Ok(new
        {
            completedRequests = result
        });
    }

    // 8. Get request by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _service.GetByIdAsync(id);

        if (request == null)
            return NotFound();

        return Ok(request);
    }

    // 9. Create new collect request
    [HttpPost]
    public async Task<IActionResult> Create(
        CollectRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.RequestId },
            result);
    }

    // 10. Update collect request
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        CollectRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _service.UpdateAsync(
            id,
            request);

        if (!result)
            return NotFound();

        return Ok(
            "Collect request updated successfully.");
    }



    [HttpPost("{requestId}/collect")]
    public async Task<IActionResult> CollectFood(int requestId)
    {
        var result = await _service.CollectFoodAsync(requestId);

        if (!result)
            return BadRequest(
                "Request not found or employee is not assigned.");

        return Ok("Food collected successfully.");
    }


    [HttpPost("{requestId}/complete")]
    public async Task<IActionResult> CompleteRequest(int requestId)
    {
        var result = await _service.CompleteRequestAsync(requestId);

        if (!result)
            return BadRequest(
                "Request not found or food has not been distributed.");

        return Ok("Collect request completed successfully.");
    }

    // 11. Delete collect request
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound();

        return Ok(
            "Collect request deleted successfully.");
    }
}