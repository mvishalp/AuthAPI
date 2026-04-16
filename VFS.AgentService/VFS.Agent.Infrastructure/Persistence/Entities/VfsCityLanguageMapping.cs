using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCityLanguageMapping
{
    public int CityLanguageId { get; set; }

    public int CityId { get; set; }

    public int LanguageId { get; set; }

    public string ShowWebsite { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCity City { get; set; } = null!;

    public virtual VfsLanguage Language { get; set; } = null!;
}
