using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models.Factories
{
    /// <summary>
    /// Creates the correct kind of <see cref="Vehicle"/> object for a given <see cref="VehicleCategory"/>.
    /// </summary>
    public static class VehicleFactory
    {
        /// <summary>
        /// Creates a Matatu or a Motorcycle, depending on <paramref name="category"/>.
        /// </summary>
        /// <param name="category">The category of vehicle to create.</param>
        /// <param name="vehicleId">The database identifier, or 0 for a new vehicle.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="registrationNumber">The number plate.</param>
        /// <param name="make">The manufacturer.</param>
        /// <param name="model">The model.</param>
        /// <param name="yearOfManufacture">The year of manufacture.</param>
        /// <param name="seatingCapacity">The seating capacity. Used for Matatus only; a missing value is passed
        /// on as 0 so that the Matatu's own validation reports it as required.</param>
        /// <param name="saccoId">The identifier of the owning SACCO.</param>
        /// <param name="saccoName">The name of the owning SACCO.</param>
        /// <returns>A valid <see cref="Matatu"/> or <see cref="Motorcycle"/>, held as a <see cref="Vehicle"/>.</returns>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public static Vehicle Create(VehicleCategory category, int vehicleId, OperationalStatus status,
            string registrationNumber, string make, string model, int yearOfManufacture, int? seatingCapacity,
            int saccoId, string saccoName)
        {
            switch (category)
            {
                case VehicleCategory.Matatu:
                    return new Matatu(vehicleId, status, registrationNumber, make, model, yearOfManufacture,
                        seatingCapacity ?? 0, saccoId, saccoName);
                case VehicleCategory.Motorcycle:
                    // Motorcycles have no seating capacity
                    return new Motorcycle(vehicleId, status, registrationNumber, make, model, yearOfManufacture,
                        saccoId, saccoName);
                default:
                    throw new ArgumentOutOfRangeException(nameof(category), category, "Unknown vehicle category.");
            }
        }
    }
}
