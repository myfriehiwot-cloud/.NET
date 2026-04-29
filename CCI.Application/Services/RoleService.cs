using CCI.Application.DTOs.Role;
using CCI.Application.Interfaces;
using CCI.Domain.Entities;

namespace CCI.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roleRepository;
    private readonly IPrivilegeRepository _privilegeRepository;

    public RoleService(IRoleRepository roleRepository, IPrivilegeRepository privilegeRepository)
    {
        _roleRepository = roleRepository;
        _privilegeRepository = privilegeRepository;
    }

    public async Task<RoleDTO> CreateRoleAsync(CreateRoleRequest request)
    {
        var existingRole = await _roleRepository.GetByNameAsync(request.Name);
        if (existingRole != null)
        {
            throw new ApplicationException($"Role with name '{request.Name}' already exists");
        }

        var role = new Role
        {
            Name = request.Name,
            Description = request.Description
        };

        if (request.PrivilegeIds.Any())
        {
            var privileges = await _privilegeRepository.GetByIdsAsync(request.PrivilegeIds);
            foreach (var privilege in privileges)
            {
                role.RolePrivileges.Add(new RolePrivilege
                {
                    RoleId = role.Id,
                    PrivilegeId = privilege.Id
                });
            }
        }

        await _roleRepository.AddAsync(role);
        await _roleRepository.SaveChangesAsync();

        return MapToRoleDTO(role);
    }

    public async Task<RoleDTO> GetRoleByIdAsync(long roleId)
    {
        var role = await _roleRepository.GetByIdWithPrivilegesAsync(roleId);
        if (role == null)
            throw new ApplicationException("Role not found");

        return MapToRoleDTO(role);
    }

    public async Task<List<RoleDTO>> GetAllRolesAsync()
    {
        var roles = await _roleRepository.GetAllWithPrivilegesAsync();
        return roles.Select(MapToRoleDTO).ToList();
    }

    public Task<RoleDTO> UpdateRoleAsync(long roleId, UpdateRoleRequest request)
    {
        throw new NotImplementedException();
    }

    public Task DeleteRoleAsync(long roleId)
    {
        throw new NotImplementedException();
    }

    public async Task AssignPrivilegesToRoleAsync(long roleId, List<long> privilegeIds)
    {
        var role = await _roleRepository.GetByIdWithPrivilegesAsync(roleId);
        if (role == null)
            throw new ApplicationException("Role not found");

        role.RolePrivileges.Clear();

        var privileges = await _privilegeRepository.GetByIdsAsync(privilegeIds);
        foreach (var privilege in privileges)
        {
            role.RolePrivileges.Add(new RolePrivilege
            {
                RoleId = roleId,
                PrivilegeId = privilege.Id
            });
        }

        await _roleRepository.SaveChangesAsync();
    }

    public Task RemovePrivilegeFromRoleAsync(long roleId, long privilegeId)
    {
        throw new NotImplementedException();
    }

    private static RoleDTO MapToRoleDTO(Role role)
    {
        return new RoleDTO
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            IsSystemRole = role.IsSystemRole,
            Privileges = role.RolePrivileges?.Select(rp => new PrivilegeDTO
            {
                Id = rp.Privilege?.Id ?? 0,
                Action = rp.Privilege?.Action ?? string.Empty,
                Description = rp.Privilege?.Description ?? string.Empty,
                Module = rp.Privilege?.Module ?? string.Empty,
                CreatedAt = rp.Privilege?.CreatedAt ?? DateTime.UtcNow
            }).ToList() ?? new List<PrivilegeDTO>(),
            CreatedAt = role.CreatedAt
        };
    }
}