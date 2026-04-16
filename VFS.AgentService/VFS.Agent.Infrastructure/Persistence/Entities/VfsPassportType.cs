using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsPassportType
{
    public int PassportTypeId { get; set; }

    public string PassportType { get; set; } = null!;

    public string PassportDisplayType { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantPassport> VfsApplicantPassports { get; set; } = new List<VfsApplicantPassport>();

    public virtual ICollection<VfsPrePassport> VfsPrePassports { get; set; } = new List<VfsPrePassport>();
}
