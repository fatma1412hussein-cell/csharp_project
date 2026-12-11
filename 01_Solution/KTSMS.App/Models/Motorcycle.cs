using System.Collections.Generic;
using System.Text.RegularExpressions;
using KTSMS.App.Enums;

namespace KTSMS.App.Models
{
    /// <summary>
    /// A motorcycle (boda boda). It has no seating capacity and needs a single Rider.
    /// </summary>
    public class Motorcycle : Vehicle
    {
        //=========================================================
        // MOTORCYCLE FIELDS
        //=========================================================
        /// <summary>
        /// Simplified motorcycle plate: KM + two letters + space + three digits + one letter.
        /// </summary>
        private static readonly Regex _platePattern = new Regex(@"^KM[A-Z]{2} \d{3}[A-Z]$");

        /// <summary>
        /// The only role a motorcycle needs to be fully crewed.
        /// </summary>
        private static readonly IReadOnlyList<CrewRole> _requiredRoles = new[] { CrewRole.Rider };

        //=========================================================
        // MOTORCYCLE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new, unsaved motorcycle. New vehicles are always Active.
        /// </summary>
        /// <param name="registrationNumber">The number plate.</param>
        /// <param name="make">The manufacturer.</param>
        /// <param name="model">The model.</param>
        /// <param name="yearOfManufacture">The year of manufacture.</param>
        /// <param name="saccoId">The identifier of the owning SACCO.</param>
        /// <param name="saccoName">The name of the owning SACCO.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public Motorcycle(string registrationNumber, string make, string model, int yearOfManufacture,
            int saccoId, string saccoName)
            : this(0, OperationalStatus.Active, registrationNumber, make, model, yearOfManufacture, saccoId, saccoName)
        {
        }

        /// <summary>
        /// Initialises a motorcycle with every value, including its identifier and status.
        /// Used when a vehicle is loaded from the database or edited.
        /// </summary>
        /// <param name="vehicleId">The database identifier.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="registrationNumber">The number plate.</param>
        /// <param name="make">The manufacturer.</param>
        /// <param name="model">The model.</param>
        /// <param name="yearOfManufacture">The year of manufacture.</param>
        /// <param name="saccoId">The identifier of the owning SACCO.</param>
        /// <param name="saccoName">The name of the owning SACCO.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public Motorcycle(int vehicleId, OperationalStatus status, string registrationNumber, string make,
            string model, int yearOfManufacture, int saccoId, string saccoName)
            : base(vehicleId, status, registrationNumber, make, model, yearOfManufacture, saccoId, saccoName)
        {
            this.EnsureValid();
        }

        //=========================================================
        // MOTORCYCLE PROPERTIES
        //=========================================================
        /// <inheritdoc/>
        public override VehicleCategory Category => VehicleCategory.Motorcycle;

        /// <inheritdoc/>
        public override string PlateFormatExample => "KMDA 123A";

        //=========================================================
        // MOTORCYCLE METHODS
        //=========================================================
        /// <summary>
        /// A motorcycle needs only a Rider.
        /// </summary>
        /// <returns>Rider.</returns>
        public override IReadOnlyList<CrewRole> GetRequiredCrewRoles()
        {
            return _requiredRoles;
        }

        /// <summary>
        /// Checks the plate against the motorcycle format (for example KMDA 123A).
        /// </summary>
        /// <param name="plate">The normalised plate.</param>
        /// <returns><c>true</c> if the plate is a valid motorcycle plate; otherwise <c>false</c>.</returns>
        public override bool IsPlateFormatValid(string plate)
        {
            return _platePattern.IsMatch(plate);
        }
    }
}
