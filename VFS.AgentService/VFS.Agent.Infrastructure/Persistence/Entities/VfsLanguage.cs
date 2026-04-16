using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsLanguage
{
    public int LanguageId { get; set; }

    public string LanguageName { get; set; } = null!;

    public string LanguageDisplayName { get; set; } = null!;

    public string LanguageIsoCode { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsCityLanguageMapping> VfsCityLanguageMappings { get; set; } = new List<VfsCityLanguageMapping>();

    public virtual ICollection<VfsCountryLanguageMapping> VfsCountryLanguageMappings { get; set; } = new List<VfsCountryLanguageMapping>();

    public virtual ICollection<VfsUser> VfsUsers { get; set; } = new List<VfsUser>();
}
