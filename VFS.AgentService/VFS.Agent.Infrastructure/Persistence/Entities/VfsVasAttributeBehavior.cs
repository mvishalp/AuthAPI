using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVasAttributeBehavior
{
    public int AutoRefernceNo { get; set; }

    public int VasAttributeId { get; set; }

    public string? OtpPolicy { get; set; }

    public string ValidationRegex { get; set; } = null!;

    public string MaskValue { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsVasAttribute VasAttribute { get; set; } = null!;
}
