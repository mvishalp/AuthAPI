using System;
using System.Collections.Generic;
using VFS.Agent.Infrastructure.Persistence.Entities;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsSubAgentRegistration
{
    public long AutoReferenceNo { get; set; }

    public long AgentRegistrationReferenceNo { get; set; }

    public string? SubAgentProposedUserName { get; set; }

    public string? SubAgentMobileNo { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsAgentRegistration AgentRegistrationReferenceNoNavigation { get; set; } = null!;
}
