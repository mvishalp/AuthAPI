using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsModeOfPayment
{
    public int ModeOfPaymentId { get; set; }

    public string ModeOfPaymentName { get; set; } = null!;

    public string ModeOfPaymentDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantPaymentSummary> VfsApplicantPaymentSummaries { get; set; } = new List<VfsApplicantPaymentSummary>();

    public virtual ICollection<VfsVscCashInTransaction> VfsVscCashInTransactions { get; set; } = new List<VfsVscCashInTransaction>();
}
