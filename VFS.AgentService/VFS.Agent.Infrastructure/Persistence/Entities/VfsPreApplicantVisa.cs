using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsPreApplicantVisa
{
    public int ApplicantVisaId { get; set; }

    public int ApplicantId { get; set; }

    public int NationalityId { get; set; }

    public int VisaTypeId { get; set; }

    public int NumberOfEntriesId { get; set; }

    public int VisaValidityId { get; set; }

    public int SaudiMissionId { get; set; }

    public int PortOfEntryId { get; set; }

    public int TransportModeId { get; set; }

    public string? CarNumber { get; set; }

    public string? FlightNumber { get; set; }

    public string? VesselNumber { get; set; }

    public string? CompanyName { get; set; }

    public string KsaHomeAddress { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsPreApplicant Applicant { get; set; } = null!;

    public virtual VfsNationality Nationality { get; set; } = null!;

    public virtual VfsVisaEntry NumberOfEntries { get; set; } = null!;

    public virtual VfsPortOfEntry PortOfEntry { get; set; } = null!;

    public virtual VfsEmbassy SaudiMission { get; set; } = null!;

    public virtual VfsModeOfTransport TransportMode { get; set; } = null!;

    public virtual VfsVisaCategory VisaType { get; set; } = null!;

    public virtual VfsVisaDuration VisaValidity { get; set; } = null!;
}
