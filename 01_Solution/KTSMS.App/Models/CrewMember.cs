using System;
using System.Collections.Generic;
using KTSMS.App.Enums;
using KTSMS.App.Exceptions;
using KTSMS.App.Helpers;

namespace KTSMS.App.Models
{
    /// <summary>
    /// Common data and behaviour of every crew member (Driver, Conductor or Rider).
    /// </summary>
    public abstract class CrewMember : RegistryEntity
    {
        //=========================================================
        // CREW MEMBER FIELDS
        //=========================================================
        /// <summary>The crew member's full name.</summary>
        private string _fullName = string.Empty;

        /// <summary>The crew member's national ID number (7 or 8 digits).</summary>
        private string _nationalIdNumber = string.Empty;

        /// <summary>The crew member's telephone number.</summary>
        private string _telephoneNumber = string.Empty;

        //=========================================================
        // CREW MEMBER CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises the data shared by every crew role.
        /// </summary>
        /// <param name="crewId">The database identifier, or 0 for a new crew member.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="fullName">The full name (3 to 100 letters, spaces, hyphens or apostrophes).</param>
        /// <param name="nationalIdNumber">The national ID number (7 or 8 digits).</param>
        /// <param name="telephoneNumber">A Kenyan telephone number.</param>
        /// <param name="saccoId">The identifier of the SACCO that employs the crew member.</param>
        /// <param name="saccoName">The name of that SACCO, for display.</param>
        /// <param name="vehicleId">The identifier of the assigned vehicle, or <c>null</c> when Unassigned.</param>
        /// <param name="vehicleRegistrationNumber">The plate of the assigned vehicle, or <c>null</c> when Unassigned.</param>
        /// <param name="employmentDate">The employment date (not in the future).</param>
        protected CrewMember(int crewId, OperationalStatus status, string fullName, string nationalIdNumber,
            string telephoneNumber, int saccoId, string saccoName, int? vehicleId, string? vehicleRegistrationNumber,
            DateTime employmentDate)
            : base(crewId, status)
        {
            this.FullName = fullName;
            this.NationalIdNumber = nationalIdNumber;
            this.TelephoneNumber = telephoneNumber;
            this.SaccoId = saccoId;
            this.SaccoName = InputValidator.Clean(saccoName);
            this.VehicleId = vehicleId;
            this.VehicleRegistrationNumber = vehicleRegistrationNumber;
            this.EmploymentDate = employmentDate.Date;   // No time component
        }

        //=========================================================
        // CREW MEMBER PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the crew member's database identifier.
        /// </summary>
        public int CrewId => this.Id;

        /// <summary>
        /// Gets the full name. The value is trimmed when it is set.
        /// </summary>
        public string FullName
        {
            get => this._fullName;
            private set => this._fullName = InputValidator.Clean(value);
        }

        /// <summary>
        /// Gets the national ID number.
        /// </summary>
        public string NationalIdNumber
        {
            get => this._nationalIdNumber;
            private set => this._nationalIdNumber = InputValidator.Clean(value);
        }

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        public string TelephoneNumber
        {
            get => this._telephoneNumber;
            private set => this._telephoneNumber = InputValidator.Clean(value);
        }

        /// <summary>
        /// Gets the identifier of the SACCO that employs the crew member. It cannot change after registration.
        /// </summary>
        public int SaccoId { get; private set; }

        /// <summary>
        /// Gets the name of the SACCO that employs the crew member (for display only).
        /// </summary>
        public string SaccoName { get; private set; }

        /// <summary>
        /// Gets the identifier of the assigned vehicle, or <c>null</c> when the crew member is Unassigned.
        /// It can only be changed through <see cref="AssignTo"/>, <see cref="Unassign"/> and <see cref="Deactivate"/>.
        /// </summary>
        public int? VehicleId { get; private set; }

        /// <summary>
        /// Gets the plate of the assigned vehicle, or <c>null</c> when the crew member is Unassigned.
        /// </summary>
        public string? VehicleRegistrationNumber { get; private set; }

        /// <summary>
        /// Gets the employment date.
        /// </summary>
        public DateTime EmploymentDate { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the crew member is currently assigned to a vehicle.
        /// </summary>
        public bool IsAssigned => this.VehicleId.HasValue;

        /// <summary>
        /// Gets the text shown in the Vehicle column: the plate, or "Unassigned".
        /// </summary>
        public string AssignedVehicleDisplay => this.VehicleRegistrationNumber ?? "Unassigned";

        /// <summary>
        /// Gets the role of this crew member. Each derived class returns its own fixed value.
        /// </summary>
        public abstract CrewRole Role { get; }

        /// <summary>
        /// Gets a plain-English description of the vehicles this role may be assigned to, used in messages.
        /// </summary>
        public abstract string PermittedVehicleDescription { get; }

        /// <inheritdoc/>
        public override string DisplayName => $"{this.Role} {this.FullName} (ID {this.NationalIdNumber})";

        //=========================================================
        // CREW MEMBER METHODS
        //=========================================================
        /// <summary>
        /// Determines whether this crew member's role is compatible with the vehicle's category.
        /// The answer depends on the runtime type: a Rider answers differently from a Driver.
        /// </summary>
        /// <param name="vehicle">The vehicle the crew member would be assigned to.</param>
        /// <returns><c>true</c> if the role may work on that category of vehicle; otherwise <c>false</c>.</returns>
        public abstract bool CanBeAssignedTo(Vehicle vehicle);

        /// <summary>
        /// Links the crew member to a vehicle. The business layer checks the assignment rules first.
        /// </summary>
        /// <param name="vehicle">The vehicle to assign the crew member to.</param>
        /// <exception cref="BusinessRuleException">Thrown when the crew member is already assigned or the role is incompatible.</exception>
        public void AssignTo(Vehicle vehicle)
        {
            if (this.IsAssigned)
                throw new BusinessRuleException($"{this.FullName} is already assigned to {this.VehicleRegistrationNumber}. Unassign them first.");

            if (!this.CanBeAssignedTo(vehicle))
                throw new BusinessRuleException($"A {this.Role} cannot be assigned to a {vehicle.Category.ToDisplayName()}.");

            this.VehicleId = vehicle.VehicleId;
            this.VehicleRegistrationNumber = vehicle.RegistrationNumber;
        }

        /// <summary>
        /// Removes the link between the crew member and their vehicle.
        /// </summary>
        /// <exception cref="BusinessRuleException">Thrown when the crew member is not assigned to a vehicle.</exception>
        public void Unassign()
        {
            if (!this.IsAssigned)
                throw new BusinessRuleException($"{this.FullName} is not assigned to a vehicle.");

            this.ClearAssignment();
        }

        /// <summary>
        /// Deactivates the crew member and clears any assignment at the same time,
        /// so an Inactive crew member never keeps a seat on a vehicle.
        /// </summary>
        public override void Deactivate()
        {
            base.Deactivate();
            this.ClearAssignment();
        }

        /// <summary>
        /// Checks every crew member field rule and reports all the errors together.
        /// </summary>
        /// <returns>The list of broken rules; empty when the crew member is valid.</returns>
        public override IReadOnlyList<string> Validate()
        {
            List<string> errors = new List<string>();

            if (this.FullName.Length == 0)
                errors.Add("Full name is required.");
            else if (!InputValidator.IsLengthBetween(this.FullName, 3, 100) || !InputValidator.IsValidPersonName(this.FullName))
                errors.Add("Full name must be 3 to 100 characters and contain only letters, spaces, hyphens and apostrophes.");

            if (this.NationalIdNumber.Length == 0)
                errors.Add("National ID number is required.");
            else if (!InputValidator.IsValidNationalIdNumber(this.NationalIdNumber))
                errors.Add("National ID number must contain 7 or 8 digits only.");

            if (this.TelephoneNumber.Length == 0)
                errors.Add("Telephone number is required.");
            else if (!InputValidator.IsValidKenyanTelephone(this.TelephoneNumber))
                errors.Add("Telephone number must be a Kenyan number such as 0712345678 or +254712345678.");

            if (!InputValidator.IsNotInFuture(this.EmploymentDate))
                errors.Add("Employment date cannot be in the future.");

            if (this.SaccoId <= 0)
                errors.Add("SACCO is required.");

            return errors;
        }

        /// <summary>
        /// Returns the crew member's name and role, for example "Jane Wanjiku - Driver".
        /// </summary>
        /// <returns>The name and role.</returns>
        public override string ToString()
        {
            return $"{this.FullName} - {this.Role}";
        }

        /// <summary>
        /// Sets the crew member back to Unassigned.
        /// </summary>
        private void ClearAssignment()
        {
            this.VehicleId = null;
            this.VehicleRegistrationNumber = null;
        }
    }
}
