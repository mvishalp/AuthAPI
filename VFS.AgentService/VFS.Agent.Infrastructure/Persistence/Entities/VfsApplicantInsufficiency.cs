using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantInsufficiency
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public int InsufficiencyProcessDtlId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsInsufficiencyProcessDtl InsufficiencyProcessDtl { get; set; } = null!;
}
