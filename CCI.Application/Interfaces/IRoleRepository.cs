using CCI.Domain.Entities;

namespace CCI.Application.Interfaces;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(long id);
    Task<Role?> GetByIdWithPrivilegesAsync(long id);
    Task<Role?> GetByNameAsync(string name);
    Task<List<Role>> GetAllAsync();
    Task<List<Role>> GetAllWithPrivilegesAsync();
    Task<Role> AddAsync(Role role);
    Task UpdateAsync(Role role);
    Task DeleteAsync(long id);
    Task<List<Role>> GetUserRolesAsync(long userId);
    Task<List<Privilege>> GetUserPrivilegesAsync(long userId);
    Task AddUserRoleAsync(UserRole userRole);
    Task RemoveUserRoleAsync(long userId, long roleId);
    Task SaveChangesAsync();
}
