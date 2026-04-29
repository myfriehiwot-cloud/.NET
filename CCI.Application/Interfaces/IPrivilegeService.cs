using CCI.Application.DTOs.Privilege;

namespace CCI.Application.Interfaces;

public interface IPrivilegeService
{
    Task<PrivilegeDTO> CreatePrivilegeAsync(CreatePrivilegeRequest request);
    Task<PrivilegeDTO> GetPrivilegeByIdAsync(long privilegeId);
    Task<List<PrivilegeDTO>> GetAllPrivilegesAsync();
    Task<PrivilegeDTO> UpdatePrivilegeAsync(long privilegeId, UpdatePrivilegeRequest request);
    Task DeletePrivilegeAsync(long privilegeId);
}
