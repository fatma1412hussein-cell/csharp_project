using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models.Factories
{
    /// <summary>
    /// Creates the correct kind of <see cref="CrewMember"/> object for a given <see cref="CrewRole"/>.
    /// </summary>
    public static class CrewMemberFactory
    {
        /// <summary>
        /// Creates a Driver, Conductor or Rider, depending on <paramref name="role"/>.
        /// </summary>
        /// <param name="role">The role of the crew member to create.</param>
        /// <param name="crewId">The database identifier, or 0 for a new crew member.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="fullName">The full name.</param>
        /// <param name="nationalIdNumber">The national ID number.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        /// <param name="saccoId">The identifier of the employing SACCO.</param>
        /// <param name="saccoName">The name of the employing SACCO.</param>
        /// <param name="vehicleId">The identifier of the assigned vehicle, or <c>null</c> when Unassigned.</param>
        /// <param name="vehicleRegistrationNumber">The plate of the assigned vehicle, or <c>null</c> when Unassigned.</param>
        /// <param name="employmentDate">The employment date.</param>
        /// <returns>A valid <see cref="Driver"/>, <see cref="Conductor"/> or <see cref="Rider"/>, held as a <see cref="CrewMember"/>.</returns>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public static CrewMember Create(CrewRole role, int crewId, OperationalStatus status, string fullName,
            string nationalIdNumber, string telephoneNumber, int saccoId, string saccoName, int? vehicleId,
            string? vehicleRegistrationNumber, DateTime employmentDate)
        {
            switch (role)
            {
                case CrewRole.Driver:
                    return new Driver(crewId, status, fullName, nationalIdNumber, telephoneNumber, saccoId, saccoName,
                        vehicleId, vehicleRegistrationNumber, employmentDate);
                case CrewRole.Conductor:
                    return new Conductor(crewId, status, fullName, nationalIdNumber, telephoneNumber, saccoId, saccoName,
                        vehicleId, vehicleRegistrationNumber, employmentDate);
                case CrewRole.Rider:
                    return new Rider(crewId, status, fullName, nationalIdNumber, telephoneNumber, saccoId, saccoName,
                        vehicleId, vehicleRegistrationNumber, employmentDate);
                default:
                    throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown crew role.");
            }
        }
    }
}
