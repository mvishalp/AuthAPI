using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVasAttributeOption
{
    public int VasAttributeOptionId { get; set; }

    public int VasAttributeId { get; set; }

    public string VasAttributeOptionName { get; set; } = null!;

    public string VasAttributeOptionDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsVasAttribute VasAttribute { get; set; } = null!;

    public virtual ICollection<VfsVasTransactionDtl> VfsVasTransactionDtls { get; set; } = new List<VfsVasTransactionDtl>();
}
