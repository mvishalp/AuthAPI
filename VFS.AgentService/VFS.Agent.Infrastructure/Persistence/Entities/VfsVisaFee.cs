using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVisaFee
{
    public int FeeId { get; set; }

    public string FeeName { get; set; } = null!;

    public string? FeeDisplayName { get; set; }

    public int CurrencyId { get; set; }

    public string CountryVscFlag { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCurrency Currency { get; set; } = null!;

    public virtual ICollection<VfsApplicantEmbassyFee> VfsApplicantEmbassyFees { get; set; } = new List<VfsApplicantEmbassyFee>();

    public virtual ICollection<VfsVisaFeeDtl> VfsVisaFeeDtls { get; set; } = new List<VfsVisaFeeDtl>();
}
