using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsPreApplicant
{
    public int ApplicantId { get; set; }

    public string AppointmentId { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? SecondName { get; set; }

    public string LastName { get; set; } = null!;

    public string? FirstNameAr { get; set; }

    public string? SecondNameAr { get; set; }

    public string? LastNameAr { get; set; }

    public string? FatherName { get; set; }

    public int GenderId { get; set; }

    public string? ServedByFemale { get; set; }

    public int MaritalStatusId { get; set; }

    public int ReligionId { get; set; }

    public string Occupation { get; set; } = null!;

    public string Qualification { get; set; } = null!;

    public string? SourceOfDegree { get; set; }

    public string ContactNumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int ResidencyCountryId { get; set; }

    public DateOnly ExpectedEntryDate { get; set; }

    public string? HasArabicPassport { get; set; }

    public string? Vas { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsPreAppointment Appointment { get; set; } = null!;

    public virtual VfsGender Gender { get; set; } = null!;

    public virtual VfsMaritalStatus MaritalStatus { get; set; } = null!;

    public virtual VfsReligion Religion { get; set; } = null!;

    public virtual VfsCountry ResidencyCountry { get; set; } = null!;

    public virtual ICollection<VfsPreApplicantAddress> VfsPreApplicantAddresses { get; set; } = new List<VfsPreApplicantAddress>();

    public virtual ICollection<VfsPreApplicantVisa> VfsPreApplicantVisas { get; set; } = new List<VfsPreApplicantVisa>();

    public virtual ICollection<VfsPrePassport> VfsPrePassports { get; set; } = new List<VfsPrePassport>();

    public virtual ICollection<VfsPreSponsor> VfsPreSponsors { get; set; } = new List<VfsPreSponsor>();
}
