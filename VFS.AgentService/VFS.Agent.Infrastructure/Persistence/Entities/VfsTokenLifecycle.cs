using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsTokenLifecycle
{
    public int TokenLifecycleId { get; set; }

    public string TokenLifecycleCode { get; set; } = null!;

    public string TokenLifecycleName { get; set; } = null!;

    public string TokenLifecycleDisplayName { get; set; } = null!;

    public string TokenLifecycleDescription { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<VfsVscQueuesEntry> VfsVscQueuesEntries { get; set; } = new List<VfsVscQueuesEntry>();

    public virtual ICollection<VfsVscTokenTransaction> VfsVscTokenTransactions { get; set; } = new List<VfsVscTokenTransaction>();

    public virtual ICollection<VfsVscToken> VfsVscTokens { get; set; } = new List<VfsVscToken>();
}
