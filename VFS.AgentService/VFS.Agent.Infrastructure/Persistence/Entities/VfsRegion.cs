using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsRegion
{
    public int RegionId { get; set; }

    public string RegionName { get; set; } = null!;

    public string RegionDisplayName { get; set; } = null!;

    public string RegionCode { get; set; } = null!;

    public string? AdditionalInfo { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsCountry> VfsCountries { get; set; } = new List<VfsCountry>();
}
