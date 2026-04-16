using System;
using System.Collections.Generic;
using VFS.Agent.Infrastructure.Persistence.Entities;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCity
{
    public int CityId { get; set; }

    public int ConsulateId { get; set; }

    public string CityName { get; set; } = null!;

    public string? AdditionalInfo { get; set; }

    public string? EmailId { get; set; }

    public string? ContactPerson { get; set; }

    public string? ContactNumber { get; set; }

    public int CountryId { get; set; }

    public string? IsVscEnabled { get; set; }

    public string? IsVscSelectionEnabled { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsConsulate Consulate { get; set; } = null!;

    public virtual VfsCountry Country { get; set; } = null!;

    public virtual ICollection<VfsAgentRegistration> VfsAgentRegistrations { get; set; } = new List<VfsAgentRegistration>();

    public virtual ICollection<VfsCityLanguageMapping> VfsCityLanguageMappings { get; set; } = new List<VfsCityLanguageMapping>();

   // public virtual ICollection<VfsVsc> VfsVscs { get; set; } = new List<VfsVsc>();
}
