using System;
using System.Collections.Generic;
using System.Linq;

namespace KTSMS.App.Helpers
{
    /// <summary>
    /// Holds the 47 counties of Kenya listed in Appendix A of the brief.
    /// </summary>
    public static class KenyanCounties
    {
        //=========================================================
        // KENYAN COUNTIES FIELDS
        //=========================================================
        /// <summary>
        /// The county names exactly as they appear in Appendix A.
        /// </summary>
        private static readonly string[] _counties =
        {
            "Mombasa", "Kwale", "Kilifi", "Tana River", "Lamu", "Taita-Taveta", "Garissa", "Wajir",
            "Mandera", "Marsabit", "Isiolo", "Meru", "Tharaka-Nithi", "Embu", "Kitui", "Machakos",
            "Makueni", "Nyandarua", "Nyeri", "Kirinyaga", "Murang'a", "Kiambu", "Turkana", "West Pokot",
            "Samburu", "Trans Nzoia", "Uasin Gishu", "Elgeyo-Marakwet", "Nandi", "Baringo", "Laikipia",
            "Nakuru", "Narok", "Kajiado", "Kericho", "Bomet", "Kakamega", "Vihiga", "Bungoma", "Busia",
            "Siaya", "Kisumu", "Homa Bay", "Migori", "Kisii", "Nyamira", "Nairobi City"
        };

        //=========================================================
        // KENYAN COUNTIES PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the county names in alphabetical order, ready to fill the County ComboBox.
        /// </summary>
        public static IReadOnlyList<string> All { get; } =
            _counties.OrderBy(county => county, StringComparer.OrdinalIgnoreCase).ToList().AsReadOnly();

        //=========================================================
        // KENYAN COUNTIES METHODS
        //=========================================================
        /// <summary>
        /// Determines whether the supplied name matches one of Kenya's 47 counties.
        /// </summary>
        /// <param name="countyName">The county name entered by the user. Leading and trailing spaces are ignored.</param>
        /// <returns><c>true</c> if the county is recognised (not case-sensitive); otherwise <c>false</c>.</returns>
        public static bool IsKnownCounty(string? countyName)
        {
            if (string.IsNullOrWhiteSpace(countyName))
                return false;

            return _counties.Contains(countyName.Trim(), StringComparer.OrdinalIgnoreCase);
        }
    }
}
