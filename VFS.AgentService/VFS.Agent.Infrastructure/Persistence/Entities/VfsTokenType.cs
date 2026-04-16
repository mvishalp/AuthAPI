using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsTokenType
{
    public int TokenTypeId { get; set; }

    public string TokenTypeCode { get; set; } = null!;

    public string TokenTypeName { get; set; } = null!;

    public string TokenTypeDisplayName { get; set; } = null!;

    public string TokenTypeDescription { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<VfsVscQueue> VfsVscQueues { get; set; } = new List<VfsVscQueue>();

    public virtual ICollection<VfsVscToken> VfsVscTokens { get; set; } = new List<VfsVscToken>();
}
