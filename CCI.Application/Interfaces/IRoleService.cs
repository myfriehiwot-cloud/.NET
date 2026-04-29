using CCI.Application.DTOs.Role;

namespace CCI.Application.Interfaces;

public interface IRoleService
{
    Task<RoleDTO> CreateRoleAsync(CreateRoleRequest request);
    Task<RoleDTO> GetRoleByIdAsync(long roleId);
    Task<List<RoleDTO>> GetAllRolesAsync();
    Task<RoleDTO> UpdateRoleAsync(long roleId, UpdateRoleRequest request);
    Task DeleteRoleAsync(long roleId);
    Task AssignPrivilegesToRoleAsync(long roleId, List<long> privilegeIds);
}
