using System;
using System.Collections.Generic;
using KTSMS.App.Enums;
using KTSMS.App.Helpers;

namespace KTSMS.App.Models
{
    /// <summary>
    /// Common data and behaviour of every SACCO registered in KTSMS.
    /// </summary>
    public abstract class Sacco : RegistryEntity
    {
        //=========================================================
        // SACCO FIELDS
        //=========================================================
        /// <summary>The SACCO's name.</summary>
        private string _saccoName = string.Empty;

        /// <summary>The SACCO's registration reference, always stored in upper case.</summary>
        private string _registrationNumber = string.Empty;

        /// <summary>The county the SACCO operates in.</summary>
        private string _county = string.Empty;

        /// <summary>The SACCO's physical address.</summary>
        private string _physicalAddress = string.Empty;

        /// <summary>The SACCO's telephone number.</summary>
        private string _telephoneNumber = string.Empty;

        //=========================================================
        // SACCO CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises the data shared by every type of SACCO.
        /// </summary>
        /// <param name="saccoId">The database identifier, or 0 for a new SACCO.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="saccoName">The SACCO's name (3 to 150 characters).</param>
        /// <param name="registrationNumber">The registration reference, for example MAT-0001.</param>
        /// <param name="county">One of Kenya's 47 counties.</param>
        /// <param name="physicalAddress">The physical address (5 to 200 characters).</param>
        /// <param name="telephoneNumber">A Kenyan telephone number.</param>
        /// <param name="registrationDate">The date the SACCO was registered (not in the future).</param>
        protected Sacco(int saccoId, OperationalStatus status, string saccoName, string registrationNumber,
            string county, string physicalAddress, string telephoneNumber, DateTime registrationDate)
            : base(saccoId, status)
        {
            this.SaccoName = saccoName;
            this.RegistrationNumber = registrationNumber;
            this.County = county;
            this.PhysicalAddress = physicalAddress;
            this.TelephoneNumber = telephoneNumber;
            this.RegistrationDate = registrationDate.Date;   // Dates are stored without a time component
        }

        //=========================================================
        // SACCO PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the SACCO's database identifier.
        /// </summary>
        public int SaccoId => this.Id;

        /// <summary>
        /// Gets the SACCO's name. The value is trimmed when it is set.
        /// </summary>
        public string SaccoName
        {
            get => this._saccoName;
            private set => this._saccoName = InputValidator.Clean(value);
        }

        /// <summary>
        /// Gets the registration number. It is trimmed and converted to upper case when it is set,
        /// so "mat-9001" and "MAT-9001" are stored, and compared, as the same value.
        /// </summary>
        public string RegistrationNumber
        {
            get => this._registrationNumber;
            private set => this._registrationNumber = InputValidator.Clean(value).ToUpperInvariant();
        }

        /// <summary>
        /// Gets the county of operation.
        /// </summary>
        public string County
        {
            get => this._county;
            private set => this._county = InputValidator.Clean(value);
        }

        /// <summary>
        /// Gets the physical address.
        /// </summary>
        public string PhysicalAddress
        {
            get => this._physicalAddress;
            private set => this._physicalAddress = InputValidator.Clean(value);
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
        /// Gets the registration date. Only the date part is kept.
        /// </summary>
        public DateTime RegistrationDate { get; private set; }

        /// <summary>
        /// Gets the type of this SACCO. Each derived class returns its own fixed value.
        /// </summary>
        public abstract SaccoType Type { get; }

        /// <summary>
        /// Gets the SACCO type as shown on screen ("Matatu" or "Boda Boda").
        /// </summary>
        public string TypeDisplayName => this.Type.ToDisplayName();

        /// <summary>
        /// Gets a plain-English description of the vehicles this SACCO may register, used in messages.
        /// </summary>
        public abstract string PermittedVehicleDescription { get; }

        /// <summary>
        /// Gets a plain-English description of the crew roles this SACCO may employ, used in messages.
        /// </summary>
        public abstract string PermittedCrewDescription { get; }

        /// <summary>
        /// Gets the total number of vehicles (Active and Inactive) registered under this SACCO.
        /// </summary>
        public int VehicleCount { get; private set; }

        /// <summary>
        /// Gets the total number of crew members (Active and Inactive) employed by this SACCO.
        /// </summary>
        public int CrewCount { get; private set; }

        /// <inheritdoc/>
        public override string DisplayName => $"{this.SaccoName} ({this.RegistrationNumber})";

        //=========================================================
        // SACCO METHODS
        //=========================================================
        /// <summary>
        /// Determines whether this SACCO may register a vehicle of the given category.
        /// </summary>
        /// <param name="category">The category of the vehicle being registered.</param>
        /// <returns><c>true</c> if the category is permitted for this type of SACCO; otherwise <c>false</c>.</returns>
        public abstract bool IsVehicleCategoryPermitted(VehicleCategory category);

        /// <summary>
        /// Determines whether this SACCO may employ a crew member in the given role.
        /// </summary>
        /// <param name="role">The role of the crew member being registered.</param>
        /// <returns><c>true</c> if the role is permitted for this type of SACCO; otherwise <c>false</c>.</returns>
        public abstract bool IsCrewRolePermitted(CrewRole role);

        /// <summary>
        /// Records how many vehicles and crew members the SACCO has. Called by the data access layer
        /// when the counts are loaded with the SACCO.
        /// </summary>
        /// <param name="vehicleCount">The number of vehicles registered under the SACCO.</param>
        /// <param name="crewCount">The number of crew members employed by the SACCO.</param>
        public void SetRecordCounts(int vehicleCount, int crewCount)
        {
            this.VehicleCount = vehicleCount;
            this.CrewCount = crewCount;
        }

        /// <summary>
        /// Checks every SACCO field rule and reports all the errors together.
        /// </summary>
        /// <returns>The list of broken rules; empty when the SACCO is valid.</returns>
        public override IReadOnlyList<string> Validate()
        {
            List<string> errors = new List<string>();

            if (this.SaccoName.Length == 0)
                errors.Add("SACCO name is required.");
            else if (!InputValidator.IsLengthBetween(this.SaccoName, 3, 150))
                errors.Add("SACCO name must be between 3 and 150 characters.");

            if (this.RegistrationNumber.Length == 0)
                errors.Add("Registration number is required.");
            else if (!InputValidator.IsValidSaccoRegistrationNumber(this.RegistrationNumber))
                errors.Add("Registration number must be 5 to 30 characters and contain only capital letters, digits, hyphens or slashes (for example MAT-0001).");

            if (this.County.Length == 0)
                errors.Add("County of operation is required.");
            else if (!KenyanCounties.IsKnownCounty(this.County))
                errors.Add("County of operation must be one of Kenya's 47 counties.");

            if (this.PhysicalAddress.Length == 0)
                errors.Add("Physical address is required.");
            else if (!InputValidator.IsLengthBetween(this.PhysicalAddress, 5, 200))
                errors.Add("Physical address must be between 5 and 200 characters.");

            if (this.TelephoneNumber.Length == 0)
                errors.Add("Telephone number is required.");
            else if (!InputValidator.IsValidKenyanTelephone(this.TelephoneNumber))
                errors.Add("Telephone number must be a Kenyan number such as 0712345678 or +254712345678.");

            if (!InputValidator.IsNotInFuture(this.RegistrationDate))
                errors.Add("Registration date cannot be in the future.");

            return errors;
        }

        /// <summary>
        /// Returns the SACCO's name. ComboBoxes that list SACCOs display this text.
        /// </summary>
        /// <returns>The SACCO's name.</returns>
        public override string ToString()
        {
            return this.SaccoName;
        }
    }
}
