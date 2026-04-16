using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantBiometric
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public int CounterId { get; set; }

    public int BiometricTestId { get; set; }

    public string BiometricTestStatus { get; set; } = null!;

    public int? RejectedReasonCode { get; set; }

    public string? BiometricTestComments { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsBiometricTestList BiometricTest { get; set; } = null!;

    public virtual VfsVscCounterInfo Counter { get; set; } = null!;

    public virtual VfsProcessStagesRejection? RejectedReasonCodeNavigation { get; set; }
}
