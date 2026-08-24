using Microsoft.EntityFrameworkCore;
using ZeroHunger.DAL.Models;

namespace ZeroHunger.DAL.Repositories;

public class CollectRequestRepository
{
    private readonly ZeroHungerDbContext _context;

    public CollectRequestRepository(ZeroHungerDbContext context)
    {
        _context = context;
    }


    // 1. Get all collect requests
    public async Task<List<CollectRequest>> GetAllAsync()
    {
        return await _context.CollectRequests
            .Include(x => x.Restaurant)
            .Include(x => x.Employee)
            .ToListAsync();
    }


    // 2. Get collect request by ID
    public async Task<CollectRequest?> GetByIdAsync(int id)
    {
        return await _context.CollectRequests
            .Include(x => x.Restaurant)
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x => x.RequestId == id);
    }


    // 3. Create new collect request
    public async Task<CollectRequest> CreateAsync(CollectRequest request)
    {
        _context.CollectRequests.Add(request);
        await _context.SaveChangesAsync();

        return request;
    }


    // 4. Update collect request
    public async Task<bool> UpdateAsync(
        int id,
        CollectRequest request)
    {
        var existing = await _context.CollectRequests
            .FirstOrDefaultAsync(x => x.RequestId == id);

        if (existing == null)
            return false;

        existing.RestaurantId = request.RestaurantId;
        existing.EmployeeId = request.EmployeeId;
        existing.RequestDate = request.RequestDate;
        existing.FoodDescription = request.FoodDescription;
        existing.Quantity = request.Quantity;
        existing.PreserveUntil = request.PreserveUntil;
        existing.Status = request.Status;

        await _context.SaveChangesAsync();

        return true;
    }


    // 5. Get all pending requests
    public async Task<List<CollectRequest>> GetPendingAsync()
    {
        return await _context.CollectRequests
            .Where(x => x.Status == "Pending")
            .OrderBy(x => x.PreserveUntil)
            .ToListAsync();
    }


    // 6. Get urgent pending requests
    public async Task<List<CollectRequest>> GetUrgentAsync()
    {
        return await _context.CollectRequests
            .Where(x => x.Status == "Pending")
            .OrderBy(x => x.PreserveUntil)
            .Take(5)
            .ToListAsync();
    }


    // 7. Get requests by restaurant
    public async Task<List<CollectRequest>> GetByRestaurantAsync(
        int restaurantId)
    {
        return await _context.CollectRequests
            .Where(x => x.RestaurantId == restaurantId)
            .ToListAsync();
    }


    // 8. Get requests by employee
    public async Task<List<CollectRequest>> GetByEmployeeAsync(
        int employeeId)
    {
        return await _context.CollectRequests
            .Where(x => x.EmployeeId == employeeId)
            .ToListAsync();
    }


    // 9. Get completed request count
    public async Task<int> GetCompletedCountAsync()
    {
        return await _context.CollectRequests
            .CountAsync(x => x.Status == "Completed");
    }


    // 10. Assign employee to collect request
    public async Task<bool> AssignEmployeeAsync(
        int requestId,
        int employeeId)
    {
        var request = await _context.CollectRequests
            .FirstOrDefaultAsync(x => x.RequestId == requestId);

        if (request == null)
            return false;

        var employee = await _context.Employees
            .FirstOrDefaultAsync(x => x.EmployeeId == employeeId);

        if (employee == null)
            return false;

        request.EmployeeId = employeeId;
        request.Status = "Assigned";

        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<bool> CollectFoodAsync(int requestId)
    {
        var request = await _context.CollectRequests
            .FirstOrDefaultAsync(x => x.RequestId == requestId);

        if (request == null)
            return false;

        if (request.Status != "Assigned")
            return false;

        request.Status = "Collected";

        await _context.SaveChangesAsync();

        return true;
    }



    public async Task<bool> CompleteRequestAsync(int requestId)
    {
        var request = await _context.CollectRequests
            .FirstOrDefaultAsync(x => x.RequestId == requestId);

        if (request == null)
            return false;

        if (request.Status != "Distributed")
            return false;

        request.Status = "Completed";

        await _context.SaveChangesAsync();

        return true;
    }









    // 11. Delete collect request
    public async Task<bool> DeleteAsync(int id)
    {
        var request = await _context.CollectRequests
            .FirstOrDefaultAsync(x => x.RequestId == id);

        if (request == null)
            return false;

        _context.CollectRequests.Remove(request);
        await _context.SaveChangesAsync();

        return true;
    }
}