using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsMaritalStatus
{
    public int MaritalStatusId { get; set; }

    public string MaritalStatus { get; set; } = null!;

    public string MaritalStatusDisplay { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsPreApplicant> VfsPreApplicants { get; set; } = new List<VfsPreApplicant>();
}
