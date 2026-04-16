using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsSlotStatus
{
    public int SlotStatusId { get; set; }

    public string SlotStatusName { get; set; } = null!;

    public string SlotStatusDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantAppointment> VfsApplicantAppointments { get; set; } = new List<VfsApplicantAppointment>();
}
