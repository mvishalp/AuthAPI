using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsPreAppointment
{
    public string AppointmentId { get; set; } = null!;

    public int ApplicantTypeId { get; set; }

    public string? AppointmentType { get; set; }

    public string? ProcessType { get; set; }

    public int? NumberOfApplicants { get; set; }

    public int VscId { get; set; }

    public int CountryId { get; set; }

    public string? BarcodePath { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantType ApplicantType { get; set; } = null!;

    public virtual VfsCountry Country { get; set; } = null!;

    public virtual ICollection<VfsConsentTransaction> VfsConsentTransactions { get; set; } = new List<VfsConsentTransaction>();

    public virtual ICollection<VfsPreApplicant> VfsPreApplicants { get; set; } = new List<VfsPreApplicant>();

    public virtual VfsVsc Vsc { get; set; } = null!;
}
