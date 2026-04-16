using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVasDependencyRule
{
    public int VasRuleId { get; set; }

    public int ParentVasId { get; set; }

    public int ChildVasId { get; set; }

    public string RuleType { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsVa ChildVas { get; set; } = null!;

    public virtual VfsVa ParentVas { get; set; } = null!;
}
