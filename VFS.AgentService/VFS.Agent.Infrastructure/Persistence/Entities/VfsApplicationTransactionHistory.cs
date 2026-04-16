using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicationTransactionHistory
{
    public long AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public string? TransactionId { get; set; }

    public DateTime TransactionDate { get; set; }

    public int ProcessStageId { get; set; }

    public int ProcessStatusId { get; set; }

    public int? RejectedReasonCode { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsProcessStage ProcessStage { get; set; } = null!;

    public virtual VfsProcessStatus ProcessStatus { get; set; } = null!;

    public virtual VfsProcessStagesRejection? RejectedReasonCodeNavigation { get; set; }
}
