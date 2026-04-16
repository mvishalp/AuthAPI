using VFS.Agent.Application.DTOs.Request;
using VFS.Agent.Application.DTOs.Response;
using VFS.Agent.Domain.Entities;

namespace VFS.Agent.Application.Common.Interfaces.Services
{
    public interface IAgentRegistrationService
    {
        Task<AgentRegistrationResponse> AddAsync(AgentRegistrationRequest agent);
        Task AddAsync(AgentRegistration agent);
    }
}
