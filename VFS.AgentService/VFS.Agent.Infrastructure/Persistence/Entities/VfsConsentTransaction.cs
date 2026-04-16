using System;
using System.Collections.Generic;

namespace VFS.Appointment.Infrastructure.Persistence.Entities;

public partial class VfsConsentTransaction
{
    public int ConsentTransactionId { get; set; }

    public int ConsentFeatureid { get; set; }

    public int ConsentId { get; set; }

    public string AppointmentId { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual VfsPreAppointment Appointment { get; set; } = null!;

    public virtual VfsConsentDetail Consent { get; set; } = null!;

    public virtual VfsConsentFeature ConsentFeature { get; set; } = null!;
}
