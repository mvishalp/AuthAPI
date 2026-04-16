using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsFileType
{
    public int FileTypeId { get; set; }

    public string FileTypeName { get; set; } = null!;

    public string FileTypeDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsAgentRegistrationSupportDoc> VfsAgentRegistrationSupportDocs { get; set; } = new List<VfsAgentRegistrationSupportDoc>();

    public virtual ICollection<VfsCustomerAssistanceDtl> VfsCustomerAssistanceDtls { get; set; } = new List<VfsCustomerAssistanceDtl>();
}
