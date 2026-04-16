using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVscVa
{
    public int AutoReferenceNo { get; set; }

    public int VscId { get; set; }

    public int VasId { get; set; }

    public string IsActive { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? UpdatedBy { get; set; }

    //public virtual VfsVa Vas { get; set; } = null!;

    public virtual ICollection<VfsApplicantVa> VfsApplicantVas { get; set; } = new List<VfsApplicantVa>();

    public virtual ICollection<VfsVasTransactionHdr> VfsVasTransactionHdrs { get; set; } = new List<VfsVasTransactionHdr>();

    public virtual ICollection<VfsVscVasFee> VfsVscVasFees { get; set; } = new List<VfsVscVasFee>();

    public virtual ICollection<VfsVscVasPeriod> VfsVscVasPeriods { get; set; } = new List<VfsVscVasPeriod>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
