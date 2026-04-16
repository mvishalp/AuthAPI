using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVasTransactionDtl
{
    public int AutoReferenceNo { get; set; }

    public int VasTransactionId { get; set; }

    public int VasAttributeId { get; set; }

    public int? VasAttributeOptionId { get; set; }

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public string? VasAttributeOptionValue { get; set; }

    public virtual VfsVasAttribute VasAttribute { get; set; } = null!;

    public virtual VfsVasAttributeOption? VasAttributeOption { get; set; }

    public virtual VfsVasTransactionHdr VasTransaction { get; set; } = null!;
}
