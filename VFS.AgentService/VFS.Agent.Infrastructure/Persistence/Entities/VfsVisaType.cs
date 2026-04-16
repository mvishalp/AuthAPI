using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVisaType
{
    public int VisaTypeId { get; set; }

    public string VisaTypeName { get; set; } = null!;

    public string VisaTypeDisplayName { get; set; } = null!;

    public int VisaCategoryId { get; set; }

    public int VisaEntryId { get; set; }

    public int VisaDurationId { get; set; }

    public string IsMedicalFee { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsVisaCategory VisaCategory { get; set; } = null!;

    public virtual VfsVisaDuration VisaDuration { get; set; } = null!;

    public virtual VfsVisaEntry VisaEntry { get; set; } = null!;
}
