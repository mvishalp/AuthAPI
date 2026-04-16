using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsTokenMode
{
    public int TokenModeId { get; set; }

    public string TokenModeCode { get; set; } = null!;

    public string TokenModeName { get; set; } = null!;

    public string TokenModeDisplayName { get; set; } = null!;

    public string TokenModeDescription { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<VfsVscToken> VfsVscTokens { get; set; } = new List<VfsVscToken>();
}
