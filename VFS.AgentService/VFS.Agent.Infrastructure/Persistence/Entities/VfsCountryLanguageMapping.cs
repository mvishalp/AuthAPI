using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCountryLanguageMapping
{
    public int CountryId { get; set; }

    public int LanguageId { get; set; }

    public string CountryDisplayName { get; set; } = null!;

    public string LanguageDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCountry Country { get; set; } = null!;

    public virtual VfsLanguage Language { get; set; } = null!;
}
