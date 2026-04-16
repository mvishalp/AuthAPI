using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVisaDuration
{
    public int VisaDurationId { get; set; }

    public string VisaDurationName { get; set; } = null!;

    public string IsConfiguredByNationality { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsPreApplicantVisa> VfsPreApplicantVisas { get; set; } = new List<VfsPreApplicantVisa>();

    public virtual ICollection<VfsVisaCombino> VfsVisaCombinos { get; set; } = new List<VfsVisaCombino>();

    public virtual ICollection<VfsVisaDocHdr> VfsVisaDocHdrs { get; set; } = new List<VfsVisaDocHdr>();

    public virtual ICollection<VfsVisaFeeHdr> VfsVisaFeeHdrs { get; set; } = new List<VfsVisaFeeHdr>();

    public virtual ICollection<VfsVisaType> VfsVisaTypes { get; set; } = new List<VfsVisaType>();

    public virtual ICollection<VfsVscVisaDurationDtl> VfsVscVisaDurationDtls { get; set; } = new List<VfsVscVisaDurationDtl>();
}
