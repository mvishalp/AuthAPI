using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantRefundDtl
{
    public int AutoReferenceNo { get; set; }

    public int HdrReferenceId { get; set; }

    public int? EmbassyFeeId { get; set; }

    public int? VasFeeId { get; set; }

    public decimal? AmountReceived { get; set; }

    public decimal? AmountRefundable { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantEmbassyFee? EmbassyFee { get; set; }

    public virtual VfsApplicantRefundHdr HdrReference { get; set; } = null!;
}
