using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVisaDocHdr
{
    public int AutoGenerateId { get; set; }

    public int CountryId { get; set; }

    public int VscId { get; set; }

    public int EmbassyId { get; set; }

    public int NationalityId { get; set; }

    public int VisaCategoryId { get; set; }

    public int VisaEntryId { get; set; }

    public int VisaDurationId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCountry Country { get; set; } = null!;

    public virtual VfsEmbassy Embassy { get; set; } = null!;

    public virtual VfsNationality Nationality { get; set; } = null!;

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsVisaDocDtl> VfsVisaDocDtls { get; set; } = new List<VfsVisaDocDtl>();

    public virtual VfsVisaCategory VisaCategory { get; set; } = null!;

    public virtual VfsVisaDuration VisaDuration { get; set; } = null!;

    public virtual VfsVisaEntry VisaEntry { get; set; } = null!;

    public virtual VfsVsc Vsc { get; set; } = null!;
}
