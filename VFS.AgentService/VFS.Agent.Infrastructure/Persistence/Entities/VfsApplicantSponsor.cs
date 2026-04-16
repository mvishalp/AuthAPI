using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantSponsor
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public string SponsorName { get; set; } = null!;

    public string InvitationPreapprovalNumber { get; set; } = null!;

    public string SponsorId { get; set; } = null!;

    public string? SponsorAddress { get; set; }

    public string? SponsorPhoneNumber { get; set; }

    public string ApplicantPurpose { get; set; } = null!;

    public int PortOfEntryId { get; set; }

    public int ModeOfTransportId { get; set; }

    public string? CompanyInformation { get; set; }

    public string? KsaHomeAddress { get; set; }

    public DateTime? ExpectedEntryDate { get; set; }

    public string? JobPosition { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsModeOfTransport ModeOfTransport { get; set; } = null!;

    public virtual VfsPortOfEntry PortOfEntry { get; set; } = null!;
}
