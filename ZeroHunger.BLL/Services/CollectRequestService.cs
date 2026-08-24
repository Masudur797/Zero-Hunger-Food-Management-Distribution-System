using ZeroHunger.DAL.Models;
using ZeroHunger.DAL.Repositories;

namespace ZeroHunger.BLL.Services;

public class CollectRequestService
{
    private readonly CollectRequestRepository _repository;

    public CollectRequestService(
        CollectRequestRepository repository)
    {
        _repository = repository;
    }


    // 1. Get all collect requests
    public async Task<List<CollectRequest>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }


    // 2. Get collect request by ID
    public async Task<CollectRequest?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }


    // 3. Create new collect request
    public async Task<CollectRequest> CreateAsync(
        CollectRequest request)
    {
        return await _repository.CreateAsync(request);
    }


    // 4. Update collect request
    public async Task<bool> UpdateAsync(
        int id,
        CollectRequest request)
    {
        return await _repository.UpdateAsync(id, request);
    }


    // 5. Get all pending requests
    public async Task<List<CollectRequest>> GetPendingAsync()
    {
        return await _repository.GetPendingAsync();
    }


    // 6. Get urgent pending requests
    public async Task<List<CollectRequest>> GetUrgentAsync()
    {
        return await _repository.GetUrgentAsync();
    }


    // 7. Get requests by restaurant
    public async Task<List<CollectRequest>> GetByRestaurantAsync(
        int restaurantId)
    {
        return await _repository.GetByRestaurantAsync(restaurantId);
    }


    // 8. Get requests by employee
    public async Task<List<CollectRequest>> GetByEmployeeAsync(
        int employeeId)
    {
        return await _repository.GetByEmployeeAsync(employeeId);
    }


    // 9. Get completed request count
    public async Task<int> GetCompletedCountAsync()
    {
        return await _repository.GetCompletedCountAsync();
    }


    // 10. Assign employee to collect request
    public async Task<bool> AssignEmployeeAsync(
        int requestId,
        int employeeId)
    {
        return await _repository.AssignEmployeeAsync(
            requestId,
            employeeId);
    }



    public async Task<bool> CollectFoodAsync(int requestId)
    {
        return await _repository.CollectFoodAsync(requestId);
    }


    public async Task<bool> CompleteRequestAsync(int requestId)
    {
        return await _repository.CompleteRequestAsync(requestId);
    }

    // 11. Delete collect request
    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}