using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCustomerAssistanceSubCategory
{
    public int AutoGenerateId { get; set; }

    public int CategoryReferenceId { get; set; }

    public int SubCategoryId { get; set; }

    public string SubCategoryName { get; set; } = null!;

    public string SubCategoryDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCustomerAssistanceCategory CategoryReference { get; set; } = null!;

    public virtual ICollection<VfsCustomerAssistanceHdr> VfsCustomerAssistanceHdrs { get; set; } = new List<VfsCustomerAssistanceHdr>();
}
