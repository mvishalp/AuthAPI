using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsInsufficiencyProcessHdr
{
    public int InsufficiencyProcessHdrId { get; set; }

    public string InsufficiencyProcessName { get; set; } = null!;

    public string InsufficiencyProcessDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsInsufficiencyProcessDtl> VfsInsufficiencyProcessDtls { get; set; } = new List<VfsInsufficiencyProcessDtl>();
}
