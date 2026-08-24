using ZeroHunger.DAL.Models;
using ZeroHunger.DAL.Repositories;

namespace ZeroHunger.BLL.Services;

public class RestaurantService
{
    private readonly RestaurantRepository _repository;

    public RestaurantService(RestaurantRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Restaurant>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Restaurant?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Restaurant> CreateAsync(Restaurant restaurant)
    {
        return await _repository.CreateAsync(restaurant);
    }

    public async Task<bool> UpdateAsync(int id, Restaurant restaurant)
    {
        return await _repository.UpdateAsync(id, restaurant);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}