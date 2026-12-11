using KTSMS.App.Enums;

namespace KTSMS.App.Models.Criteria
{
    /// <summary>
    /// The search text and filters chosen on the vehicle screen.
    /// A <c>null</c> or empty value means "All" for that criterion.
    /// </summary>
    public class VehicleSearchCriteria
    {
        /// <summary>Gets or sets text to find anywhere in the number plate.</summary>
        public string? RegistrationText { get; set; }

        /// <summary>Gets or sets the SACCO filter.</summary>
        public int? SaccoId { get; set; }

        /// <summary>Gets or sets the vehicle category filter.</summary>
        public VehicleCategory? Category { get; set; }

        /// <summary>Gets or sets the operational status filter.</summary>
        public OperationalStatus? Status { get; set; }
    }
}
