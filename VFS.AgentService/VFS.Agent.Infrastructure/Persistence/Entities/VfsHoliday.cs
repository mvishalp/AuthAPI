using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsHoliday
{
    public int HolidayId { get; set; }

    public string HolidayName { get; set; } = null!;

    public string? HolidayDisplayName { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsHolidayVsc> VfsHolidayVscs { get; set; } = new List<VfsHolidayVsc>();
}
