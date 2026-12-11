using System.Collections.Generic;
using KTSMS.App.Enums;
using KTSMS.App.Exceptions;
using KTSMS.App.Interfaces;

namespace KTSMS.App.Models
{
    /// <summary>
    /// Common base for every record held in the KTSMS registry (SACCOs, vehicles and crew members).
    /// </summary>
    public abstract class RegistryEntity : IDeactivatable, IValidatable
    {
        //=========================================================
        // REGISTRY ENTITY CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises the identity and status shared by every registry record.
        /// Only derived classes can call this constructor because the class is abstract.
        /// </summary>
        /// <param name="id">The database identifier, or 0 for a record that has not been saved yet.</param>
        /// <param name="status">The operational status (new records are Active).</param>
        protected RegistryEntity(int id, OperationalStatus status)
        {
            this.Id = id;
            this.Status = status;
        }

        //=========================================================
        // REGISTRY ENTITY PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the database identifier. The setter is private: an identifier never changes once assigned.
        /// </summary>
        protected int Id { get; private set; }

        /// <summary>
        /// Gets the operational status. It can be read by anyone but only changed through
        /// <see cref="Deactivate"/> and <see cref="Reactivate"/>, so the rules in those methods cannot be bypassed.
        /// </summary>
        public OperationalStatus Status { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the record is currently Active.
        /// </summary>
        public bool IsActive => this.Status == OperationalStatus.Active;

        /// <summary>
        /// Gets a short description of the record used in confirmation prompts and messages,
        /// for example "Metro Shuttle Matatu SACCO (MAT-9001)".
        /// </summary>
        public abstract string DisplayName { get; }

        //=========================================================
        // REGISTRY ENTITY METHODS
        //=========================================================
        /// <summary>
        /// Marks the record as Inactive (soft deletion). The row stays in the database.
        /// </summary>
        /// <exception cref="BusinessRuleException">Thrown when the record is already Inactive.</exception>
        public virtual void Deactivate()
        {
            if (!this.IsActive)
                throw new BusinessRuleException($"{this.DisplayName} is already Inactive.");

            this.Status = OperationalStatus.Inactive;
        }

        /// <summary>
        /// Marks an Inactive record as Active again.
        /// </summary>
        /// <exception cref="BusinessRuleException">Thrown when the record is already Active.</exception>
        public virtual void Reactivate()
        {
            if (this.IsActive)
                throw new BusinessRuleException($"{this.DisplayName} is already Active.");

            this.Status = OperationalStatus.Active;
        }

        /// <summary>
        /// Checks the record's data against its field rules.
        /// </summary>
        /// <returns>Every error found; an empty list when the record is valid.</returns>
        public abstract IReadOnlyList<string> Validate();

        /// <summary>
        /// Throws a <see cref="ValidationException"/> listing every broken rule if the record is invalid.
        /// </summary>
        /// <exception cref="ValidationException">Thrown when one or more rules are broken.</exception>
        protected void EnsureValid()
        {
            IReadOnlyList<string> errors = this.Validate();
            if (errors.Count > 0)
                throw new ValidationException(errors);
        }
    }
}
