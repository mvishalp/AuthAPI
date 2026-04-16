using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscQueuesEntry
{
    public long QueueEntryId { get; set; }

    public long QueueId { get; set; }

    public int TokenId { get; set; }

    public int? Priority { get; set; }

    public int? TokenStatus { get; set; }

    public int? AssignedCounterId { get; set; }

    public DateTime AssignedAt { get; set; }

    public DateTime? HoldStart { get; set; }

    public int? HoldDurationSeconds { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CounterTypeId { get; set; }

    public virtual VfsVscHierarchyNode? AssignedCounter { get; set; }

    public virtual VfsCounterType? CounterType { get; set; }

    public virtual VfsVscQueue Queue { get; set; } = null!;

    public virtual VfsVscToken Token { get; set; } = null!;

    public virtual VfsTokenLifecycle? TokenStatusNavigation { get; set; }
}
