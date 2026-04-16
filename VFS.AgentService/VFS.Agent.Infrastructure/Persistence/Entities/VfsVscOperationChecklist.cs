using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscOperationChecklist
{
    public long ChecklistId { get; set; }

    public string ChecklistName { get; set; } = null!;

    public string ChecklistDisplayName { get; set; } = null!;

    public string? ChecklistArabicName { get; set; }

    public string? ChecklistDescription { get; set; }

    public int? ChecklistParentId { get; set; }

    public string? ChecklistStatusFlag { get; set; }

    public string? ChecklistChildFlag { get; set; }

    public int VscId { get; set; }

    public string RoleId { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual VfsRole Role { get; set; } = null!;

    public virtual ICollection<VfsVscDailyChecklistActivity> VfsVscDailyChecklistActivities { get; set; } = new List<VfsVscDailyChecklistActivity>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
