using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsInsufficiencyProcessDtl
{
    public int InsufficiencyProcessHdrId { get; set; }

    public int InsufficiencyProcessDtlId { get; set; }

    public string InsufficiencyProcessSubName { get; set; } = null!;

    public string InsufficiencyProcessSubDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsInsufficiencyProcessHdr InsufficiencyProcessHdr { get; set; } = null!;

    public virtual ICollection<VfsApplicantInsufficiency> VfsApplicantInsufficiencies { get; set; } = new List<VfsApplicantInsufficiency>();
}
