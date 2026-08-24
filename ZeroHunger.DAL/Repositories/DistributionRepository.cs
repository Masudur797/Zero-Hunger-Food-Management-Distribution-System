using Microsoft.EntityFrameworkCore;
using ZeroHunger.DAL.Models;

namespace ZeroHunger.DAL.Repositories;

public class DistributionRepository
{
    private readonly ZeroHungerDbContext _context;

    public DistributionRepository(ZeroHungerDbContext context)
    {
        _context = context;
    }

    public async Task<List<Distribution>> GetAllAsync()
    {
        return await _context.Distributions
            .Include(x => x.Request)
            .ToListAsync();
    }

    public async Task<Distribution?> GetByIdAsync(int id)
    {
        return await _context.Distributions
            .Include(x => x.Request)
            .FirstOrDefaultAsync(x => x.DistributionId == id);
    }

    public async Task<Distribution?> CreateAsync(
        Distribution distribution)
    {
        var request = await _context.CollectRequests
            .FirstOrDefaultAsync(
                x => x.RequestId == distribution.RequestId);

        if (request == null)
            return null;

        if (request.Status != "Collected")
            return null;

        _context.Distributions.Add(distribution);

        request.Status = "Distributed";

        await _context.SaveChangesAsync();

        return distribution;
    }
}
