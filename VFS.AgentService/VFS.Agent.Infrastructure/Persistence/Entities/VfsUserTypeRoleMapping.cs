using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsUserTypeRoleMapping
{
    public int AutoReferenceNo { get; set; }

    public string UserTypeId { get; set; } = null!;

    public string RoleId { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsRole Role { get; set; } = null!;

    public virtual VfsUserType UserType { get; set; } = null!;
}
