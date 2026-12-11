using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models
{
    /// <summary>
    /// A SACCO that operates Matatus. It may only register Matatu vehicles and
    /// employ Drivers and Conductors.
    /// </summary>
    public class MatatuSacco : Sacco
    {
        //=========================================================
        // MATATU SACCO CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new, unsaved Matatu SACCO. New SACCOs are always Active.
        /// </summary>
        /// <param name="saccoName">The SACCO's name.</param>
        /// <param name="registrationNumber">The registration reference.</param>
        /// <param name="county">The county of operation.</param>
        /// <param name="physicalAddress">The physical address.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        /// <param name="registrationDate">The registration date.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public MatatuSacco(string saccoName, string registrationNumber, string county,
            string physicalAddress, string telephoneNumber, DateTime registrationDate)
            : this(0, OperationalStatus.Active, saccoName, registrationNumber, county,
                  physicalAddress, telephoneNumber, registrationDate)
        {
        }

        /// <summary>
        /// Initialises a Matatu SACCO with every value, including its identifier and status.
        /// Used when a SACCO is loaded from the database or edited.
        /// </summary>
        /// <param name="saccoId">The database identifier.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="saccoName">The SACCO's name.</param>
        /// <param name="registrationNumber">The registration reference.</param>
        /// <param name="county">The county of operation.</param>
        /// <param name="physicalAddress">The physical address.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        /// <param name="registrationDate">The registration date.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public MatatuSacco(int saccoId, OperationalStatus status, string saccoName, string registrationNumber,
            string county, string physicalAddress, string telephoneNumber, DateTime registrationDate)
            : base(saccoId, status, saccoName, registrationNumber, county, physicalAddress, telephoneNumber, registrationDate)
        {
            // Every field has now been set, so the whole object can be checked
            this.EnsureValid();
        }

        //=========================================================
        // MATATU SACCO PROPERTIES
        //=========================================================
        /// <inheritdoc/>
        public override SaccoType Type => SaccoType.Matatu;

        /// <inheritdoc/>
        public override string PermittedVehicleDescription => "Matatu vehicles";

        /// <inheritdoc/>
        public override string PermittedCrewDescription => "Drivers and Conductors";

        //=========================================================
        // MATATU SACCO METHODS
        //=========================================================
        /// <summary>
        /// A Matatu SACCO may register only Matatu vehicles.
        /// </summary>
        /// <param name="category">The category of the vehicle being registered.</param>
        /// <returns><c>true</c> only for <see cref="VehicleCategory.Matatu"/>.</returns>
        public override bool IsVehicleCategoryPermitted(VehicleCategory category)
        {
            return category == VehicleCategory.Matatu;
        }

        /// <summary>
        /// A Matatu SACCO may employ only Drivers and Conductors.
        /// </summary>
        /// <param name="role">The role of the crew member being registered.</param>
        /// <returns><c>true</c> for <see cref="CrewRole.Driver"/> and <see cref="CrewRole.Conductor"/>.</returns>
        public override bool IsCrewRolePermitted(CrewRole role)
        {
            return role == CrewRole.Driver || role == CrewRole.Conductor;
        }
    }
}
