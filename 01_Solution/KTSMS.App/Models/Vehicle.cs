using System;
using System.Collections.Generic;
using System.Linq;
using KTSMS.App.Enums;
using KTSMS.App.Helpers;

namespace KTSMS.App.Models
{
    /// <summary>
    /// Common data and behaviour of every vehicle registered in KTSMS.
    /// </summary>
    public abstract class Vehicle : RegistryEntity
    {
        //=========================================================
        // VEHICLE FIELDS
        //=========================================================
        /// <summary>The number plate, always stored in the normalised form (for example "KDA 123A").</summary>
        private string _registrationNumber = string.Empty;

        /// <summary>The manufacturer, for example Nissan.</summary>
        private string _make = string.Empty;

        /// <summary>The model, for example Urvan.</summary>
        private string _model = string.Empty;

        /// <summary>
        /// The names of the Active crew members assigned to this vehicle, keyed by their role.
        /// A dictionary is used because a vehicle can hold at most one active crew member per role.
        /// </summary>
        private readonly Dictionary<CrewRole, string> _assignedCrew = new Dictionary<CrewRole, string>();

        //=========================================================
        // VEHICLE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises the data shared by every category of vehicle.
        /// </summary>
        /// <param name="vehicleId">The database identifier, or 0 for a new vehicle.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="registrationNumber">The number plate in any form; it is normalised here.</param>
        /// <param name="make">The manufacturer (2 to 50 characters).</param>
        /// <param name="model">The model (2 to 50 characters).</param>
        /// <param name="yearOfManufacture">The year of manufacture (1990 to the current year).</param>
        /// <param name="saccoId">The identifier of the SACCO the vehicle belongs to.</param>
        /// <param name="saccoName">The name of that SACCO, for display.</param>
        protected Vehicle(int vehicleId, OperationalStatus status, string registrationNumber, string make,
            string model, int yearOfManufacture, int saccoId, string saccoName)
            : base(vehicleId, status)
        {
            this.RegistrationNumber = registrationNumber;
            this.Make = make;
            this.Model = model;
            this.YearOfManufacture = yearOfManufacture;
            this.SaccoId = saccoId;
            this.SaccoName = InputValidator.Clean(saccoName);
        }

        //=========================================================
        // VEHICLE PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the vehicle's database identifier.
        /// </summary>
        public int VehicleId => this.Id;

        /// <summary>
        /// Gets the number plate, stored in upper case with one space between the letters and digits (for example "KDA 123A").
        /// </summary>
        public string RegistrationNumber
        {
            get => this._registrationNumber;
            private set => this._registrationNumber = InputValidator.NormalisePlate(value);
        }

        /// <summary>
        /// Gets the manufacturer.
        /// </summary>
        public string Make
        {
            get => this._make;
            private set => this._make = InputValidator.Clean(value);
        }

        /// <summary>
        /// Gets the model.
        /// </summary>
        public string Model
        {
            get => this._model;
            private set => this._model = InputValidator.Clean(value);
        }

        /// <summary>
        /// Gets the year of manufacture.
        /// </summary>
        public int YearOfManufacture { get; private set; }

        /// <summary>
        /// Gets the identifier of the SACCO the vehicle belongs to. It cannot change after registration.
        /// </summary>
        public int SaccoId { get; private set; }

        /// <summary>
        /// Gets the name of the SACCO the vehicle belongs to (for display only).
        /// </summary>
        public string SaccoName { get; private set; }

        /// <summary>
        /// Gets the category of this vehicle. Each derived class returns its own fixed value.
        /// </summary>
        public abstract VehicleCategory Category { get; }

        /// <summary>
        /// Gets the seating capacity. Vehicles have none by default; <see cref="Matatu"/> overrides this.
        /// </summary>
        public virtual int? SeatingCapacity => null;

        /// <summary>
        /// Gets an example of a correctly formatted plate for this category, used in error messages.
        /// </summary>
        public abstract string PlateFormatExample { get; }

        /// <summary>
        /// Gets the Active crew assigned to the vehicle as a read-only view, keyed by role.
        /// Callers can read the crew but cannot add or remove anyone directly.
        /// </summary>
        public IReadOnlyDictionary<CrewRole, string> AssignedCrew => this._assignedCrew;

        /// <summary>
        /// Gets the informational crew status: "Complete", or "Incomplete (missing: ...)".
        /// </summary>
        public string CrewStatus
        {
            get
            {
                IReadOnlyList<CrewRole> missingRoles = this.GetMissingCrewRoles();
                return missingRoles.Count == 0
                    ? "Complete"
                    : $"Incomplete (missing: {string.Join(", ", missingRoles)})";
            }
        }

        /// <summary>
        /// Gets the names of the assigned crew on one line, for example "Driver: Jane Doe; Conductor: John Doe".
        /// </summary>
        public string AssignedCrewSummary
        {
            get
            {
                if (this._assignedCrew.Count == 0)
                    return "No crew assigned";

                return string.Join("; ", this._assignedCrew
                    .OrderBy(entry => entry.Key)
                    .Select(entry => $"{entry.Key}: {entry.Value}"));
            }
        }

        /// <inheritdoc/>
        public override string DisplayName => $"{this.Category.ToDisplayName()} {this.RegistrationNumber}";

        //=========================================================
        // VEHICLE METHODS
        //=========================================================
        /// <summary>
        /// Gets the crew roles this category of vehicle needs to be fully crewed.
        /// </summary>
        /// <returns>Driver and Conductor for a Matatu; Rider for a motorcycle.</returns>
        public abstract IReadOnlyList<CrewRole> GetRequiredCrewRoles();

        /// <summary>
        /// Determines whether a normalised plate matches the simplified format for this category.
        /// </summary>
        /// <param name="plate">The normalised plate, for example "KDA 123A".</param>
        /// <returns><c>true</c> if the plate matches the format; otherwise <c>false</c>.</returns>
        public abstract bool IsPlateFormatValid(string plate);

        /// <summary>
        /// Records an Active crew member who is assigned to this vehicle. Called by the data access
        /// layer when the vehicle is loaded together with its crew.
        /// </summary>
        /// <param name="role">The crew member's role.</param>
        /// <param name="fullName">The crew member's full name.</param>
        public void RecordAssignedCrew(CrewRole role, string fullName)
        {
            this._assignedCrew[role] = fullName;
        }

        /// <summary>
        /// Determines whether the vehicle already has an Active crew member in the given role.
        /// </summary>
        /// <param name="role">The role to look for.</param>
        /// <returns><c>true</c> if the role is already taken on this vehicle; otherwise <c>false</c>.</returns>
        public bool HasActiveCrewInRole(CrewRole role)
        {
            return this._assignedCrew.ContainsKey(role);
        }

        /// <summary>
        /// Works out which required roles have nobody assigned. The required roles come from the
        /// vehicle itself through <see cref="GetRequiredCrewRoles"/>, so this method works for any category.
        /// </summary>
        /// <returns>The roles still missing; empty when the crew is complete.</returns>
        public IReadOnlyList<CrewRole> GetMissingCrewRoles()
        {
            return this.GetRequiredCrewRoles()
                .Where(role => !this._assignedCrew.ContainsKey(role))
                .ToList();
        }

        /// <summary>
        /// Checks the field rules shared by every vehicle.
        /// Derived classes add their own rules by overriding this method and calling the base version.
        /// </summary>
        /// <returns>The list of broken rules; empty when the vehicle is valid.</returns>
        public override IReadOnlyList<string> Validate()
        {
            List<string> errors = new List<string>();

            if (this.RegistrationNumber.Length == 0)
                errors.Add("Registration number (plate) is required.");
            else if (!this.IsPlateFormatValid(this.RegistrationNumber))
                errors.Add($"Registration number (plate) must be in the {this.Category.ToDisplayName()} format, for example {this.PlateFormatExample}.");

            if (this.Make.Length == 0)
                errors.Add("Make is required.");
            else if (!InputValidator.IsLengthBetween(this.Make, 2, 50))
                errors.Add("Make must be between 2 and 50 characters.");

            if (this.Model.Length == 0)
                errors.Add("Model is required.");
            else if (!InputValidator.IsLengthBetween(this.Model, 2, 50))
                errors.Add("Model must be between 2 and 50 characters.");

            int currentYear = DateTime.Today.Year;
            if (this.YearOfManufacture < 1990 || this.YearOfManufacture > currentYear)
                errors.Add($"Year of manufacture must be a whole number from 1990 to {currentYear}.");

            if (this.SaccoId <= 0)
                errors.Add("SACCO is required.");

            return errors;
        }

        /// <summary>
        /// Returns the plate, category and SACCO name. The vehicle selector used for crew
        /// assignment displays this text.
        /// </summary>
        /// <returns>For example "KDA 123A - Matatu - Metro Shuttle Matatu SACCO".</returns>
        public override string ToString()
        {
            return $"{this.RegistrationNumber} - {this.Category.ToDisplayName()} - {this.SaccoName}";
        }
    }
}
