using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCustomerAssistanceDtl
{
    public int AutoGenerateId { get; set; }

    public string CustomerFileId { get; set; } = null!;

    public string CustomerFileName { get; set; } = null!;

    public int CustomerFileType { get; set; }

    public string CustomerFileSize { get; set; } = null!;

    public string CustomerFilePath { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public int Id { get; set; }

    public virtual VfsCustomerAssistanceHdr AutoGenerate { get; set; } = null!;

    public virtual VfsFileType CustomerFileTypeNavigation { get; set; } = null!;
}
