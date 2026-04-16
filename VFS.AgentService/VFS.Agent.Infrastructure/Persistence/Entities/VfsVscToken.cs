using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscToken
{
    public int TokenId { get; set; }

    public int VscId { get; set; }

    public string TokenNo { get; set; } = null!;

    public DateTime TransactionDate { get; set; }

    public int TokenTypeId { get; set; }

    public int TokenModeId { get; set; }

    public string? BarcodePayload { get; set; }

    public int? CurrentTokenLifecycleId { get; set; }

    public int? PriorityId { get; set; }

    public DateTime? AssignedAt { get; set; }

    public DateTime? ServiceStartAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public int? HoldSeconds { get; set; }

    public int? RecallCount { get; set; }

    public DateTime? HoldStart { get; set; }

    public int? HoldDurationSeconds { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? AppReferenceNo { get; set; }

    public virtual VfsApplicantRegistrationHdr? AppReferenceNoNavigation { get; set; }

    public virtual VfsTokenLifecycle? CurrentTokenLifecycle { get; set; }

    public virtual VfsTokenMode TokenMode { get; set; } = null!;

    public virtual VfsTokenType TokenType { get; set; } = null!;

    public virtual ICollection<VfsVscQueuesEntry> VfsVscQueuesEntries { get; set; } = new List<VfsVscQueuesEntry>();

    public virtual ICollection<VfsVscTokenTransaction> VfsVscTokenTransactions { get; set; } = new List<VfsVscTokenTransaction>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
