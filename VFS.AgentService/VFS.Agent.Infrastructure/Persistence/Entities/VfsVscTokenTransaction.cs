using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscTokenTransaction
{
    public int TransactionId { get; set; }

    public int? ApplicantEntryId { get; set; }

    public DateTime ApplicantEntryDate { get; set; }

    public int TokenId { get; set; }

    public string? AppReferenceNo { get; set; }

    public int CounterId { get; set; }

    public int TokenLifecycleId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsVscHierarchyNode Counter { get; set; } = null!;

    public virtual VfsVscToken Token { get; set; } = null!;

    public virtual VfsTokenLifecycle TokenLifecycle { get; set; } = null!;
}
