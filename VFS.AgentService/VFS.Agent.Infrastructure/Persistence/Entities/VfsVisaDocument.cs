using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVisaDocument
{
    public int DocumentId { get; set; }

    public string DocumentName { get; set; } = null!;

    public string DocumentDisplayName { get; set; } = null!;

    public string? AdditionalText { get; set; }

    public string IsMandatory { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual ICollection<VfsApplicantDocument> VfsApplicantDocuments { get; set; } = new List<VfsApplicantDocument>();

    public virtual ICollection<VfsVisaDocDtl> VfsVisaDocDtls { get; set; } = new List<VfsVisaDocDtl>();
}
