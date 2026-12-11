using KTSMS.App.Enums;

namespace KTSMS.App.Models.Inputs
{
    /// <summary>
    /// Carries the values typed into the vehicle form from the window to the <c>VehicleService</c>.
    /// </summary>
    public class VehicleInput
    {
        /// <summary>Gets or sets the identifier of the selected SACCO, or <c>null</c> when nothing is selected.</summary>
        public int? SaccoId { get; set; }

        /// <summary>Gets or sets the selected vehicle category, or <c>null</c> when nothing is selected.</summary>
        public VehicleCategory? Category { get; set; }

        /// <summary>Gets or sets the number plate as typed.</summary>
        public string? RegistrationNumber { get; set; }

        /// <summary>Gets or sets the make as typed.</summary>
        public string? Make { get; set; }

        /// <summary>Gets or sets the model as typed.</summary>
        public string? Model { get; set; }

        /// <summary>Gets or sets the year of manufacture as typed.</summary>
        public string? YearOfManufactureText { get; set; }

        /// <summary>Gets or sets the seating capacity as typed (blank for motorcycles).</summary>
        public string? SeatingCapacityText { get; set; }
    }
}
