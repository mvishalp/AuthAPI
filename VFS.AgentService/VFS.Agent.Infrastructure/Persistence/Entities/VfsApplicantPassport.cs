using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantPassport
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public string PassportNo { get; set; } = null!;

    public int PassportTypeId { get; set; }

    public string PlaceOfIssueText { get; set; } = null!;

    public DateTime DateOfIssue { get; set; }

    public DateTime ExpiryDate { get; set; }

    public string PlaceOfBirth { get; set; } = null!;

    public DateTime DateOfBirth { get; set; }

    public string ArabicPassportYn { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsPassportType PassportType { get; set; } = null!;
}
