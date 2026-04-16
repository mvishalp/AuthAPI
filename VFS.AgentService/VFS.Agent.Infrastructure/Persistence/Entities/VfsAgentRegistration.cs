using VFS.Appointment.Infrastructure.Persistence.Entities;

namespace VFS.Agent.Infrastructure.Persistence.Entities
{
    
        public partial class VfsAgentRegistration
        {
            public long AgentRegistrationReferenceNo { get; set; }

            public int AgentCountryId { get; set; }

            public int AgentCityId { get; set; }

            public string AgentCompanyName { get; set; } = null!;

            public string AgentCompanyAddress { get; set; } = null!;

            public string AgentLandlineNumber { get; set; } = null!;

            public string? AgentWebsite { get; set; }

            public string AgentDesignation { get; set; } = null!;

            public string AgentContactPersonName { get; set; } = null!;

            public string AgentMobileNumber { get; set; } = null!;

            public string? AgentFaxNumber { get; set; }

            public string AgentEmailAddress { get; set; } = null!;

            public string AgentLicenseNumber { get; set; } = null!;

            public int AgentProposedCount { get; set; }

            public string AgentProposedAdminUserName { get; set; } = null!;

            public string AgentTermsConditionYn { get; set; } = null!;

            public string IsActive { get; set; } = null!;

            public string? CreatedBy { get; set; }

            public DateTime CreatedOn { get; set; }

            public string? UpdatedBy { get; set; }

            public DateTime? UpdatedOn { get; set; }

            public virtual VfsCity AgentCity { get; set; } = null!;

            public virtual VfsCountry AgentCountry { get; set; } = null!;

            public virtual ICollection<VfsAgentRegistrationSupportDoc> VfsAgentRegistrationSupportDocs { get; set; } = new List<VfsAgentRegistrationSupportDoc>();

            public virtual ICollection<VfsSubAgentRegistration> VfsSubAgentRegistrations { get; set; } = new List<VfsSubAgentRegistration>();
        }

    }

