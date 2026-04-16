using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVasTransactionHdr
{
    public int VasTransactionId { get; set; }

    public int VasId { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsVscVa Vas { get; set; } = null!;

    public virtual ICollection<VfsVasTransactionDtl> VfsVasTransactionDtls { get; set; } = new List<VfsVasTransactionDtl>();
}
