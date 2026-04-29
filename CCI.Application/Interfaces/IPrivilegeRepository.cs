using CCI.Domain.Entities;

namespace CCI.Application.Interfaces;

public interface IPrivilegeRepository
{
    Task<Privilege?> GetByIdAsync(long id);
    Task<Privilege?> GetByActionAsync(string action);
    Task<List<Privilege>> GetAllAsync();
    Task<List<Privilege>> GetByIdsAsync(List<long> ids);
    Task<Privilege> AddAsync(Privilege privilege);
    Task UpdateAsync(Privilege privilege);
    Task DeleteAsync(long id);
    Task SaveChangesAsync();
}
