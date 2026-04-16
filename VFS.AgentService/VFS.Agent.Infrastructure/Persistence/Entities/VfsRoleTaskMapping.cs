using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsRoleTaskMapping
{
    public long AutoReferenceNo { get; set; }

    public string RoleId { get; set; } = null!;

    public long TaskId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsRole Role { get; set; } = null!;

    public virtual VfsOperationTask Task { get; set; } = null!;
}
