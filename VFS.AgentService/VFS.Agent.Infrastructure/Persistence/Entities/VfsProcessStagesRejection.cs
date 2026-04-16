using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsProcessStagesRejection
{
    public int RejectedReasonCode { get; set; }

    public string RejectedReasonName { get; set; } = null!;

    public string RejectedReasonDisplayName { get; set; } = null!;

    public int ProcessStageId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsProcessStage ProcessStage { get; set; } = null!;

    public virtual ICollection<VfsApplicantBiometric> VfsApplicantBiometrics { get; set; } = new List<VfsApplicantBiometric>();

    public virtual ICollection<VfsApplicantDocument> VfsApplicantDocuments { get; set; } = new List<VfsApplicantDocument>();

    public virtual ICollection<VfsApplicationInwardEntry> VfsApplicationInwardEntries { get; set; } = new List<VfsApplicationInwardEntry>();

    public virtual ICollection<VfsApplicationTransactionHistory> VfsApplicationTransactionHistories { get; set; } = new List<VfsApplicationTransactionHistory>();
}
