using System;
using KTSMS.App.Enums;

namespace KTSMS.App.Models.Factories
{
    /// <summary>
    /// Creates the correct kind of <see cref="Sacco"/> object for a given <see cref="SaccoType"/>.
    /// </summary>
    public static class SaccoFactory
    {
        /// <summary>
        /// Creates a Matatu SACCO or a Boda Boda SACCO, depending on <paramref name="type"/>.
        /// </summary>
        /// <param name="type">The type of SACCO to create.</param>
        /// <param name="saccoId">The database identifier, or 0 for a new SACCO.</param>
        /// <param name="status">The operational status.</param>
        /// <param name="saccoName">The SACCO's name.</param>
        /// <param name="registrationNumber">The registration reference.</param>
        /// <param name="county">The county of operation.</param>
        /// <param name="physicalAddress">The physical address.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        /// <param name="registrationDate">The registration date.</param>
        /// <returns>A valid <see cref="MatatuSacco"/> or <see cref="BodaBodaSacco"/>, held as a <see cref="Sacco"/>.</returns>
        /// <exception cref="Exceptions.ValidationException">Thrown when any field breaks a rule.</exception>
        public static Sacco Create(SaccoType type, int saccoId, OperationalStatus status, string saccoName,
            string registrationNumber, string county, string physicalAddress, string telephoneNumber,
            DateTime registrationDate)
        {
            switch (type)
            {
                case SaccoType.Matatu:
                    return new MatatuSacco(saccoId, status, saccoName, registrationNumber, county,
                        physicalAddress, telephoneNumber, registrationDate);
                case SaccoType.BodaBoda:
                    return new BodaBodaSacco(saccoId, status, saccoName, registrationNumber, county,
                        physicalAddress, telephoneNumber, registrationDate);
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown SACCO type.");
            }
        }
    }
}
