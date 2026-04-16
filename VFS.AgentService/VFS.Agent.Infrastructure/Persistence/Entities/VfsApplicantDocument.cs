using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantDocument
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public int CounterId { get; set; }

    public int DocumentId { get; set; }

    public int NoOfCopies { get; set; }

    public string? VerifiedBy { get; set; }

    public DateTime VerfiedDate { get; set; }

    public string AcceptedRejectedFlag { get; set; } = null!;

    public int? RejectedReasonCode { get; set; }

    public string? AdditonalComments { get; set; }

    public string? ScanFileName { get; set; }

    public string? ScanFilePath { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsVscCounterInfo Counter { get; set; } = null!;

    public virtual VfsVisaDocument Document { get; set; } = null!;

    public virtual VfsProcessStagesRejection? RejectedReasonCodeNavigation { get; set; }
}
