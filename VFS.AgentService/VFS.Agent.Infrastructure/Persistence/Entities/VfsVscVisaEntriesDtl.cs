using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscVisaEntriesDtl
{
    public int AutoGenerateId { get; set; }

    public int HdrReferenceId { get; set; }

    public int VisaEntryId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsVscVisaEntriesHdr HdrReference { get; set; } = null!;

    public virtual ICollection<VfsVscVisaDurationHdr> VfsVscVisaDurationHdrs { get; set; } = new List<VfsVscVisaDurationHdr>();

    public virtual VfsVisaEntry VisaEntry { get; set; } = null!;
}
