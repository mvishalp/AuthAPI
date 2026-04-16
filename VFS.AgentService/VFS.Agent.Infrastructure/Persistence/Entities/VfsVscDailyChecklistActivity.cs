using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscDailyChecklistActivity
{
    public long AutoReferenceNo { get; set; }

    public string VscUserId { get; set; } = null!;

    public DateTime TransactionDate { get; set; }

    public long ChecklistId { get; set; }

    public string ChecklistStatus { get; set; } = null!;

    public string? AdditionalComments { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsVscOperationChecklist Checklist { get; set; } = null!;

    public virtual VfsUser VscUser { get; set; } = null!;
}
