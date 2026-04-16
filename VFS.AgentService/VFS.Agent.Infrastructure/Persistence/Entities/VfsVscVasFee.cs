using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscVasFee
{
    public int AutoReferenceNo { get; set; }

    public int VscId { get; set; }

    public int VasId { get; set; }

    public DateOnly ValidFromDate { get; set; }

    public DateOnly ValidToDate { get; set; }

    public decimal VasAmount { get; set; }

    public decimal PgAmount { get; set; }

    public int CurrencyId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCurrency Currency { get; set; } = null!;

    public virtual VfsVscVa Vas { get; set; } = null!;

    public virtual VfsVsc Vsc { get; set; } = null!;
}
