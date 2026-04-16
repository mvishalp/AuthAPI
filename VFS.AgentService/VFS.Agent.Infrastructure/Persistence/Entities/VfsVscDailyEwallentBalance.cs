using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscDailyEwallentBalance
{
    public long AutoGenerateId { get; set; }

    public int VscId { get; set; }

    public DateTime TransactionDate { get; set; }

    public decimal? OpbalAmount { get; set; }

    public decimal? ClbalAmount { get; set; }

    public int CurrencyId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsCurrency Currency { get; set; } = null!;

    public virtual VfsVsc Vsc { get; set; } = null!;
}
