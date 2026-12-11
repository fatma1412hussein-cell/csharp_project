using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models.Inputs
{
    /// <summary>
    /// Carries the values typed into the crew form from the window to the <c>CrewService</c>.
    /// </summary>
    public class CrewInput
    {
        /// <summary>Gets or sets the identifier of the selected SACCO, or <c>null</c> when nothing is selected.</summary>
        public int? SaccoId { get; set; }

        /// <summary>Gets or sets the selected crew role, or <c>null</c> when nothing is selected.</summary>
        public CrewRole? Role { get; set; }

        /// <summary>Gets or sets the full name as typed.</summary>
        public string? FullName { get; set; }

        /// <summary>Gets or sets the national ID number as typed.</summary>
        public string? NationalIdNumber { get; set; }

        /// <summary>Gets or sets the telephone number as typed.</summary>
        public string? TelephoneNumber { get; set; }

        /// <summary>Gets or sets the selected employment date, or <c>null</c> when no date is picked.</summary>
        public DateTime? EmploymentDate { get; set; }
    }
}
