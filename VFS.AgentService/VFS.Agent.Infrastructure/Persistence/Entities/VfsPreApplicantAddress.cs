using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsPreApplicantAddress
{
    public int AddressId { get; set; }

    public int ApplicantId { get; set; }

    public string AddressType { get; set; } = null!;

    public string FlatNo { get; set; } = null!;

    public string BuildingName { get; set; } = null!;

    public string StreetName { get; set; } = null!;

    public string AreaName { get; set; } = null!;

    public string City { get; set; } = null!;

    public int StateId { get; set; }

    public string PinCode { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsPreApplicant Applicant { get; set; } = null!;
}
