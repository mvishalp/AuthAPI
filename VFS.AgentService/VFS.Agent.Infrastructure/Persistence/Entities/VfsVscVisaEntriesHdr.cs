using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscVisaEntriesHdr
{
    public int AutoGenerateId { get; set; }

    public int HdrReferenceId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsVscVisaListDtl HdrReference { get; set; } = null!;

    public virtual ICollection<VfsVscVisaEntriesDtl> VfsVscVisaEntriesDtls { get; set; } = new List<VfsVscVisaEntriesDtl>();
}
