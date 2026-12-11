using KTSMS.App.Enums;

namespace KTSMS.App.Interfaces
{
    /// <summary>
    /// Contract for records that are soft-deleted (deactivated) instead of being physically deleted.
    /// </summary>
    public interface IDeactivatable
    {
        /// <summary>
        /// Gets the current operational status of the record.
        /// </summary>
        OperationalStatus Status { get; }

        /// <summary>
        /// Gets a value indicating whether the record is currently Active.
        /// </summary>
        bool IsActive { get; }

        /// <summary>
        /// Marks the record as Inactive (soft deletion).
        /// </summary>
        void Deactivate();

        /// <summary>
        /// Marks an Inactive record as Active again.
        /// </summary>
        void Reactivate();
    }
}
