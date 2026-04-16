using VFS.Agent.Application.Common.Interfaces;
using VFS.Agent.Application.Common.Interfaces.Repositories;
using VFS.Agent.Application.Common.Interfaces.Services;
using VFS.Agent.Application.DTOs.Request;
using VFS.Agent.Application.DTOs.Response;
using VFS.Agent.Domain.Entities;

namespace VFS.Agent.Application.Services
{
    public class RegisterAgentServices
    {
        private readonly IAgentRegistrationService _service;

        public RegisterAgentServices(IAgentRegistrationService service)
        {
            _service = service;
        }

       
        public async Task<AgentRegistrationResponse> ExecuteAsync(AgentRegistrationRequest request)
        {
            var agent = new AgentRegistration
            {
                CountryId = request.CountryId,
                CityId = request.CityId,
                CompanyName = request.CompanyName,
                CompanyAddress = request.CompanyAddress,
                LandlineNumber = request.LandlineNumber,
                Website = request.Website,
                FaxNumber = request.FaxNumber,
                CompanyEmail = request.CompanyEmail,
                LicenseNumber = request.LicenseNumber,
                ContactPersonName = request.ContactPersonName,
                Designation = request.Designation,
                MobileNumber = request.MobileNumber,
                NumberOfProposedUsers = request.NumberOfProposedUsers,
                AdminUserName = request.AdminUserName,
                RegistrationRefNo = $"AG-{DateTime.UtcNow:yyyyMMddHHmmss}",
                RegistrationStatus = "PENDING",
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            };
              await _service.AddAsync(agent);

            return new AgentRegistrationResponse
            {
                //AgentId = agentId,
                //RegistrationRefNo = agent.RegistrationRefNo,
                //Status = "SUCCESS",
                Message = "Agent registered successfully. Awaiting admin approval."
            };
        }

    }
}
