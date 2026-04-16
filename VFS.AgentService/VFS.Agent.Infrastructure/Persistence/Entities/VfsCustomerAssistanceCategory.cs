using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCustomerAssistanceCategory
{
    public int AutoGenerateId { get; set; }

    public int CategoryId { get; set; }

    public int SubjectId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string CategoryDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCustomerAssistanceSubject Subject { get; set; } = null!;

    public virtual ICollection<VfsCustomerAssistanceSubCategory> VfsCustomerAssistanceSubCategories { get; set; } = new List<VfsCustomerAssistanceSubCategory>();
}
