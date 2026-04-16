using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsConsentDetail
{
    public int ConsentId { get; set; }

    public int VscId { get; set; }

    public int ConsentFeatureid { get; set; }

    public string ConsentType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string ConsentVersion { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsConsentFeature ConsentFeature { get; set; } = null!;

    public virtual ICollection<VfsConsentTransaction> VfsConsentTransactions { get; set; } = new List<VfsConsentTransaction>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
