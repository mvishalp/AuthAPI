using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsVsc
{
    public int VscId { get; set; }

    public string VscCenterName { get; set; } = null!;

    public string? EmailId { get; set; }

    public string VscCenterAddress { get; set; } = null!;

    public int CityId { get; set; }

    public int VscTypeId { get; set; }

    public string? AdditionalInfo { get; set; }

    public int? ParentVscId { get; set; }

    public string? VscCode { get; set; }

    public int? NumberOfSlotsToBeMerged { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public int? CountryId { get; set; }

    public int? EmbassyId { get; set; }

    public string? CityZipcode { get; set; }

    public string? WorkingDays { get; set; }

    public string? WorkingHours { get; set; }

    public virtual VfsCity City { get; set; } = null!;

    public virtual VfsCountry? Country { get; set; }

    public virtual VfsEmbassy? Embassy { get; set; }

    public virtual ICollection<VfsApplicantRegistrationHdr> VfsApplicantRegistrationHdrs { get; set; } = new List<VfsApplicantRegistrationHdr>();

    public virtual ICollection<VfsConsentDetail> VfsConsentDetails { get; set; } = new List<VfsConsentDetail>();

    public virtual ICollection<VfsCountryVscDtl> VfsCountryVscDtls { get; set; } = new List<VfsCountryVscDtl>();

    public virtual ICollection<VfsCountryVscVisaCategoryMapping> VfsCountryVscVisaCategoryMappings { get; set; } = new List<VfsCountryVscVisaCategoryMapping>();

    public virtual ICollection<VfsCustomerAssistanceHdr> VfsCustomerAssistanceHdrs { get; set; } = new List<VfsCustomerAssistanceHdr>();

    public virtual ICollection<VfsHolidayVsc> VfsHolidayVscs { get; set; } = new List<VfsHolidayVsc>();

    public virtual ICollection<VfsPreAppointment> VfsPreAppointments { get; set; } = new List<VfsPreAppointment>();

    public virtual ICollection<VfsUserActivityAudit> VfsUserActivityAudits { get; set; } = new List<VfsUserActivityAudit>();

    public virtual ICollection<VfsUsersRole> VfsUsersRoles { get; set; } = new List<VfsUsersRole>();

    public virtual ICollection<VfsVisaCombino> VfsVisaCombinos { get; set; } = new List<VfsVisaCombino>();

    public virtual ICollection<VfsVisaDocHdr> VfsVisaDocHdrs { get; set; } = new List<VfsVisaDocHdr>();

    public virtual ICollection<VfsVisaFeeHdr> VfsVisaFeeHdrs { get; set; } = new List<VfsVisaFeeHdr>();

    public virtual ICollection<VfsVscCounterInfo> VfsVscCounterInfos { get; set; } = new List<VfsVscCounterInfo>();

    public virtual ICollection<VfsVscDailyEwallentBalance> VfsVscDailyEwallentBalances { get; set; } = new List<VfsVscDailyEwallentBalance>();

    public virtual VfsVscEmbassyHdr? VfsVscEmbassyHdr { get; set; }

    public virtual ICollection<VfsVscHierarchyNode> VfsVscHierarchyNodes { get; set; } = new List<VfsVscHierarchyNode>();

    public virtual ICollection<VfsVscOperationChecklist> VfsVscOperationChecklists { get; set; } = new List<VfsVscOperationChecklist>();

    public virtual ICollection<VfsVscQueue> VfsVscQueues { get; set; } = new List<VfsVscQueue>();

    public virtual ICollection<VfsVscSlotHdr> VfsVscSlotHdrs { get; set; } = new List<VfsVscSlotHdr>();

    public virtual ICollection<VfsVscToken> VfsVscTokens { get; set; } = new List<VfsVscToken>();

    public virtual ICollection<VfsVscVa> VfsVscVas { get; set; } = new List<VfsVscVa>();

    public virtual ICollection<VfsVscVasFee> VfsVscVasFees { get; set; } = new List<VfsVscVasFee>();

    public virtual ICollection<VfsVscVisaListHdr> VfsVscVisaListHdrs { get; set; } = new List<VfsVscVisaListHdr>();

    public virtual VfsVscType VscType { get; set; } = null!;
}
