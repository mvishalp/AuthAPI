using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantAppointment
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public string SlotReferenceId { get; set; } = null!;

    public int SlotStatusId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsVscSlotDtl SlotReference { get; set; } = null!;

    public virtual VfsSlotStatus SlotStatus { get; set; } = null!;
}
