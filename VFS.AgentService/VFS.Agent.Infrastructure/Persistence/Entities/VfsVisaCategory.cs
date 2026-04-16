using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVisaCategory
{
    public int VisaCategoryId { get; set; }

    public string VisaCategoryName { get; set; } = null!;

    public string VisaCategoryDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsCountryVisaMapping> VfsCountryVisaMappings { get; set; } = new List<VfsCountryVisaMapping>();

    public virtual ICollection<VfsCountryVscVisaCategoryMapping> VfsCountryVscVisaCategoryMappings { get; set; } = new List<VfsCountryVscVisaCategoryMapping>();

    public virtual ICollection<VfsPreApplicantVisa> VfsPreApplicantVisas { get; set; } = new List<VfsPreApplicantVisa>();

    public virtual ICollection<VfsVisaCombino> VfsVisaCombinos { get; set; } = new List<VfsVisaCombino>();

    public virtual ICollection<VfsVisaDocHdr> VfsVisaDocHdrs { get; set; } = new List<VfsVisaDocHdr>();

    public virtual ICollection<VfsVisaEntry> VfsVisaEntries { get; set; } = new List<VfsVisaEntry>();

    public virtual ICollection<VfsVisaFeeHdr> VfsVisaFeeHdrs { get; set; } = new List<VfsVisaFeeHdr>();

    public virtual ICollection<VfsVisaType> VfsVisaTypes { get; set; } = new List<VfsVisaType>();

    public virtual ICollection<VfsVscVisaListDtl> VfsVscVisaListDtls { get; set; } = new List<VfsVscVisaListDtl>();
}
