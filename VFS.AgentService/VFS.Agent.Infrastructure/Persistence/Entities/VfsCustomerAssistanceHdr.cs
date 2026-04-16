using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCustomerAssistanceHdr
{
    public int AutoGenerateId { get; set; }

    public int VscId { get; set; }

    public int CaReferenceId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string MessageText { get; set; } = null!;

    public string EmailId { get; set; } = null!;

    public string MobileNo { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCustomerAssistanceSubCategory CaReference { get; set; } = null!;

    public virtual ICollection<VfsCustomerAssistanceDtl> VfsCustomerAssistanceDtls { get; set; } = new List<VfsCustomerAssistanceDtl>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
