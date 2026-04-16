using System;
using System.Collections.Generic;
using VFS.Agent.Infrastructure.Persistence.Entities;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsCountry
{
    public int CountryId { get; set; }

    public string CountryName { get; set; } = null!;

    public string CountryDisplayName { get; set; } = null!;

    public string? CountryAlpha2Code { get; set; }

    public string? CountryAlpha3Code { get; set; }

    public string? CountryNumericCode { get; set; }

    public int? RegionId { get; set; }

    public int? CurrencyId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsCurrency? Currency { get; set; }

    public virtual VfsRegion? Region { get; set; }

    public virtual ICollection<VfsAgentCountryDocumentMapping> VfsAgentCountryDocumentMappings { get; set; } = new List<VfsAgentCountryDocumentMapping>();

    public virtual ICollection<VfsAgentRegistration> VfsAgentRegistrations { get; set; } = new List<VfsAgentRegistration>();

    public virtual ICollection<VfsApplicantAddress> VfsApplicantAddresses { get; set; } = new List<VfsApplicantAddress>();

    public virtual ICollection<VfsCity> VfsCities { get; set; } = new List<VfsCity>();

    public virtual ICollection<VfsConsulate> VfsConsulates { get; set; } = new List<VfsConsulate>();

    public virtual ICollection<VfsCountryLanguageMapping> VfsCountryLanguageMappings { get; set; } = new List<VfsCountryLanguageMapping>();

    public virtual ICollection<VfsCountryVisaMapping> VfsCountryVisaMappings { get; set; } = new List<VfsCountryVisaMapping>();

    public virtual VfsCountryVscHdr? VfsCountryVscHdr { get; set; }

    public virtual ICollection<VfsCountryVscVisaCategoryMapping> VfsCountryVscVisaCategoryMappings { get; set; } = new List<VfsCountryVscVisaCategoryMapping>();

    public virtual ICollection<VfsEmbassy> VfsEmbassies { get; set; } = new List<VfsEmbassy>();

    public virtual ICollection<VfsPreApplicant> VfsPreApplicants { get; set; } = new List<VfsPreApplicant>();

    public virtual ICollection<VfsPreAppointment> VfsPreAppointments { get; set; } = new List<VfsPreAppointment>();

    public virtual ICollection<VfsVisaCombino> VfsVisaCombinos { get; set; } = new List<VfsVisaCombino>();

    public virtual ICollection<VfsVisaDocHdr> VfsVisaDocHdrs { get; set; } = new List<VfsVisaDocHdr>();

    public virtual ICollection<VfsVisaFeeHdr> VfsVisaFeeHdrs { get; set; } = new List<VfsVisaFeeHdr>();

    public virtual ICollection<VfsVscVisaListHdr> VfsVscVisaListHdrs { get; set; } = new List<VfsVscVisaListHdr>();

    public virtual ICollection<VfsVsc> VfsVscs { get; set; } = new List<VfsVsc>();
}
