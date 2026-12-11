using System.Collections.Generic;
using System.Text.RegularExpressions;
using KTSMS.App.Enums;

namespace KTSMS.App.Models
{
    /// <summary>
    /// A Matatu: a public service vehicle that carries passengers. It adds a seating capacity
    /// to the data inherited from <see cref="Vehicle"/> and needs a Driver and a Conductor.
    /// </summary>
    public class Matatu : Vehicle
    {
        //=========================================================
        // MATATU FIELDS
        //=========================================================
        /// <summary>
        /// Simplified Matatu plate: K + two letters + space + three digits + one letter.
        /// </summary>
        private static readonly Regex _platePattern = new Regex(@"^K[A-Z]{2} \d{3}[A-Z]$");

        /// <summary>
        /// The roles a Matatu needs to be fully crewed.
        /// </summary>
        private static readonly IReadOnlyList<CrewRole> _requiredRoles = new[] { CrewRole.Driver, CrewRole.Conductor };

        /// <summary>
        /// The number of passenger seats. Seating capacity is a Matatu-only value, which is
        /// why it lives here and not in <see cref="Vehicle"/>.
        /// </summary>
        private readonly int _seatingCapacity;

        //=========================================================
        // MATATU CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new, unsaved Matatu. New vehicles are always Active.
        /// </summary>
        /// <param name="registrationNumber">The number plate.</param>
        /// <param name="make">The manufacturer.</param>
        /// <param name="model">The model.</param>
        /// <param name="yearOfManufacture">The year of manufacture.</param>
        /// <param name="seatingCapacity">The number of seats (14 to 60).</param>
        /// <param name="saccoId">The identifier of the owning SACCO.</param>
        /// <param name="saccoName">The name of the owning SACCO.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public Matatu(string registrationNumber, string make, string model, int yearOfManufacture,
            int seatingCapacity, int saccoId, string saccoName)
            : this(0, OperationalStatus.Active, registrationNumber, make, model, yearOfManufacture,
                  seatingCapacity, saccoId, saccoName)
        {
        }

        /// <summary>
        /// Initialises a Matatu with every value, including its identifier and status.
        /// Used when a vehicle is loaded from the database or edited.
        /// </summary>
        /// <param name="vehicleId">The database identifier.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="registrationNumber">The number plate.</param>
        /// <param name="make">The manufacturer.</param>
        /// <param name="model">The model.</param>
        /// <param name="yearOfManufacture">The year of manufacture.</param>
        /// <param name="seatingCapacity">The number of seats (14 to 60).</param>
        /// <param name="saccoId">The identifier of the owning SACCO.</param>
        /// <param name="saccoName">The name of the owning SACCO.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public Matatu(int vehicleId, OperationalStatus status, string registrationNumber, string make, string model,
            int yearOfManufacture, int seatingCapacity, int saccoId, string saccoName)
            : base(vehicleId, status, registrationNumber, make, model, yearOfManufacture, saccoId, saccoName)
        {
            this._seatingCapacity = seatingCapacity;

            // The seats are set only after the base constructor has run, so validation must happen here
            this.EnsureValid();
        }

        //=========================================================
        // MATATU PROPERTIES
        //=========================================================
        /// <inheritdoc/>
        public override VehicleCategory Category => VehicleCategory.Matatu;

        /// <summary>
        /// Gets the number of passenger seats (always present for a Matatu).
        /// </summary>
        public override int? SeatingCapacity => this._seatingCapacity;

        /// <inheritdoc/>
        public override string PlateFormatExample => "KDA 123A";

        //=========================================================
        // MATATU METHODS
        //=========================================================
        /// <summary>
        /// A Matatu needs a Driver and a Conductor.
        /// </summary>
        /// <returns>Driver and Conductor.</returns>
        public override IReadOnlyList<CrewRole> GetRequiredCrewRoles()
        {
            return _requiredRoles;
        }

        /// <summary>
        /// Checks the plate against the Matatu format (for example KDA 123A).
        /// </summary>
        /// <param name="plate">The normalised plate.</param>
        /// <returns><c>true</c> if the plate is a valid Matatu plate; otherwise <c>false</c>.</returns>
        public override bool IsPlateFormatValid(string plate)
        {
            return _platePattern.IsMatch(plate);
        }

        /// <summary>
        /// Adds the Matatu-only seating rule to the rules shared by every vehicle.
        /// </summary>
        /// <returns>The list of broken rules; empty when the Matatu is valid.</returns>
        public override IReadOnlyList<string> Validate()
        {
            List<string> errors = new List<string>(base.Validate());

            if (this._seatingCapacity < 14 || this._seatingCapacity > 60)
                errors.Add("Seating capacity is required for a Matatu and must be a whole number from 14 to 60.");

            return errors;
        }
    }
}
