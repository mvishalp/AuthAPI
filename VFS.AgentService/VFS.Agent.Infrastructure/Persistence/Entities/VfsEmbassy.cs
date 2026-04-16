using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsEmbassy
{
    public int EmbassyId { get; set; }

    public string EmbassyName { get; set; } = null!;

    public string EmbassyDisplayName { get; set; } = null!;

    public int? EnjazMappingValue { get; set; }

    public string? IsFetchArabicNameRequired { get; set; }

    public string? IsChildSponsorEditEnable { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public int? CountryId { get; set; }

    public virtual VfsCountry? Country { get; set; }

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsConsulate> VfsConsulates { get; set; } = new List<VfsConsulate>();

    public virtual ICollection<VfsPreApplicantVisa> VfsPreApplicantVisas { get; set; } = new List<VfsPreApplicantVisa>();

    public virtual ICollection<VfsVisaCombino> VfsVisaCombinos { get; set; } = new List<VfsVisaCombino>();

    public virtual ICollection<VfsVisaDocHdr> VfsVisaDocHdrs { get; set; } = new List<VfsVisaDocHdr>();

    public virtual ICollection<VfsVisaFeeHdr> VfsVisaFeeHdrs { get; set; } = new List<VfsVisaFeeHdr>();

    public virtual ICollection<VfsVscEmbassyDtl> VfsVscEmbassyDtls { get; set; } = new List<VfsVscEmbassyDtl>();

    public virtual ICollection<VfsVscVisaListHdr> VfsVscVisaListHdrs { get; set; } = new List<VfsVscVisaListHdr>();

    public virtual ICollection<VfsVsc> VfsVscs { get; set; } = new List<VfsVsc>();
}
