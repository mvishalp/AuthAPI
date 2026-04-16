using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscCounterInfo
{
    public int AutoReferenceNo { get; set; }

    public int VscId { get; set; }

    public int CounterId { get; set; }

    public string CounterName { get; set; } = null!;

    public string CounterDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public long? CounterTypeId { get; set; }

    public virtual VfsCounterType? CounterType { get; set; }

    public virtual ICollection<VfsApplicantBiometric> VfsApplicantBiometrics { get; set; } = new List<VfsApplicantBiometric>();

    public virtual ICollection<VfsApplicantDocument> VfsApplicantDocuments { get; set; } = new List<VfsApplicantDocument>();

    public virtual ICollection<VfsApplicantEmbassyFee> VfsApplicantEmbassyFees { get; set; } = new List<VfsApplicantEmbassyFee>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
