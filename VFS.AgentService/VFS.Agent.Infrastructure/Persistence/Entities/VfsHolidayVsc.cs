using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsHolidayVsc
{
    public int HolidayId { get; set; }

    public int VscId { get; set; }

    public DateOnly HolidayDate { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsHoliday Holiday { get; set; } = null!;

    public virtual VfsVsc Vsc { get; set; } = null!;
}
