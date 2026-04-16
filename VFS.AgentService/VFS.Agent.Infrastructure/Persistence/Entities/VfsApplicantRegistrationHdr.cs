using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantRegistrationHdr
{
    public string AppReferenceNo { get; set; } = null!;

    public int VisaCategoryId { get; set; }

    public string ApplicantId { get; set; } = null!;

    public int ApplicantTypeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? SecondName { get; set; }

    public string LastName { get; set; } = null!;

    public string? FatherName { get; set; }

    public string? ArabicFirstName { get; set; }

    public string? ArabicSecondName { get; set; }

    public string? ArabicLastName { get; set; }

    public string? ArabicFatherName { get; set; }

    public int GenderId { get; set; }

    public string ServedByFemale { get; set; } = null!;

    public int MaritalStatusId { get; set; }

    public int NationalityId { get; set; }

    public int ReligionId { get; set; }

    public string? OccupationText { get; set; }

    public string? QualificationText { get; set; }

    public string? SourceOfDegreeText { get; set; }

    public string ContactNo { get; set; } = null!;

    public string EmailId { get; set; } = null!;

    public int EmbassyId { get; set; }

    public int PortOfEntryId { get; set; }

    public int ModeOfTransportId { get; set; }

    public string? CarNumberText { get; set; }

    public int ApplicationSubmissionMethodId { get; set; }

    public int ApplicationDeliveryMethodId { get; set; }

    public int? ApplicationCurrentStageId { get; set; }

    public int? ApplicationCurrentStatusId { get; set; }

    public string ENumber { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public int? VisaCombinoId { get; set; }

    public string PrimaryApplicantFlag { get; set; } = null!;

    public string? PrimaryApplicantAppReferenceNo { get; set; }

    public string? AdditionalComments { get; set; }

    public string? PhotoId { get; set; }

    public string? PhotoIdPath { get; set; }

    public DateTime? AppointmentDate { get; set; }

    public TimeOnly? AppointmentStartTime { get; set; }

    public TimeOnly? AppointmentEndTime { get; set; }

    public int? AppointmentStatusId { get; set; }

    public string? AppointmentTypeId { get; set; }

    public int? VscId { get; set; }

    public virtual VfsApplicantType ApplicantType { get; set; } = null!;

    public virtual VfsProcessStage? ApplicationCurrentStage { get; set; }

    public virtual VfsProcessStatus? ApplicationCurrentStatus { get; set; }

    public virtual VfsApplicationDeliveryMethod ApplicationDeliveryMethod { get; set; } = null!;

    public virtual VfsApplicationSubmissionMethod ApplicationSubmissionMethod { get; set; } = null!;

    public virtual VfsProcessStatus? AppointmentStatus { get; set; }

    public virtual VfsEmbassy Embassy { get; set; } = null!;

    public virtual VfsGender Gender { get; set; } = null!;

    public virtual VfsMaritalStatus MaritalStatus { get; set; } = null!;

    public virtual VfsModeOfTransport ModeOfTransport { get; set; } = null!;

    public virtual VfsNationality Nationality { get; set; } = null!;

    public virtual VfsPortOfEntry PortOfEntry { get; set; } = null!;

    public virtual VfsReligion Religion { get; set; } = null!;

    public virtual ICollection<VfsApplicantAddress> VfsApplicantAddresses { get; set; } = new List<VfsApplicantAddress>();

    public virtual ICollection<VfsApplicantAppointment> VfsApplicantAppointments { get; set; } = new List<VfsApplicantAppointment>();

    public virtual ICollection<VfsApplicantBiometric> VfsApplicantBiometrics { get; set; } = new List<VfsApplicantBiometric>();

    public virtual ICollection<VfsApplicantDocument> VfsApplicantDocuments { get; set; } = new List<VfsApplicantDocument>();

    public virtual ICollection<VfsApplicantEmbassyFee> VfsApplicantEmbassyFees { get; set; } = new List<VfsApplicantEmbassyFee>();

    public virtual ICollection<VfsApplicantInsufficiency> VfsApplicantInsufficiencies { get; set; } = new List<VfsApplicantInsufficiency>();

    public virtual ICollection<VfsApplicantPassport> VfsApplicantPassports { get; set; } = new List<VfsApplicantPassport>();

    public virtual ICollection<VfsApplicantPayableSummary> VfsApplicantPayableSummaries { get; set; } = new List<VfsApplicantPayableSummary>();

    public virtual ICollection<VfsApplicantPaymentSummary> VfsApplicantPaymentSummaries { get; set; } = new List<VfsApplicantPaymentSummary>();

    public virtual ICollection<VfsApplicantRefundHdr> VfsApplicantRefundHdrs { get; set; } = new List<VfsApplicantRefundHdr>();

    public virtual ICollection<VfsApplicantSponsor> VfsApplicantSponsors { get; set; } = new List<VfsApplicantSponsor>();

    public virtual ICollection<VfsApplicantTax> VfsApplicantTaxes { get; set; } = new List<VfsApplicantTax>();

    public virtual ICollection<VfsApplicantVa> VfsApplicantVas { get; set; } = new List<VfsApplicantVa>();

    public virtual ICollection<VfsApplicationInwardEntry> VfsApplicationInwardEntries { get; set; } = new List<VfsApplicationInwardEntry>();

    public virtual ICollection<VfsApplicationTransactionHistory> VfsApplicationTransactionHistories { get; set; } = new List<VfsApplicationTransactionHistory>();

    public virtual ICollection<VfsUserActivityAudit> VfsUserActivityAudits { get; set; } = new List<VfsUserActivityAudit>();

    public virtual ICollection<VfsVasTransactionHdr> VfsVasTransactionHdrs { get; set; } = new List<VfsVasTransactionHdr>();

    public virtual ICollection<VfsVscToken> VfsVscTokens { get; set; } = new List<VfsVscToken>();

    public virtual VfsVisaCategory VisaCategory { get; set; } = null!;

    public virtual VfsVisaDocHdr? VisaCombino { get; set; }

    public virtual VfsVsc? Vsc { get; set; }
}
