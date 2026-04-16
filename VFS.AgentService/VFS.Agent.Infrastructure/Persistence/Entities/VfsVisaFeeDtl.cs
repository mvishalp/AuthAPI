using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVisaFeeDtl
{
    public int AutoReferenceNo { get; set; }

    public int AutoGenerateId { get; set; }

    public int FeeId { get; set; }

    public int DisplayOrder { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsVisaFeeHdr AutoGenerate { get; set; } = null!;

    public virtual VfsVisaFee Fee { get; set; } = null!;
}
