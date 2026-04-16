using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsUser
{
    public string VfsUserId { get; set; } = null!;

    public string VfsUserName { get; set; } = null!;

    public string UserDisplayName { get; set; } = null!;

    public string? EMailId { get; set; }

    public int UserLanguage { get; set; }

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual VfsLanguage UserLanguageNavigation { get; set; } = null!;

    public virtual ICollection<VfsUsersRole> VfsUsersRoles { get; set; } = new List<VfsUsersRole>();

    public virtual ICollection<VfsVscCashInTransaction> VfsVscCashInTransactions { get; set; } = new List<VfsVscCashInTransaction>();

    public virtual ICollection<VfsVscDailyChecklistActivity> VfsVscDailyChecklistActivities { get; set; } = new List<VfsVscDailyChecklistActivity>();
}
