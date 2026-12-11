using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models
{
    /// <summary>
    /// A Driver drives a Matatu. Drivers are employed by Matatu SACCOs only.
    /// </summary>
    public class Driver : CrewMember
    {
        //=========================================================
        // DRIVER CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new, unsaved Driver. New crew members are Active and Unassigned.
        /// </summary>
        /// <param name="fullName">The full name.</param>
        /// <param name="nationalIdNumber">The national ID number.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        /// <param name="saccoId">The identifier of the employing SACCO.</param>
        /// <param name="saccoName">The name of the employing SACCO.</param>
        /// <param name="employmentDate">The employment date.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public Driver(string fullName, string nationalIdNumber, string telephoneNumber, int saccoId,
            string saccoName, DateTime employmentDate)
            : this(0, OperationalStatus.Active, fullName, nationalIdNumber, telephoneNumber, saccoId, saccoName,
                  null, null, employmentDate)
        {
        }

        /// <summary>
        /// Initialises a Driver with every value, including identifier, status and assignment.
        /// Used when a crew member is loaded from the database or edited.
        /// </summary>
        /// <param name="crewId">The database identifier.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="fullName">The full name.</param>
        /// <param name="nationalIdNumber">The national ID number.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        /// <param name="saccoId">The identifier of the employing SACCO.</param>
        /// <param name="saccoName">The name of the employing SACCO.</param>
        /// <param name="vehicleId">The identifier of the assigned vehicle, or <c>null</c>.</param>
        /// <param name="vehicleRegistrationNumber">The plate of the assigned vehicle, or <c>null</c>.</param>
        /// <param name="employmentDate">The employment date.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public Driver(int crewId, OperationalStatus status, string fullName, string nationalIdNumber,
            string telephoneNumber, int saccoId, string saccoName, int? vehicleId, string? vehicleRegistrationNumber,
            DateTime employmentDate)
            : base(crewId, status, fullName, nationalIdNumber, telephoneNumber, saccoId, saccoName,
                  vehicleId, vehicleRegistrationNumber, employmentDate)
        {
            this.EnsureValid();
        }

        //=========================================================
        // DRIVER PROPERTIES
        //=========================================================
        /// <inheritdoc/>
        public override CrewRole Role => CrewRole.Driver;

        /// <inheritdoc/>
        public override string PermittedVehicleDescription => "Matatus";

        //=========================================================
        // DRIVER METHODS
        //=========================================================
        /// <summary>
        /// A Driver may only be assigned to a Matatu.
        /// </summary>
        /// <param name="vehicle">The vehicle the driver would be assigned to.</param>
        /// <returns><c>true</c> only when the vehicle is a Matatu.</returns>
        public override bool CanBeAssignedTo(Vehicle vehicle)
        {
            return vehicle.Category == VehicleCategory.Matatu;
        }
    }
}
