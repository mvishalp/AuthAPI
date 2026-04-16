using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCurrency
{
    public int CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = null!;

    public string SapCurrencyCode { get; set; } = null!;

    public string CurrencyName { get; set; } = null!;

    public string CurrencyDescriptionArabic { get; set; } = null!;

    public string CurrencyDescription { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantEmbassyFee> VfsApplicantEmbassyFeeBaseCurrencies { get; set; } = new List<VfsApplicantEmbassyFee>();

    public virtual ICollection<VfsApplicantEmbassyFee> VfsApplicantEmbassyFeeConvertCurrencies { get; set; } = new List<VfsApplicantEmbassyFee>();

    public virtual ICollection<VfsApplicantPayableSummary> VfsApplicantPayableSummaries { get; set; } = new List<VfsApplicantPayableSummary>();

    public virtual ICollection<VfsApplicantTax> VfsApplicantTaxBaseCurrencies { get; set; } = new List<VfsApplicantTax>();

    public virtual ICollection<VfsApplicantTax> VfsApplicantTaxConvertCurrencies { get; set; } = new List<VfsApplicantTax>();

    public virtual ICollection<VfsApplicantVa> VfsApplicantVaBaseCurrencies { get; set; } = new List<VfsApplicantVa>();

    public virtual ICollection<VfsApplicantVa> VfsApplicantVaConvertCurrencies { get; set; } = new List<VfsApplicantVa>();

    public virtual ICollection<VfsCountry> VfsCountries { get; set; } = new List<VfsCountry>();

    public virtual ICollection<VfsVisaFee> VfsVisaFees { get; set; } = new List<VfsVisaFee>();

    public virtual ICollection<VfsVscCashInTransaction> VfsVscCashInTransactions { get; set; } = new List<VfsVscCashInTransaction>();

    public virtual ICollection<VfsVscDailyEwallentBalance> VfsVscDailyEwallentBalances { get; set; } = new List<VfsVscDailyEwallentBalance>();

    public virtual ICollection<VfsVscVasFee> VfsVscVasFees { get; set; } = new List<VfsVscVasFee>();

    public virtual ICollection<VfsVscVasPeriod> VfsVscVasPeriods { get; set; } = new List<VfsVscVasPeriod>();
}
