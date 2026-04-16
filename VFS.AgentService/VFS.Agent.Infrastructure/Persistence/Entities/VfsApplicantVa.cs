using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantVa
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public int VasId { get; set; }

    public int NoOfUnits { get; set; }

    public int BaseCurrencyId { get; set; }

    public int ConvertCurrencyId { get; set; }

    public decimal? ExchangeRate { get; set; }

    public decimal? VasAmount { get; set; }

    public string? AdditonalComments { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsCurrency BaseCurrency { get; set; } = null!;

    public virtual VfsCurrency ConvertCurrency { get; set; } = null!;

    public virtual VfsVscVa Vas { get; set; } = null!;
}
