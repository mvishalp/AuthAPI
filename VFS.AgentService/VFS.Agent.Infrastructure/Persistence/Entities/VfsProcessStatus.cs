using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsProcessStatus
{
    public int AutoReferenceNo { get; set; }

    public int ProcessStageId { get; set; }

    public int ProcessStatusId { get; set; }

    public string ProcessStatusName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsProcessStage ProcessStage { get; set; } = null!;

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrApplicationCurrentStatuses { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrAppointmentStatuses { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsApplicationTransactionHistory> VfsApplicationTransactionHistories { get; set; } = new List<VfsApplicationTransactionHistory>();
}
