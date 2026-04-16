using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsConsulate
{
    public int ConsulateId { get; set; }

    public string ConsulateName { get; set; } = null!;

    public int CountryId { get; set; }

    public string? AdditionalInfo { get; set; }

    public int EmbassyId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCountry Country { get; set; } = null!;

    public virtual VfsEmbassy Embassy { get; set; } = null!;

    public virtual ICollection<VfsCity> VfsCities { get; set; } = new List<VfsCity>();
}
