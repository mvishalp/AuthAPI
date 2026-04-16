using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsOperationTask
{
    public long TaskId { get; set; }

    public string TaskName { get; set; } = null!;

    public string TaskDisplayName { get; set; } = null!;

    public string? TaskDisplayArabicName { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<VfsRoleTaskMapping> VfsRoleTaskMappings { get; set; } = new List<VfsRoleTaskMapping>();

    public virtual ICollection<VfsVscCashInTransaction> VfsVscCashInTransactions { get; set; } = new List<VfsVscCashInTransaction>();
}
