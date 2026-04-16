using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantRefundHdr
{
    public int AutoReferenceNo { get; set; }

    public string AppReferenceNo { get; set; } = null!;

    public string RequestId { get; set; } = null!;

    public DateTime RequestDate { get; set; }

    public string? AdditionalComments { get; set; }

    public string ApproveRejectFlag { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual ICollection<VfsApplicantRefundDtl> VfsApplicantRefundDtls { get; set; } = new List<VfsApplicantRefundDtl>();
}
