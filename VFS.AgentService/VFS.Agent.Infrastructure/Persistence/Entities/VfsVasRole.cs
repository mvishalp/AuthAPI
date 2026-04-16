using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVasRole
{
    public int AutoReferenceNo { get; set; }

    public int VasId { get; set; }

    public string RoleId { get; set; } = null!;

    public string CanCreate { get; set; } = null!;

    public string CanAdd { get; set; } = null!;

    public string CanView { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsRole Role { get; set; } = null!;

    public virtual VfsVa Vas { get; set; } = null!;
}
