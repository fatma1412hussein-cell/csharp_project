using KTSMS.App.Enums;

namespace KTSMS.App.Helpers
{
    /// <summary>
    /// Extension methods that turn the enumeration values into the words shown on screen.
    /// </summary>
    public static class DisplayNames
    {
        /// <summary>
        /// Gets the on-screen name of a SACCO type.
        /// </summary>
        /// <param name="saccoType">The SACCO type.</param>
        /// <returns>"Matatu" or "Boda Boda".</returns>
        public static string ToDisplayName(this SaccoType saccoType)
        {
            return saccoType == SaccoType.BodaBoda ? "Boda Boda" : "Matatu";
        }

        /// <summary>
        /// Gets the on-screen name of a vehicle category.
        /// </summary>
        /// <param name="category">The vehicle category.</param>
        /// <returns>"Matatu" or "Motorcycle".</returns>
        public static string ToDisplayName(this VehicleCategory category)
        {
            return category.ToString();
        }

        /// <summary>
        /// Writes a count with the singular or plural form of a word, for example "1 vehicle" or "3 vehicles".
        /// </summary>
        /// <param name="count">The number of items.</param>
        /// <param name="singular">The word to use when the count is exactly 1.</param>
        /// <param name="plural">The word to use for any other count.</param>
        /// <returns>The count followed by the correct word.</returns>
        public static string CountOf(int count, string singular, string plural)
        {
            return $"{count} {(count == 1 ? singular : plural)}";
        }
    }
}
