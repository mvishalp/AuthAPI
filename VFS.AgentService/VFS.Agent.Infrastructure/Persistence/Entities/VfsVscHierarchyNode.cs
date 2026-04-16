using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscHierarchyNode
{
    public int NodeId { get; set; }

    public int? ParentId { get; set; }

    public string NodeName { get; set; } = null!;

    public string NodeType { get; set; } = null!;

    public int? VscId { get; set; }

    public virtual ICollection<VfsVscHierarchyNode> InverseParent { get; set; } = new List<VfsVscHierarchyNode>();

    public virtual VfsVscHierarchyNode? Parent { get; set; }

    public virtual ICollection<VfsVscQueue> VfsVscQueueVscSubzoneNavigations { get; set; } = new List<VfsVscQueue>();

    public virtual ICollection<VfsVscQueue> VfsVscQueueVscZoneNavigations { get; set; } = new List<VfsVscQueue>();

    public virtual ICollection<VfsVscQueuesEntry> VfsVscQueuesEntries { get; set; } = new List<VfsVscQueuesEntry>();

    public virtual ICollection<VfsVscTokenTransaction> VfsVscTokenTransactions { get; set; } = new List<VfsVscTokenTransaction>();

    public virtual VfsVsc? Vsc { get; set; }
}
