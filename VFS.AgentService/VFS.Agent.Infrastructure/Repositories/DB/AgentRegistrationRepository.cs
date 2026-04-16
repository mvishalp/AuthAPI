using VFS.Agent.Application.Common.Interfaces;
using VFS.Agent.Application.Common.Interfaces.Repositories;
using VFS.Agent.Application.DTOs.Request;
using VFS.Agent.Application.DTOs.Response;
using VFS.Agent.Domain.Entities;
using VFS.Agent.Infrastructure.Persistence.Entities;
using static VFS.Agent.Infrastructure.Repositories.DB.AgentRegistrationRepository;

namespace VFS.Agent.Infrastructure.Repositories.DB
{


    public class AgentRegistrationRepository : IAgentRegistrationRepository
    {
        private readonly AgentDbContext _context;

        public AgentRegistrationRepository(AgentDbContext context)
        {
            _context = context;
        }

       

        public async Task<AgentRegistrationResponse> AddAsync(AgentRegistrationRequest agent)
        {
            var newAgent = new AgentRegistration
            {
                CountryId = agent.CountryId,
                CityId = agent.CityId,
                CompanyName = agent.CompanyName,
                CompanyAddress = agent.CompanyAddress,
                LandlineNumber = agent.LandlineNumber,
                Website = agent.Website,
                Fax= agent.FaxNumber,
                FaxNumber = agent.FaxNumber,
                CompanyEmail = agent.CompanyEmail,
                LicenseNumber = agent.LicenseNumber,
                ContactPersonName = agent.ContactPersonName,
                Designation = agent.Designation,
                MobileNumber = agent.MobileNumber,
                AdminUserName = agent.AdminUserName,
                RegistrationStatus = "Pending", // Set default status
                AllowedSubusers = agent.NumberOfProposedUsers,
                NumberOfProposedUsers = agent.NumberOfProposedUsers,
                IsActive = agent.NumberOfProposedUsers > 0, // Set active based on proposed users

                };

            _context.Add(newAgent);
            await _context.SaveChangesAsync();

            return new AgentRegistrationResponse
            {
                //Status
                //Id = newAgent.Id,
                //CompanyName = newAgent.CompanyName,
                Message = "Agent registration successful"
                

                // Add other properties as needed
            };
        }
    }
}
