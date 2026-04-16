using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscSlotDtl
{
    public string SlotReferenceId { get; set; } = null!;

    public int SlotRefHdrId { get; set; }

    public TimeOnly SlotStartTime { get; set; }

    public TimeOnly SlotEndTime { get; set; }

    public string SlotType { get; set; } = null!;

    public string IsAllocated { get; set; } = null!;

    public string? AppReferenceNo { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public DateTime? SlotDate { get; set; }

    public virtual VfsVscSlotHdr SlotRefHdr { get; set; } = null!;

    public virtual ICollection<VfsApplicantAppointment> VfsApplicantAppointments { get; set; } = new List<VfsApplicantAppointment>();
}
