using ZeroHunger.DAL.Models;
using ZeroHunger.DAL.Repositories;

namespace ZeroHunger.BLL.Services;

public class DistributionService
{
    private readonly DistributionRepository _repository;

    public DistributionService(
        DistributionRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Distribution>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Distribution?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Distribution?> CreateAsync(
        Distribution distribution)
    {
        return await _repository.CreateAsync(distribution);
    }
}
