using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsBiometricTestList
{
    public int BiometricTestId { get; set; }

    public string BiometricTestName { get; set; } = null!;

    public string BiometricTestDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantBiometric> VfsApplicantBiometrics { get; set; } = new List<VfsApplicantBiometric>();
}
