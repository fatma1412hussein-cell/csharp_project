using KTSMS.App.Enums;

namespace KTSMS.App.Models.Criteria
{
    /// <summary>
    /// The search text and filters chosen on the SACCO screen.
    /// A <c>null</c> or empty value means "All" for that criterion.
    /// </summary>
    public class SaccoSearchCriteria
    {
        /// <summary>Gets or sets text to find anywhere in the SACCO name or registration number.</summary>
        public string? SearchText { get; set; }

        /// <summary>Gets or sets the SACCO type filter.</summary>
        public SaccoType? SaccoType { get; set; }

        /// <summary>Gets or sets the operational status filter.</summary>
        public OperationalStatus? Status { get; set; }

        /// <summary>Gets or sets the county filter.</summary>
        public string? County { get; set; }
    }
}
