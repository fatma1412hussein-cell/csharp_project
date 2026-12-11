using System;
using System.Collections.Generic;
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
    /// Business layer for Module A (SACCO Management): validation, the uniqueness rule and the
    /// deactivation rule. It depends on <see cref="ISaccoRepository"/> only, never on SQL Server.
    /// </summary>
    public class SaccoService
    {
        //=========================================================
        // SACCO SERVICE FIELDS
        //=========================================================
        /// <summary>
        /// The SACCO data store.
        /// </summary>
        private readonly ISaccoRepository _saccoRepository;

        //=========================================================
        // SACCO SERVICE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SaccoService"/> class.
        /// </summary>
        /// <param name="saccoRepository">The SACCO data store.</param>
        public SaccoService(ISaccoRepository saccoRepository)
        {
            this._saccoRepository = saccoRepository ?? throw new ArgumentNullException(nameof(saccoRepository));
        }

        //=========================================================
        // SACCO SERVICE METHODS
        //=========================================================
        /// <summary>
        /// Finds the SACCOs that match the search text and filters.
        /// </summary>
        /// <param name="criteria">The search criteria; empty values mean "All".</param>
        /// <returns>The matching SACCOs.</returns>
        public IReadOnlyList<Sacco> Search(SaccoSearchCriteria criteria)
        {
            return this._saccoRepository.Search(criteria);
        }

        /// <summary>
        /// Gets every SACCO (Active and Inactive), used to fill the SACCO filters.
        /// </summary>
        /// <returns>All SACCOs ordered by name.</returns>
        public IReadOnlyList<Sacco> GetAll()
        {
            return this._saccoRepository.Search(new SaccoSearchCriteria());
        }

        /// <summary>
        /// Gets the Active SACCOs, the only ones that may receive new vehicles or crew members.
        /// </summary>
        /// <returns>The Active SACCOs ordered by name.</returns>
        public IReadOnlyList<Sacco> GetActive()
        {
            return this._saccoRepository.GetActive();
        }

        /// <summary>
        /// Gets a SACCO by its identifier.
        /// </summary>
        /// <param name="saccoId">The SACCO's identifier.</param>
        /// <returns>The SACCO.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the SACCO no longer exists.</exception>
        public Sacco GetById(int saccoId)
        {
            return this._saccoRepository.GetById(saccoId)
                ?? throw new BusinessRuleException("The selected SACCO could not be found. Please refresh the list and try again.");
        }

        /// <summary>
        /// Registers a new Matatu or Boda Boda SACCO.
        /// </summary>
        /// <param name="input">The values entered in the SACCO form.</param>
        /// <returns>The saved SACCO, including its new identifier.</returns>
        /// <exception cref="ValidationException">Thrown when one or more fields are invalid.</exception>
        /// <exception cref="BusinessRuleException">Thrown when the registration number is already used.</exception>
        public Sacco Register(SaccoInput input)
        {
            Sacco sacco = BuildSacco(input, 0, OperationalStatus.Active, input.SaccoType);

            // Check the registration number is not already used
            this.EnsureRegistrationNumberIsFree(sacco.RegistrationNumber, null);

            int newId = this._saccoRepository.Add(sacco);
            return this.GetById(newId);
        }

        /// <summary>
        /// Saves changes to an existing SACCO. Every field except the identifier and the type may change.
        /// </summary>
        /// <param name="saccoId">The identifier of the SACCO being edited.</param>
        /// <param name="input">The values entered in the SACCO form.</param>
        /// <returns>The updated SACCO.</returns>
        /// <exception cref="ValidationException">Thrown when one or more fields are invalid.</exception>
        /// <exception cref="BusinessRuleException">Thrown when the type is changed or the registration number is already used.</exception>
        public Sacco Update(int saccoId, SaccoInput input)
        {
            Sacco existing = this.GetById(saccoId);

            // The SACCO type is fixed at registration
            if (input.SaccoType.HasValue && input.SaccoType.Value != existing.Type)
                throw new BusinessRuleException("The SACCO type cannot be changed after registration.");

            // Build the edited SACCO as a new validated object with the same ID, type and status
            Sacco edited = BuildSacco(input, existing.SaccoId, existing.Status, existing.Type);

            // Uniqueness is rechecked, ignoring the SACCO being edited
            this.EnsureRegistrationNumberIsFree(edited.RegistrationNumber, existing.SaccoId);

            this._saccoRepository.Update(edited);
            return this.GetById(saccoId);
        }

        /// <summary>
        /// Deactivates a SACCO. The record is kept in the database.
        /// </summary>
        /// <param name="saccoId">The identifier of the SACCO to deactivate.</param>
        /// <returns>The deactivated SACCO.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the SACCO still has Active vehicles or crew, or is already Inactive.</exception>
        public Sacco Deactivate(int saccoId)
        {
            Sacco sacco = this.GetById(saccoId);

            // A SACCO with active vehicles or crew cannot be deactivated
            SaccoDependantCounts counts = this._saccoRepository.CountActiveDependants(saccoId);
            if (counts.HasActiveDependants)
            {
                throw new BusinessRuleException(
                    $"{sacco.SaccoName} cannot be deactivated because it still has "
                    + $"{DisplayNames.CountOf(counts.ActiveVehicles, "active vehicle", "active vehicles")} and "
                    + $"{DisplayNames.CountOf(counts.ActiveCrewMembers, "active crew member", "active crew members")}. "
                    + "Deactivate them first.");
            }

            sacco.Deactivate();
            this._saccoRepository.UpdateStatus(saccoId, sacco.Status);
            return sacco;
        }

        /// <summary>
        /// Reactivates an Inactive SACCO.
        /// </summary>
        /// <param name="saccoId">The identifier of the SACCO to reactivate.</param>
        /// <returns>The reactivated SACCO.</returns>
        /// <exception cref="BusinessRuleException">Thrown when the SACCO is already Active.</exception>
        public Sacco Reactivate(int saccoId)
        {
            Sacco sacco = this.GetById(saccoId);
            sacco.Reactivate();
            this._saccoRepository.UpdateStatus(saccoId, sacco.Status);
            return sacco;
        }

        /// <summary>
        /// Throws when another SACCO already uses the registration number.
        /// </summary>
        /// <param name="registrationNumber">The upper-case registration number.</param>
        /// <param name="excludeSaccoId">The SACCO being edited, or <c>null</c> when registering.</param>
        /// <exception cref="BusinessRuleException">Thrown when the number is already used.</exception>
        private void EnsureRegistrationNumberIsFree(string registrationNumber, int? excludeSaccoId)
        {
            if (this._saccoRepository.RegistrationNumberExists(registrationNumber, excludeSaccoId))
                throw new BusinessRuleException(
                    $"A SACCO with registration number {registrationNumber} already exists. Registration numbers must be unique.");
        }

        /// <summary>
        /// Builds a validated <see cref="Sacco"/> from the form values, reporting every problem together.
        /// </summary>
        /// <param name="input">The values entered in the form.</param>
        /// <param name="saccoId">The identifier to give the object (0 for a new SACCO).</param>
        /// <param name="status">The status to give the object.</param>
        /// <param name="saccoType">The SACCO type, or <c>null</c> when none was selected.</param>
        /// <returns>The valid SACCO object.</returns>
        /// <exception cref="ValidationException">Thrown with every error found.</exception>
        private static Sacco BuildSacco(SaccoInput input, int saccoId, OperationalStatus status, SaccoType? saccoType)
        {
            List<string> errors = new List<string>();

            if (saccoType == null)
                errors.Add("SACCO type is required.");
            if (input.RegistrationDate == null)
                errors.Add("Registration date is required.");

            try
            {
                // Build the object anyway so that all field errors are shown together
                Sacco sacco = SaccoFactory.Create(
                    saccoType ?? SaccoType.Matatu,
                    saccoId,
                    status,
                    input.SaccoName ?? string.Empty,
                    input.RegistrationNumber ?? string.Empty,
                    input.County ?? string.Empty,
                    input.PhysicalAddress ?? string.Empty,
                    input.TelephoneNumber ?? string.Empty,
                    input.RegistrationDate ?? DateTime.Today);

                if (errors.Count == 0)
                    return sacco;
            }
            catch (ValidationException ex)
            {
                errors.AddRange(ex.Errors);
            }

            throw new ValidationException(errors);
        }
    }
}
