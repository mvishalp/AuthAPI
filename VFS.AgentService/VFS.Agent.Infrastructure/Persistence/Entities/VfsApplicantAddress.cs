using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsApplicantAddress
{
    public string AppReferenceNo { get; set; } = null!;

    public int AddressId { get; set; }

    public string AddressType { get; set; } = null!;

    public string FlatNo { get; set; } = null!;

    public string BuildingName { get; set; } = null!;

    public string StreetName { get; set; } = null!;

    public string AreaName { get; set; } = null!;

    public string CityNameText { get; set; } = null!;

    public string StateNameText { get; set; } = null!;

    public string PinZipCode { get; set; } = null!;

    public int CountryId { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual VfsApplicantRegistrationHdr AppReferenceNoNavigation { get; set; } = null!;

    public virtual VfsCountry Country { get; set; } = null!;
}
