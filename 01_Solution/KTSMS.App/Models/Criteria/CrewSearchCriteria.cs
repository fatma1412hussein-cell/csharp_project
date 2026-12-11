using KTSMS.App.Enums;

namespace KTSMS.App.Models.Criteria
{
    /// <summary>
    /// The search text and filters chosen on the crew screen.
    /// A <c>null</c> or empty value means "All" for that criterion.
    /// </summary>
    public class CrewSearchCriteria
    {
        /// <summary>Gets or sets text to find anywhere in the full name or national ID number.</summary>
        public string? SearchText { get; set; }

        /// <summary>Gets or sets the crew role filter.</summary>
        public CrewRole? Role { get; set; }

        /// <summary>Gets or sets the SACCO filter.</summary>
        public int? SaccoId { get; set; }

        /// <summary>Gets or sets the operational status filter.</summary>
        public OperationalStatus? Status { get; set; }

        /// <summary>Gets or sets the assignment filter: <c>true</c> for assigned, <c>false</c> for unassigned.</summary>
        public bool? IsAssigned { get; set; }
    }
}
