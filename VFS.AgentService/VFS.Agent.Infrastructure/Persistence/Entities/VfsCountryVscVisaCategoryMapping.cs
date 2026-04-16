using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCountryVscVisaCategoryMapping
{
    public int CountryId { get; set; }

    public int VscId { get; set; }

    public int VisaCategoryId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCountry Country { get; set; } = null!;

    public virtual VfsVisaCategory VisaCategory { get; set; } = null!;

    public virtual VfsVsc Vsc { get; set; } = null!;
}
