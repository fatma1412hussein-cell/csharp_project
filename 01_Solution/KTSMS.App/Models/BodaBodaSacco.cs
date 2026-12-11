using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models
{
    /// <summary>
    /// A SACCO that operates boda boda motorcycle taxis. It may only register motorcycles
    /// and employ Riders.
    /// </summary>
    public class BodaBodaSacco : Sacco
    {
        //=========================================================
        // BODA BODA SACCO CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new, unsaved Boda Boda SACCO. New SACCOs are always Active.
        /// </summary>
        /// <param name="saccoName">The SACCO's name.</param>
        /// <param name="registrationNumber">The registration reference.</param>
        /// <param name="county">The county of operation.</param>
        /// <param name="physicalAddress">The physical address.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        /// <param name="registrationDate">The registration date.</param>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public BodaBodaSacco(string saccoName, string registrationNumber, string county,
            string physicalAddress, string telephoneNumber, DateTime registrationDate)
            : this(0, OperationalStatus.Active, saccoName, registrationNumber, county,
                  physicalAddress, telephoneNumber, registrationDate)
        {
        }

        /// <summary>
        /// Initialises a Boda Boda SACCO with every value, including its identifier and status.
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
        public BodaBodaSacco(int saccoId, OperationalStatus status, string saccoName, string registrationNumber,
            string county, string physicalAddress, string telephoneNumber, DateTime registrationDate)
            : base(saccoId, status, saccoName, registrationNumber, county, physicalAddress, telephoneNumber, registrationDate)
        {
            // Every field has now been set, so the whole object can be checked
            this.EnsureValid();
        }

        //=========================================================
        // BODA BODA SACCO PROPERTIES
        //=========================================================
        /// <inheritdoc/>
        public override SaccoType Type => SaccoType.BodaBoda;

        /// <inheritdoc/>
        public override string PermittedVehicleDescription => "Motorcycles";

        /// <inheritdoc/>
        public override string PermittedCrewDescription => "Riders";

        //=========================================================
        // BODA BODA SACCO METHODS
        //=========================================================
        /// <summary>
        /// A Boda Boda SACCO may register only motorcycles.
        /// </summary>
        /// <param name="category">The category of the vehicle being registered.</param>
        /// <returns><c>true</c> only for <see cref="VehicleCategory.Motorcycle"/>.</returns>
        public override bool IsVehicleCategoryPermitted(VehicleCategory category)
        {
            return category == VehicleCategory.Motorcycle;
        }

        /// <summary>
        /// A Boda Boda SACCO may employ only Riders.
        /// </summary>
        /// <param name="role">The role of the crew member being registered.</param>
        /// <returns><c>true</c> only for <see cref="CrewRole.Rider"/>.</returns>
        public override bool IsCrewRolePermitted(CrewRole role)
        {
            return role == CrewRole.Rider;
        }
    }
}
