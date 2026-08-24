using Microsoft.EntityFrameworkCore;
using ZeroHunger.DAL.Models;

namespace ZeroHunger.DAL.Repositories;

public class EmployeeRepository
{
    private readonly ZeroHungerDbContext _context;

    public EmployeeRepository(ZeroHungerDbContext context)
    {
        _context = context;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees.ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(x => x.EmployeeId == id);
    }
}
