using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscVisaListHdr
{
    public int AutoGenerateId { get; set; }

    public int CountryId { get; set; }

    public int VscId { get; set; }

    public int EmbassyId { get; set; }

    public int NationalityId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCountry Country { get; set; } = null!;

    public virtual VfsEmbassy Embassy { get; set; } = null!;

    public virtual VfsNationality Nationality { get; set; } = null!;

    public virtual ICollection<VfsVscVisaListDtl> VfsVscVisaListDtls { get; set; } = new List<VfsVscVisaListDtl>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
