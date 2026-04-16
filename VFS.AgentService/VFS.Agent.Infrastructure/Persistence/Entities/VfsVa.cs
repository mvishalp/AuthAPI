using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVa
{
    public int VasId { get; set; }

    public string VasCode { get; set; } = null!;

    public string VasName { get; set; } = null!;

    public string VasDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public string? VasDescription { get; set; }

    public string? VasDescriptionArabic { get; set; }

    public string? VasUnits { get; set; }

    public virtual ICollection<VfsVasAttribute> VfsVasAttributes { get; set; } = new List<VfsVasAttribute>();

    public virtual ICollection<VfsVasDependencyRule> VfsVasDependencyRuleChildVas { get; set; } = new List<VfsVasDependencyRule>();

    public virtual ICollection<VfsVasDependencyRule> VfsVasDependencyRuleParentVas { get; set; } = new List<VfsVasDependencyRule>();

    public virtual ICollection<VfsVasRole> VfsVasRoles { get; set; } = new List<VfsVasRole>();

    public virtual ICollection<VfsVscVa> VfsVscVas { get; set; } = new List<VfsVscVa>();
}
