using Microsoft.EntityFrameworkCore;
using ZeroHunger.DAL.Models;

namespace ZeroHunger.DAL.Repositories;

public class RestaurantRepository
{
    private readonly ZeroHungerDbContext _context;

    public RestaurantRepository(ZeroHungerDbContext context)
    {
        _context = context;
    }

    public async Task<List<Restaurant>> GetAllAsync()
    {
        return await _context.Restaurants.ToListAsync();
    }

    public async Task<Restaurant?> GetByIdAsync(int id)
    {
        return await _context.Restaurants
            .FirstOrDefaultAsync(x => x.RestaurantId == id);
    }

    public async Task<Restaurant> CreateAsync(Restaurant restaurant)
    {
        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        return restaurant;
    }

    public async Task<bool> UpdateAsync(int id, Restaurant restaurant)
    {
        var existing = await _context.Restaurants
            .FirstOrDefaultAsync(x => x.RestaurantId == id);

        if (existing == null)
            return false;

        existing.Name = restaurant.Name;
        existing.Phone = restaurant.Phone;
        existing.Email = restaurant.Email;
        existing.Address = restaurant.Address;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var restaurant = await _context.Restaurants
            .FirstOrDefaultAsync(x => x.RestaurantId == id);

        if (restaurant == null)
            return false;

        _context.Restaurants.Remove(restaurant);
        await _context.SaveChangesAsync();

        return true;
    }
}

