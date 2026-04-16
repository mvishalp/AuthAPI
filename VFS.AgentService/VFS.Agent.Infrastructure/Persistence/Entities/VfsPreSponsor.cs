using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsPreSponsor
{
    public int SponsorId { get; set; }

    public int ApplicantId { get; set; }

    public string? InvitationNumber { get; set; }

    public string? SponsorIdentifier { get; set; }

    public string? SponsorName { get; set; }

    public string? SponsorPhone { get; set; }

    public string? SponsorAddress { get; set; }

    public string Purpose { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsPreApplicant Applicant { get; set; } = null!;
}
