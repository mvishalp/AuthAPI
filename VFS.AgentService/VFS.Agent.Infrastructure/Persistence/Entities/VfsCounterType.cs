using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCounterType
{
    public long CounterTypeId { get; set; }

    public string CounterTypeName { get; set; } = null!;

    public string CounterTypeDisplayName { get; set; } = null!;

    public string? CounterTypeArabicName { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<VfsVscCounterInfo> VfsVscCounterInfos { get; set; } = new List<VfsVscCounterInfo>();

    public virtual ICollection<VfsVscQueuesEntry> VfsVscQueuesEntries { get; set; } = new List<VfsVscQueuesEntry>();
}
