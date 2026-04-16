using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscQueue
{
    public long AutoReferenceNo { get; set; }

    public long QueueId { get; set; }

    public int VscId { get; set; }

    public int? VscZone { get; set; }

    public int? VscSubzone { get; set; }

    public int? TokenCategory { get; set; }

    public int? PriorityWeight { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsVscQueueOperation Queue { get; set; } = null!;

    public virtual VfsTokenType? TokenCategoryNavigation { get; set; }

    public virtual ICollection<VfsVscQueuesEntry> VfsVscQueuesEntries { get; set; } = new List<VfsVscQueuesEntry>();

    public virtual VfsVsc Vsc { get; set; } = null!;

    public virtual VfsVscHierarchyNode? VscSubzoneNavigation { get; set; }

    public virtual VfsVscHierarchyNode? VscZoneNavigation { get; set; }
}
