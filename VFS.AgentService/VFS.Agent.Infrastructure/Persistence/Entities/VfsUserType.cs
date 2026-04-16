using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsUserType
{
    public string UserTypeId { get; set; } = null!;

    public string UserTypeName { get; set; } = null!;

    public string UserTypeDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<VfsUserTypeRoleMapping> VfsUserTypeRoleMappings { get; set; } = new List<VfsUserTypeRoleMapping>();

    public virtual ICollection<VfsUsersRole> VfsUsersRoles { get; set; } = new List<VfsUsersRole>();
}
