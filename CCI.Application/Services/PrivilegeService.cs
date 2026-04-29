using CCI.Application.DTOs.Privilege;
using CCI.Application.Interfaces;
using CCI.Domain.Entities;

namespace CCI.Application.Services;

public class PrivilegeService : IPrivilegeService  // ← Must implement interface
{
    private readonly IPrivilegeRepository _privilegeRepository;

    public PrivilegeService(IPrivilegeRepository privilegeRepository)
    {
        _privilegeRepository = privilegeRepository;
    }

    public async Task<PrivilegeDTO> CreatePrivilegeAsync(CreatePrivilegeRequest request)
    {
        var existingPrivilege = await _privilegeRepository.GetByActionAsync(request.Action);
        if (existingPrivilege != null)
        {
            throw new ApplicationException($"Privilege with action '{request.Action}' already exists");
        }

        var privilege = new Privilege
        {
            Action = request.Action,
            Description = request.Description,
            Module = request.Module
        };

        await _privilegeRepository.AddAsync(privilege);
        await _privilegeRepository.SaveChangesAsync();

        return new PrivilegeDTO
        {
            Id = privilege.Id,
            Action = privilege.Action,
            Description = privilege.Description,
            Module = privilege.Module,
            CreatedAt = privilege.CreatedAt
        };
    }

    public async Task<PrivilegeDTO> GetPrivilegeByIdAsync(long privilegeId)
    {
        var privilege = await _privilegeRepository.GetByIdAsync(privilegeId);
        if (privilege == null)
            throw new ApplicationException("Privilege not found");

        return MapToDTO(privilege);
    }

    public async Task<List<PrivilegeDTO>> GetAllPrivilegesAsync()
    {
        var privileges = await _privilegeRepository.GetAllAsync();
        return privileges.Select(MapToDTO).ToList();
    }

    public Task<PrivilegeDTO> UpdatePrivilegeAsync(long privilegeId, UpdatePrivilegeRequest request)
    {
        throw new NotImplementedException();
    }

    public Task DeletePrivilegeAsync(long privilegeId)
    {
        throw new NotImplementedException();
    }

    private static PrivilegeDTO MapToDTO(Privilege privilege)
    {
        return new PrivilegeDTO
        {
            Id = privilege.Id,
            Action = privilege.Action,
            Description = privilege.Description,
            Module = privilege.Module,
            CreatedAt = privilege.CreatedAt
        };
    }
}
