using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicationSubmissionMethod
{
    public int ApplicationSubmissionMethodId { get; set; }

    public string ApplicationSubmissionMethodName { get; set; } = null!;

    public string ApplicationSubmissionMethodDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();
}
