using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscEmbassyDtl
{
    public int VscId { get; set; }

    public int EmbassyId { get; set; }

    public string PrimaryEmbassyFlag { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsEmbassy Embassy { get; set; } = null!;

    public virtual VfsVscEmbassyHdr Vsc { get; set; } = null!;
}
