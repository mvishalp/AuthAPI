using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVasAttribute
{
    public int VasAttributeId { get; set; }

    public string VasAttributeCode { get; set; } = null!;

    public string VasAttributeName { get; set; } = null!;

    public string VasAttributeDisplayName { get; set; } = null!;

    public int VasId { get; set; }

    public string? DataTypeDisplay { get; set; }

    public string DisplayOrder { get; set; } = null!;

    public string IsMandatory { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsVa Vas { get; set; } = null!;

    public virtual ICollection<VfsVasAttributeBehavior> VfsVasAttributeBehaviors { get; set; } = new List<VfsVasAttributeBehavior>();

    public virtual ICollection<VfsVasAttributeOption> VfsVasAttributeOptions { get; set; } = new List<VfsVasAttributeOption>();

    public virtual ICollection<VfsVasTransactionDtl> VfsVasTransactionDtls { get; set; } = new List<VfsVasTransactionDtl>();
}
