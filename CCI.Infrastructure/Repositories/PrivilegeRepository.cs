using CCI.Application.Interfaces;
using CCI.Domain.Entities;
using CCI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CCI.Infrastructure.Repositories;

public class PrivilegeRepository : IPrivilegeRepository
{
    private readonly ApplicationDbContext _context;

    public PrivilegeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Privilege?> GetByIdAsync(long id)
    {
        return await _context.Privileges.FindAsync(id);
    }

    public async Task<Privilege?> GetByActionAsync(string action)
    {
        return await _context.Privileges
            .FirstOrDefaultAsync(p => p.Action == action);
    }

    public async Task<List<Privilege>> GetAllAsync()
    {
        return await _context.Privileges.ToListAsync();
    }

    public async Task<List<Privilege>> GetByIdsAsync(List<long> ids)
    {
        return await _context.Privileges
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();
    }

    public async Task<Privilege> AddAsync(Privilege privilege)
    {
        await _context.Privileges.AddAsync(privilege);
        return privilege;
    }

    public Task UpdateAsync(Privilege privilege)
    {
        _context.Privileges.Update(privilege);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(long id)
    {
        var privilege = await _context.Privileges.FindAsync(id);
        if (privilege != null)
        {
            _context.Privileges.Remove(privilege);
        }
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
