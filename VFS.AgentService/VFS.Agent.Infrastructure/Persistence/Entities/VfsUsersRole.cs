using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsUsersRole
{
    public int AutoReferenceNo { get; set; }

    public string VfsUserId { get; set; } = null!;

    public int VscId { get; set; }

    public string UserTypeId { get; set; } = null!;

    public string RoleId { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsRole Role { get; set; } = null!;

    public virtual VfsUserType UserType { get; set; } = null!;

    public virtual VfsUser VfsUser { get; set; } = null!;

    public virtual ICollection<VfsUserActivityAudit> VfsUserActivityAudits { get; set; } = new List<VfsUserActivityAudit>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
