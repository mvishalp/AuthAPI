using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsPrePassport
{
    public int PassportId { get; set; }

    public int ApplicantId { get; set; }

    public string PassportNumber { get; set; } = null!;

    public int PassportTypeId { get; set; }

    public string PlaceOfIssue { get; set; } = null!;

    public DateOnly DateOfIssue { get; set; }

    public DateOnly ExpiryDate { get; set; }

    public string PlaceOfBirth { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string NationalIdNumber { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsPreApplicant Applicant { get; set; } = null!;

    public virtual VfsPassportType PassportType { get; set; } = null!;
}
