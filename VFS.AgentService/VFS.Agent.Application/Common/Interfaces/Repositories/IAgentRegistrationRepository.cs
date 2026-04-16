using VFS.Agent.Application.DTOs.Request;
using VFS.Agent.Application.DTOs.Response;

namespace VFS.Agent.Application.Common.Interfaces.Repositories
{
    public interface IAgentRegistrationRepository
    {
        Task<AgentRegistrationResponse> AddAsync(AgentRegistrationRequest agent);
    }
}
