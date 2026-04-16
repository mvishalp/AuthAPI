using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantPaymentSummary
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public string PaymentReceiptId { get; set; } = null!;

    public DateTime PaymentReceiptDate { get; set; }

    public int ModeOfPaymentId { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal AmountReceived { get; set; }

    public string? PaymentReferenceNo { get; set; }

    public DateTime? PaymentReferenceDate { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? IarFilePath { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsModeOfPayment ModeOfPayment { get; set; } = null!;
}
