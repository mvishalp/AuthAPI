using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsRole
{
    public string RoleId { get; set; } = null!;

    public string RoleName { get; set; } = null!;

    public string RoleDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<VfsRoleTaskMapping> VfsRoleTaskMappings { get; set; } = new List<VfsRoleTaskMapping>();

    public virtual ICollection<VfsUserTypeRoleMapping> VfsUserTypeRoleMappings { get; set; } = new List<VfsUserTypeRoleMapping>();

    public virtual ICollection<VfsUsersRole> VfsUsersRoles { get; set; } = new List<VfsUsersRole>();

    public virtual ICollection<VfsVasRole> VfsVasRoles { get; set; } = new List<VfsVasRole>();

    public virtual ICollection<VfsVscOperationChecklist> VfsVscOperationChecklists { get; set; } = new List<VfsVscOperationChecklist>();
}
