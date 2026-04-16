using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscCashInTransaction
{
    public long AutoGenerateId { get; set; }

    public long TaskId { get; set; }

    public DateTime TransactionDate { get; set; }

    public string CashInUserId { get; set; } = null!;

    public string? CashInStatus { get; set; }

    public string? CashInApprovalStatus { get; set; }

    public string? CashInActionFlag { get; set; }

    public int CashInPaymentModeId { get; set; }

    public decimal? CashInActualAmount { get; set; }

    public int CashInCurrencyId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsCurrency CashInCurrency { get; set; } = null!;

    public virtual VfsModeOfPayment CashInPaymentMode { get; set; } = null!;

    public virtual VfsUser CashInUser { get; set; } = null!;

    public virtual VfsOperationTask Task { get; set; } = null!;
}
