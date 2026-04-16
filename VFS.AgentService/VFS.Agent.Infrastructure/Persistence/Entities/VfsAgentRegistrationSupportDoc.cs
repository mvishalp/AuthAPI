using System;
using System.Collections.Generic;
using VFS.Agent.Infrastructure.Persistence.Entities;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsAgentRegistrationSupportDoc
{
    public int AgentDocReferenceId { get; set; }

    public long AgentRegistrationReferenceNo { get; set; }

    public int AgentDocumentId { get; set; }

    public string AgentDocumentFileName { get; set; } = null!;

    public int AgentDocumentFileTypeId { get; set; }

    public string AgentDocumentPath { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    //public virtual VfsAgentRegistrationDocument AgentDocument { get; set; } = null!;

    //public virtual VfsFileType AgentDocumentFileType { get; set; } = null!;

    public virtual VfsAgentRegistration AgentRegistrationReferenceNoNavigation { get; set; } = null!;
}
