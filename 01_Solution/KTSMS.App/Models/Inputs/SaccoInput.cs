using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models.Inputs
{
    /// <summary>
    /// Carries the values typed into the SACCO form from the window to the <c>SaccoService</c>.
    /// </summary>
    public class SaccoInput
    {
        /// <summary>Gets or sets the SACCO name as typed.</summary>
        public string? SaccoName { get; set; }

        /// <summary>Gets or sets the registration number as typed.</summary>
        public string? RegistrationNumber { get; set; }

        /// <summary>Gets or sets the selected SACCO type, or <c>null</c> when nothing is selected.</summary>
        public SaccoType? SaccoType { get; set; }

        /// <summary>Gets or sets the selected county, or <c>null</c> when nothing is selected.</summary>
        public string? County { get; set; }

        /// <summary>Gets or sets the physical address as typed.</summary>
        public string? PhysicalAddress { get; set; }

        /// <summary>Gets or sets the telephone number as typed.</summary>
        public string? TelephoneNumber { get; set; }

        /// <summary>Gets or sets the selected registration date, or <c>null</c> when no date is picked.</summary>
        public DateTime? RegistrationDate { get; set; }
    }
}
