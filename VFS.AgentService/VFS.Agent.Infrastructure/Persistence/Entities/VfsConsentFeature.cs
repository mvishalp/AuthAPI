using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsConsentFeature
{
    public int FeatureId { get; set; }

    public string FeatureName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsConsentDetail> VfsConsentDetails { get; set; } = new List<VfsConsentDetail>();

    public virtual ICollection<VfsConsentTransaction> VfsConsentTransactions { get; set; } = new List<VfsConsentTransaction>();
}
