using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantPayableSummary
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public decimal EmbassyFees { get; set; }

    public decimal VasFees { get; set; }

    public decimal RoundedOff { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? DeductAmount { get; set; }

    public decimal? NetPayableAmount { get; set; }

    public int CurrencyId { get; set; }

    public string? AdditonalComments { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsCurrency Currency { get; set; } = null!;
}
