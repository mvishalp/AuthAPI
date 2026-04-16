using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscSlotHdr
{
    public int SlotHdrId { get; set; }

    public int VscId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public TimeOnly WorkStartTime { get; set; }

    public TimeOnly WorkEndDate { get; set; }

    public TimeOnly BreakStartTime { get; set; }

    public TimeOnly BreakEndTime { get; set; }

    public int SlotSize { get; set; }

    public int SlotDuration { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsVscSlotDtl> VfsVscSlotDtls { get; set; } = new List<VfsVscSlotDtl>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
