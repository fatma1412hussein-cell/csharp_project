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
    /// Business layer for Module B (Vehicle Management): validation, the SACCO-type / category rule,
    /// plate uniqueness and the deactivation and reactivation rules.
    /// </summary>
    public class VehicleService
    {
        //=========================================================
        // VEHICLE SERVICE FIELDS
        //=========================================================
        /// <summary>The vehicle data store.</summary>
        private readonly IVehicleRepository _vehicleRepository;

        /// <summary>The SACCO data store, used to check the owning SACCO.</summary>
        private readonly ISaccoRepository _saccoRepository;

        //=========================================================
        // VEHICLE SERVICE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="VehicleService"/> class.
        /// </summary>
        /// <param name="vehicleRepository">The vehicle data store.</param>
        /// <param name="saccoRepository">The SACCO data store.</param>
        public VehicleService(IVehicleRepository vehicleRepository, ISaccoRepository saccoRepository)
        {
            this._vehicleRepository = vehicleRepository ?? throw new ArgumentNullException(nameof(vehicleRepository));
            this._saccoRepository = saccoRepository ?? throw new ArgumentNullException(nameof(saccoRepository));
        }

        //=========================================================
        // VEHICLE SERVICE METHODS
        //=========================================================
        /// <summary>
        /// Finds the vehicles that match the search text and filters.
        /// </summary>
        /// <param name="criteria">The search criteria; empty values mean "All".</param>
        /// <returns>The matching vehicles.</returns>
        public IReadOnlyList<Vehicle> Search(VehicleSearchCriteria criteria)
        {
            return this._vehicleRepository.Search(criteria);
        }

        /// <summary>
        /// Gets a vehicle by its identifier, with its Active crew loaded.
        /// </summary>
        /// <param name="vehicleId">The vehicle's identifier.</param>
        /// <returns>The vehicle.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the vehicle no longer exists.</exception>
        public Vehicle GetById(int vehicleId)
        {
            return this._vehicleRepository.GetById(vehicleId)
                ?? throw new BusinessRuleException("The selected vehicle could not be found. Please refresh the list and try again.");
        }

        /// <summary>
        /// Registers a new vehicle under an existing, Active SACCO.
        /// </summary>
        /// <param name="input">The values entered in the vehicle form.</param>
        /// <returns>The saved vehicle, including its new identifier.</returns>
        /// <exception cref="ValidationException">Thrown when one or more fields are invalid.</exception>
        /// <exception cref="BusinessRuleException">Thrown when a business rule is broken.</exception>
        public Vehicle Register(VehicleInput input)
        {
            Sacco? sacco = input.SaccoId.HasValue ? this._saccoRepository.GetById(input.SaccoId.Value) : null;

            Vehicle vehicle = BuildVehicle(input, 0, OperationalStatus.Active, input.Category,
                sacco?.SaccoId ?? 0, sacco?.SaccoName ?? string.Empty);

            // sacco cannot be null here: BuildVehicle reports "SACCO is required" when the identifier is 0
            Sacco owner = sacco!;

            // New vehicles may only join an Active SACCO
            if (!owner.IsActive)
                throw new BusinessRuleException(
                    $"{owner.SaccoName} is Inactive. Vehicles can only be registered under an Active SACCO.");

            // Ask the SACCO whether it accepts this vehicle category
            if (!owner.IsVehicleCategoryPermitted(vehicle.Category))
                throw new BusinessRuleException(
                    $"{owner.SaccoName} is a {owner.TypeDisplayName} SACCO and may only register {owner.PermittedVehicleDescription}. "
                    + $"A {vehicle.Category.ToDisplayName()} cannot be registered under it.");

            // Plates are compared after normalisation, so "kda123a" and "KDA 123A" are the same plate
            this.EnsurePlateIsFree(vehicle.RegistrationNumber, null);

            int newId = this._vehicleRepository.Add(vehicle);
            return this.GetById(newId);
        }

        /// <summary>
        /// Saves changes to an existing vehicle. The category and SACCO cannot change.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle being edited.</param>
        /// <param name="input">The values entered in the vehicle form.</param>
        /// <returns>The updated vehicle.</returns>
        /// <exception cref="ValidationException">Thrown when one or more fields are invalid.</exception>
        /// <exception cref="BusinessRuleException">Thrown when a business rule is broken.</exception>
        public Vehicle Update(int vehicleId, VehicleInput input)
        {
            Vehicle existing = this.GetById(vehicleId);

            // Category and SACCO are fixed at registration
            if (input.Category.HasValue && input.Category.Value != existing.Category)
                throw new BusinessRuleException("The vehicle category cannot be changed after registration.");
            if (input.SaccoId.HasValue && input.SaccoId.Value != existing.SaccoId)
                throw new BusinessRuleException("A vehicle cannot be moved to another SACCO. Transfers between SACCOs are not supported.");

            Vehicle edited = BuildVehicle(input, existing.VehicleId, existing.Status, existing.Category,
                existing.SaccoId, existing.SaccoName);

            this.EnsurePlateIsFree(edited.RegistrationNumber, existing.VehicleId);

            this._vehicleRepository.Update(edited);
            return this.GetById(vehicleId);
        }

        /// <summary>
        /// Deactivates a vehicle. Blocked while an Active crew member is assigned to it.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle to deactivate.</param>
        /// <returns>The deactivated vehicle.</returns>
        /// <exception cref="BusinessRuleException">Thrown when crew are still assigned or the vehicle is already Inactive.</exception>
        public Vehicle Deactivate(int vehicleId)
        {
            Vehicle vehicle = this.GetById(vehicleId);

            if (vehicle.AssignedCrew.Count > 0)
                throw new BusinessRuleException(
                    $"{vehicle.RegistrationNumber} cannot be deactivated because it still has "
                    + $"{DisplayNames.CountOf(vehicle.AssignedCrew.Count, "active crew member", "active crew members")} assigned "
                    + $"({vehicle.AssignedCrewSummary}). Unassign them first.");

            vehicle.Deactivate();
            this._vehicleRepository.UpdateStatus(vehicleId, vehicle.Status);
            return vehicle;
        }

        /// <summary>
        /// Reactivates an Inactive vehicle. Only allowed while its SACCO is Active.
        /// </summary>
        /// <param name="vehicleId">The identifier of the vehicle to reactivate.</param>
        /// <returns>The reactivated vehicle.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the SACCO is Inactive or the vehicle is already Active.</exception>
        public Vehicle Reactivate(int vehicleId)
        {
            Vehicle vehicle = this.GetById(vehicleId);
            Sacco? sacco = this._saccoRepository.GetById(vehicle.SaccoId);

            if (sacco == null || !sacco.IsActive)
                throw new BusinessRuleException(
                    $"{vehicle.RegistrationNumber} cannot be reactivated because its SACCO, {vehicle.SaccoName}, is Inactive. Reactivate the SACCO first.");

            vehicle.Reactivate();
            this._vehicleRepository.UpdateStatus(vehicleId, vehicle.Status);
            return vehicle;
        }

        /// <summary>
        /// Throws when another vehicle already uses the plate.
        /// </summary>
        /// <param name="registrationNumber">The normalised plate.</param>
        /// <param name="excludeVehicleId">The vehicle being edited, or <c>null</c> when registering.</param>
        /// <exception cref="BusinessRuleException">Thrown when the plate is already used.</exception>
        private void EnsurePlateIsFree(string registrationNumber, int? excludeVehicleId)
        {
            if (this._vehicleRepository.RegistrationNumberExists(registrationNumber, excludeVehicleId))
                throw new BusinessRuleException(
                    $"A vehicle with registration number {registrationNumber} is already registered. Number plates must be unique.");
        }

        /// <summary>
        /// Builds a validated <see cref="Vehicle"/> from the form values, reporting every problem together.
        /// </summary>
        /// <param name="input">The values entered in the form.</param>
        /// <param name="vehicleId">The identifier to give the object (0 for a new vehicle).</param>
        /// <param name="status">The status to give the object.</param>
        /// <param name="category">The vehicle category, or <c>null</c> when none was selected.</param>
        /// <param name="saccoId">The owning SACCO's identifier, or 0 when none was selected.</param>
        /// <param name="saccoName">The owning SACCO's name.</param>
        /// <returns>The valid vehicle object.</returns>
        /// <exception cref="ValidationException">Thrown with every error found.</exception>
        private static Vehicle BuildVehicle(VehicleInput input, int vehicleId, OperationalStatus status,
            VehicleCategory? category, int saccoId, string saccoName)
        {
            List<string> errors = new List<string>();

            if (category == null)
                errors.Add("Vehicle category is required.");
            if (saccoId <= 0)
                errors.Add("SACCO is required.");

            // A blank year is required; a value that is not a number becomes 0 and fails validation
            string yearText = InputValidator.Clean(input.YearOfManufactureText);
            int year;
            if (yearText.Length == 0)
            {
                errors.Add("Year of manufacture is required.");
                year = DateTime.Today.Year;   // stand-in value so the same field is not reported twice
            }
            else if (!int.TryParse(yearText, out year))
            {
                year = 0;
            }

            // Seats are required for a Matatu and not used for a motorcycle
            string seatsText = InputValidator.Clean(input.SeatingCapacityText);
            int? seats = null;
            if (seatsText.Length > 0)
                seats = int.TryParse(seatsText, out int parsedSeats) ? parsedSeats : 0;

            if (category == VehicleCategory.Motorcycle && seats.HasValue)
                errors.Add("Seating capacity is not recorded for motorcycles. Leave it blank.");

            // Without a category the plate format and seat rules cannot be checked, so stop here
            if (category == null)
                throw new ValidationException(errors);

            try
            {
                Vehicle vehicle = VehicleFactory.Create(
                    category.Value,
                    vehicleId,
                    status,
                    input.RegistrationNumber ?? string.Empty,
                    input.Make ?? string.Empty,
                    input.Model ?? string.Empty,
                    year,
                    seats,
                    saccoId,
                    saccoName);

                if (errors.Count == 0)
                    return vehicle;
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
