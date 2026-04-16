using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsProcessStage
{
    public int ProcessStageId { get; set; }

    public string ProcessStageName { get; set; } = null!;

    public string ProcessStageDisplayName { get; set; } = null!;

    public string InwardOutwardFlag { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsApplicationTransactionHistory> VfsApplicationTransactionHistories { get; set; } = new List<VfsApplicationTransactionHistory>();

    public virtual ICollection<VfsProcessStagesRejection> VfsProcessStagesRejections { get; set; } = new List<VfsProcessStagesRejection>();

    public virtual ICollection<VfsProcessStatus> VfsProcessStatuses { get; set; } = new List<VfsProcessStatus>();
}
