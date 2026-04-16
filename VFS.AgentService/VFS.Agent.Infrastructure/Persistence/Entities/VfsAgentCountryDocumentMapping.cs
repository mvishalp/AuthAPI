using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsAgentCountryDocumentMapping
{
    public long AutoReferenceNo { get; set; }

    public int AgentDocumentId { get; set; }

    public int CountryId { get; set; }

    public string? IsMandatory { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsAgentRegistrationDocument AgentDocument { get; set; } = null!;

    public virtual VfsCountry Country { get; set; } = null!;
}
