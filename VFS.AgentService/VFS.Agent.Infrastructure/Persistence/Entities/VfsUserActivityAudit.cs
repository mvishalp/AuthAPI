using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsUserActivityAudit
{
    public int AutoReferenceNo { get; set; }

    public DateTime TransactionDate { get; set; }

    public int UserRoleId { get; set; }

    public int? VscId { get; set; }

    public string? AppReferenceNo { get; set; }

    public int TaskId { get; set; }

    public string TaskCompletedYn { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsApplicantRegistrationHdr? AppReferenceNoNavigation { get; set; }

    public virtual VfsUsersRole UserRole { get; set; } = null!;

    public virtual VfsVsc? Vsc { get; set; }
}
