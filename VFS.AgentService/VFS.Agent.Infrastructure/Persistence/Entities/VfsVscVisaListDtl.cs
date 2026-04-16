using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscVisaListDtl
{
    public int AutoGenerateId { get; set; }

    public int HdrReferenceId { get; set; }

    public int VisaCategoryId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsVscVisaListHdr HdrReference { get; set; } = null!;

    public virtual ICollection<VfsVscVisaEntriesHdr> VfsVscVisaEntriesHdrs { get; set; } = new List<VfsVscVisaEntriesHdr>();

    public virtual VfsVisaCategory VisaCategory { get; set; } = null!;
}
