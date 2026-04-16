using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscVisaDurationDtl
{
    public int AutoGenerateId { get; set; }

    public int HdrReferenceId { get; set; }

    public int VisaDurationId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsVscVisaDurationHdr HdrReference { get; set; } = null!;

    public virtual VfsVisaDuration VisaDuration { get; set; } = null!;
}
