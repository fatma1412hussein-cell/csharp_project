using System;
using System.Collections.Generic;
using System.Linq;
using KTSMS.App.Enums;
using KTSMS.App.Exceptions;
using KTSMS.App.Helpers;
using KTSMS.App.Interfaces;
using KTSMS.App.Models;
using KTSMS.App.Models.Criteria;
using KTSMS.App.Models.Factories;
using KTSMS.App.Models.Inputs;

namespace KTSMS.App.Services
{
    /// <summary>
    /// Business layer for Module C (Crew Management): validation, the role / SACCO-type rule and the
    /// assignment checks.
    /// </summary>
    public class CrewService
    {
        //=========================================================
        // CREW SERVICE FIELDS
        //=========================================================
        /// <summary>The crew data store.</summary>
        private readonly ICrewRepository _crewRepository;

        /// <summary>The SACCO data store, used to check the employing SACCO.</summary>
        private readonly ISaccoRepository _saccoRepository;

        /// <summary>The vehicle data store, used for assignments.</summary>
        private readonly IVehicleRepository _vehicleRepository;

        //=========================================================
        // CREW SERVICE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="CrewService"/> class.
        /// </summary>
        /// <param name="crewRepository">The crew data store.</param>
        /// <param name="saccoRepository">The SACCO data store.</param>
        /// <param name="vehicleRepository">The vehicle data store.</param>
        public CrewService(ICrewRepository crewRepository, ISaccoRepository saccoRepository, IVehicleRepository vehicleRepository)
        {
            this._crewRepository = crewRepository ?? throw new ArgumentNullException(nameof(crewRepository));
            this._saccoRepository = saccoRepository ?? throw new ArgumentNullException(nameof(saccoRepository));
            this._vehicleRepository = vehicleRepository ?? throw new ArgumentNullException(nameof(vehicleRepository));
        }

        //=========================================================
        // CREW SERVICE METHODS
        //=========================================================
        /// <summary>
        /// Finds the crew members that match the search text and filters.
        /// </summary>
        /// <param name="criteria">The search criteria; empty values mean "All".</param>
        /// <returns>The matching crew members.</returns>
        public IReadOnlyList<CrewMember> Search(CrewSearchCriteria criteria)
        {
            return this._crewRepository.Search(criteria);
        }

        /// <summary>
        /// Gets every Active vehicle for the assignment list. The assignment rules are checked when Assign is clicked.
        /// </summary>
        /// <returns>All Active vehicles with their current crew.</returns>
        public IReadOnlyList<Vehicle> GetVehiclesForAssignment()
        {
            return this._vehicleRepository.GetActive();
        }

        /// <summary>
        /// Gets a crew member by identifier.
        /// </summary>
        /// <param name="crewId">The crew member's identifier.</param>
        /// <returns>The crew member.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the crew member no longer exists.</exception>
        public CrewMember GetById(int crewId)
        {
            return this._crewRepository.GetById(crewId)
                ?? throw new BusinessRuleException("The selected crew member could not be found. Please refresh the list and try again.");
        }

        /// <summary>
        /// Registers a new crew member as Active and Unassigned.
        /// </summary>
        /// <param name="input">The values entered in the crew form.</param>
        /// <returns>The saved crew member, including the new identifier.</returns>
        /// <exception cref="ValidationException">Thrown when one or more fields are invalid.</exception>
        /// <exception cref="BusinessRuleException">Thrown when a business rule is broken.</exception>
        public CrewMember Register(CrewInput input)
        {
            Sacco? sacco = input.SaccoId.HasValue ? this._saccoRepository.GetById(input.SaccoId.Value) : null;

            CrewMember member = BuildCrewMember(input, input.Role, 0, OperationalStatus.Active,
                sacco?.SaccoId ?? 0, sacco?.SaccoName ?? string.Empty, null, null);

            // BuildCrewMember reports "SACCO is required" when no SACCO was found, so it is present here
            Sacco employer = sacco!;

            if (!employer.IsActive)
                throw new BusinessRuleException(
                    $"{employer.SaccoName} is Inactive. Crew members can only be registered under an Active SACCO.");

            // The SACCO object decides which roles it may employ (polymorphism)
            EnsureRoleIsPermitted(employer, member.Role);

            // Check before inserting; the UNIQUE constraint is the safety net
            this.EnsureNationalIdIsFree(member.NationalIdNumber, null);

            int newId = this._crewRepository.Add(member);
            return this.GetById(newId);
        }

        /// <summary>
        /// Saves changes to an existing crew member. The role can change only while the crew
        /// member is unassigned, and the new role must be permitted for the SACCO type.
        /// </summary>
        /// <param name="crewId">The identifier of the crew member being edited.</param>
        /// <param name="input">The values entered in the crew form.</param>
        /// <returns>The updated crew member.</returns>
        /// <exception cref="ValidationException">Thrown when one or more fields are invalid.</exception>
        /// <exception cref="BusinessRuleException">Thrown when a business rule is broken.</exception>
        public CrewMember Update(int crewId, CrewInput input)
        {
            CrewMember existing = this.GetById(crewId);

            // A crew member's SACCO is fixed at registration
            if (input.SaccoId.HasValue && input.SaccoId.Value != existing.SaccoId)
                throw new BusinessRuleException("A crew member cannot be moved to another SACCO. Transfers between SACCOs are not supported.");

            CrewRole newRole = input.Role ?? existing.Role;
            if (newRole != existing.Role)
            {
                // The role can only change while the crew member is unassigned
                if (existing.IsAssigned)
                    throw new BusinessRuleException(
                        $"The role of {existing.FullName} cannot be changed while they are assigned to {existing.VehicleRegistrationNumber}. "
                        + "Unassign them first, then change the role.");

                Sacco employer = this._saccoRepository.GetById(existing.SaccoId)
                    ?? throw new BusinessRuleException("The crew member's SACCO could not be found.");
                EnsureRoleIsPermitted(employer, newRole);
            }

            // Rebuild the crew member because a new role means a different class
            CrewMember edited = BuildCrewMember(input, newRole, existing.CrewId, existing.Status,
                existing.SaccoId, existing.SaccoName, existing.VehicleId, existing.VehicleRegistrationNumber);

            this.EnsureNationalIdIsFree(edited.NationalIdNumber, existing.CrewId);

            this._crewRepository.Update(edited);
            return this.GetById(crewId);
        }

        /// <summary>
        /// Assigns a crew member to a vehicle after running every assignment check.
        /// </summary>
        /// <param name="crewId">The identifier of the crew member.</param>
        /// <param name="vehicleId">The identifier of the chosen vehicle, or <c>null</c> when none was chosen.</param>
        /// <returns>The vehicle after the assignment, so its new crew status can be shown.</returns>
        /// <exception cref="BusinessRuleException">Thrown with a specific message when any check fails.</exception>
        public Vehicle Assign(int crewId, int? vehicleId)
        {
            if (vehicleId == null)
                throw new BusinessRuleException("Please select the vehicle to assign the crew member to.");

            CrewMember member = this.GetById(crewId);
            Vehicle vehicle = this._vehicleRepository.GetById(vehicleId.Value)
                ?? throw new BusinessRuleException("The selected vehicle could not be found. Please refresh the list and try again.");

            // Only Active crew can be assigned
            if (!member.IsActive)
                throw new BusinessRuleException(
                    $"{member.FullName} is Inactive and cannot be assigned to a vehicle. Reactivate them first.");

            // Only Active vehicles can receive crew
            if (!vehicle.IsActive)
                throw new BusinessRuleException(
                    $"{vehicle.RegistrationNumber} is Inactive and cannot be given crew members.");

            // A crew member works on one vehicle at a time
            if (member.IsAssigned)
                throw new BusinessRuleException(
                    $"{member.FullName} is already assigned to {member.VehicleRegistrationNumber}. "
                    + "Unassign them first, then assign them to the new vehicle.");

            // Check the role suits the vehicle (each crew class decides for itself)
            if (!member.CanBeAssignedTo(vehicle))
                throw new BusinessRuleException(
                    $"A {member.Role} cannot be assigned to a {vehicle.Category.ToDisplayName()}. "
                    + $"{member.Role}s may only be assigned to {member.PermittedVehicleDescription}.");

            // Crew may only work on vehicles of their own SACCO (transfers are out of scope)
            if (member.SaccoId != vehicle.SaccoId)
                throw new BusinessRuleException(
                    $"{member.FullName} belongs to {member.SaccoName}, but {vehicle.RegistrationNumber} belongs to {vehicle.SaccoName}. "
                    + "Crew members can only be assigned to vehicles of their own SACCO.");

            // Only one active crew member per role on each vehicle
            if (vehicle.HasActiveCrewInRole(member.Role))
                throw new BusinessRuleException(
                    $"{vehicle.RegistrationNumber} already has an active {member.Role} ({vehicle.AssignedCrew[member.Role]}). "
                    + $"A vehicle can have only one active {member.Role}.");

            member.AssignTo(vehicle);
            this._crewRepository.UpdateStatusAndAssignment(member);

            return this._vehicleRepository.GetById(vehicle.VehicleId) ?? vehicle;
        }

        /// <summary>
        /// Removes a crew member from their vehicle.
        /// </summary>
        /// <param name="crewId">The identifier of the crew member.</param>
        /// <returns>The vehicle the crew member was removed from, so its new crew status can be shown.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the crew member is not assigned.</exception>
        public Vehicle Unassign(int crewId)
        {
            CrewMember member = this.GetById(crewId);
            int? previousVehicleId = member.VehicleId;

            member.Unassign();
            this._crewRepository.UpdateStatusAndAssignment(member);

            return this._vehicleRepository.GetById(previousVehicleId!.Value)
                ?? throw new BusinessRuleException("The vehicle could not be found after the crew member was unassigned.");
        }

        /// <summary>
        /// Deactivates a crew member and clears any assignment.
        /// </summary>
        /// <param name="crewId">The identifier of the crew member.</param>
        /// <returns>The deactivated crew member.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the crew member is already Inactive.</exception>
        public CrewMember Deactivate(int crewId)
        {
            CrewMember member = this.GetById(crewId);

            // The overridden Deactivate() in CrewMember also clears the vehicle assignment
            member.Deactivate();
            this._crewRepository.UpdateStatusAndAssignment(member);
            return member;
        }

        /// <summary>
        /// Reactivates an Inactive crew member, who returns as Unassigned.
        /// </summary>
        /// <param name="crewId">The identifier of the crew member.</param>
        /// <returns>The reactivated crew member.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the SACCO is Inactive or the crew member is already Active.</exception>
        public CrewMember Reactivate(int crewId)
        {
            CrewMember member = this.GetById(crewId);
            Sacco? sacco = this._saccoRepository.GetById(member.SaccoId);

            // An Inactive SACCO cannot have Active crew, the same rule as for vehicles
            if (sacco == null || !sacco.IsActive)
                throw new BusinessRuleException(
                    $"{member.FullName} cannot be reactivated because their SACCO, {member.SaccoName}, is Inactive. Reactivate the SACCO first.");

            member.Reactivate();
            this._crewRepository.UpdateStatusAndAssignment(member);
            return member;
        }

        /// <summary>
        /// Throws when the SACCO's type does not allow the crew role.
        /// </summary>
        /// <param name="sacco">The employing SACCO.</param>
        /// <param name="role">The crew role.</param>
        /// <exception cref="BusinessRuleException">Thrown when the role is not permitted.</exception>
        private static void EnsureRoleIsPermitted(Sacco sacco, CrewRole role)
        {
            if (!sacco.IsCrewRolePermitted(role))
                throw new BusinessRuleException(
                    $"A {role} cannot be registered under {sacco.SaccoName}, which is a {sacco.TypeDisplayName} SACCO. "
                    + $"{sacco.TypeDisplayName} SACCOs may only employ {sacco.PermittedCrewDescription}.");
        }

        /// <summary>
        /// Throws when another crew member already uses the national ID number.
        /// </summary>
        /// <param name="nationalIdNumber">The national ID number.</param>
        /// <param name="excludeCrewId">The crew member being edited, or <c>null</c> when registering.</param>
        /// <exception cref="BusinessRuleException">Thrown when the number is already used.</exception>
        private void EnsureNationalIdIsFree(string nationalIdNumber, int? excludeCrewId)
        {
            if (this._crewRepository.NationalIdNumberExists(nationalIdNumber, excludeCrewId))
                throw new BusinessRuleException(
                    $"A crew member with national ID number {nationalIdNumber} is already registered. National ID numbers must be unique.");
        }

        /// <summary>
        /// Builds a validated <see cref="CrewMember"/> from the form values, reporting every problem together.
        /// </summary>
        /// <param name="input">The values entered in the form.</param>
        /// <param name="role">The crew role, or <c>null</c> when none was selected.</param>
        /// <param name="crewId">The identifier to give the object (0 for a new crew member).</param>
        /// <param name="status">The status to give the object.</param>
        /// <param name="saccoId">The employing SACCO's identifier, or 0 when none was selected.</param>
        /// <param name="saccoName">The employing SACCO's name.</param>
        /// <param name="vehicleId">The current vehicle assignment, kept unchanged by an edit.</param>
        /// <param name="vehicleRegistrationNumber">The plate of the current vehicle, if any.</param>
        /// <returns>The valid crew member object.</returns>
        /// <exception cref="ValidationException">Thrown with every error found.</exception>
        private static CrewMember BuildCrewMember(CrewInput input, CrewRole? role, int crewId, OperationalStatus status,
            int saccoId, string saccoName, int? vehicleId, string? vehicleRegistrationNumber)
        {
            List<string> errors = new List<string>();

            if (saccoId <= 0)
                errors.Add("SACCO is required.");
            if (role == null)
                errors.Add("Crew role is required.");
            if (input.EmploymentDate == null)
                errors.Add("Employment date is required.");

            try
            {
                // Build the object anyway so that all field errors are shown together
                CrewMember member = CrewMemberFactory.Create(
                    role ?? CrewRole.Driver,
                    crewId,
                    status,
                    input.FullName ?? string.Empty,
                    input.NationalIdNumber ?? string.Empty,
                    input.TelephoneNumber ?? string.Empty,
                    saccoId,
                    saccoName,
                    vehicleId,
                    vehicleRegistrationNumber,
                    input.EmploymentDate ?? DateTime.Today);

                if (errors.Count == 0)
                    return member;
            }
            catch (ValidationException ex)
            {
                errors.AddRange(ex.Errors);
            }

            // Distinct() stops the same error from being listed twice
            throw new ValidationException(errors.Distinct());
        }
    }
}
