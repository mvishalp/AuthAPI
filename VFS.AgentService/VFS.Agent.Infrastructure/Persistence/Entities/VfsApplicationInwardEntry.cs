using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicationInwardEntry
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public DateTime SecurityCheckDate { get; set; }

    public string AllowedToNextProcess { get; set; } = null!;

    public int? RejectedReasonCode { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsProcessStagesRejection? RejectedReasonCodeNavigation { get; set; }
}
