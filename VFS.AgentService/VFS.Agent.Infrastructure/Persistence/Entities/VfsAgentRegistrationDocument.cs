using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsAgentRegistrationDocument
{
    public int AgentDocumentId { get; set; }

    public string AgentDocumentName { get; set; } = null!;

    public string AgentDocumentDisplayName { get; set; } = null!;

    public string? AgentDocumentArabicDisplayName { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<VfsAgentCountryDocumentMapping> VfsAgentCountryDocumentMappings { get; set; } = new List<VfsAgentCountryDocumentMapping>();

    public virtual ICollection<VfsAgentRegistrationSupportDoc> VfsAgentRegistrationSupportDocs { get; set; } = new List<VfsAgentRegistrationSupportDoc>();
}
