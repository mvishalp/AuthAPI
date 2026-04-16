using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsTax
{
    public int TaxId { get; set; }

    public string TaxName { get; set; } = null!;

    public string TaxDisplayName { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantTax> VfsApplicantTaxes { get; set; } = new List<VfsApplicantTax>();
}
