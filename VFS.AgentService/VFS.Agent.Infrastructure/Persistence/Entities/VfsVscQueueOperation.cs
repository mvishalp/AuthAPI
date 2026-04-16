using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscQueueOperation
{
    public long QueueId { get; set; }

    public string QueueName { get; set; } = null!;

    public string QueueDisplayName { get; set; } = null!;

    public string QueueDisplayArabicName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<VfsVscQueue> VfsVscQueues { get; set; } = new List<VfsVscQueue>();
}
