using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsModeOfTransport
{
    public int ModeOfTransportId { get; set; }

    public string ModeOfTransportName { get; set; } = null!;

    public string ModeOfTransportDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsApplicantSponsor> VfsApplicantSponsors { get; set; } = new List<VfsApplicantSponsor>();

    public virtual ICollection<VfsPreApplicantVisa> VfsPreApplicantVisas { get; set; } = new List<VfsPreApplicantVisa>();
}
