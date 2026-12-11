using System;
using System.Text.RegularExpressions;

namespace KTSMS.App.Helpers
{
    /// <summary>
    /// Reusable checks and normalisers for the text formats used in KTSMS
    /// (telephone numbers, national ID numbers, registration numbers, names and number plates).
    /// </summary>
    public static class InputValidator
    {
        //=========================================================
        // INPUT VALIDATOR FIELDS
        //=========================================================
        /// <summary>
        /// Kenyan mobile or landline number: 07/01 followed by 8 digits (10 digits in total),
        /// or +2547/+2541 followed by 8 digits (13 characters in total).
        /// </summary>
        private static readonly Regex _telephonePattern = new Regex(@"^(0[17]\d{8}|\+254[17]\d{8})$");

        /// <summary>
        /// A Kenyan national ID number: 7 or 8 digits and nothing else.
        /// </summary>
        private static readonly Regex _nationalIdPattern = new Regex(@"^\d{7,8}$");

        /// <summary>
        /// SACCO registration number: capital letters, digits, hyphen or slash only (5 to 30 characters).
        /// </summary>
        private static readonly Regex _saccoRegistrationPattern = new Regex(@"^[A-Z0-9/\-]{5,30}$");

        /// <summary>
        /// A person's name: letters, spaces, hyphens and apostrophes only.
        /// \p{L} accepts any letter, so names with accents are not rejected.
        /// </summary>
        private static readonly Regex _personNamePattern = new Regex(@"^[\p{L} '\-]+$");

        /// <summary>
        /// Splits a plate typed without spaces into its leading letters and the rest (for example KDA + 123A).
        /// </summary>
        private static readonly Regex _plateSplitPattern = new Regex(@"^([A-Z]+)(\d.*)$");

        //=========================================================
        // INPUT VALIDATOR METHODS
        //=========================================================
        /// <summary>
        /// Trims the leading and trailing spaces from text entered by the user.
        /// </summary>
        /// <param name="value">The raw text, which may be <c>null</c>.</param>
        /// <returns>The trimmed text, or an empty string when <paramref name="value"/> is <c>null</c>.</returns>
        public static string Clean(string? value)
        {
            return value?.Trim() ?? string.Empty;
        }

        /// <summary>
        /// Determines whether the length of the text is within the allowed range.
        /// </summary>
        /// <param name="value">The (already trimmed) text to check.</param>
        /// <param name="minimum">The smallest number of characters allowed.</param>
        /// <param name="maximum">The largest number of characters allowed.</param>
        /// <returns><c>true</c> if the length is between <paramref name="minimum"/> and <paramref name="maximum"/> inclusive.</returns>
        public static bool IsLengthBetween(string value, int minimum, int maximum)
        {
            return value.Length >= minimum && value.Length <= maximum;
        }

        /// <summary>
        /// Determines whether a telephone number is in one of the accepted Kenyan formats.
        /// </summary>
        /// <param name="telephoneNumber">The trimmed telephone number, for example 0712345678 or +254712345678.</param>
        /// <returns><c>true</c> if the number is in a valid Kenyan format; otherwise <c>false</c>.</returns>
        public static bool IsValidKenyanTelephone(string telephoneNumber)
        {
            return _telephonePattern.IsMatch(telephoneNumber);
        }

        /// <summary>
        /// Determines whether a national ID number has 7 or 8 digits.
        /// </summary>
        /// <param name="nationalIdNumber">The trimmed national ID number.</param>
        /// <returns><c>true</c> if the number contains only 7 or 8 digits; otherwise <c>false</c>.</returns>
        public static bool IsValidNationalIdNumber(string nationalIdNumber)
        {
            return _nationalIdPattern.IsMatch(nationalIdNumber);
        }

        /// <summary>
        /// Determines whether a SACCO registration number uses only the permitted characters and length.
        /// </summary>
        /// <param name="registrationNumber">The registration number, already converted to upper case.</param>
        /// <returns><c>true</c> if the registration number is valid; otherwise <c>false</c>.</returns>
        public static bool IsValidSaccoRegistrationNumber(string registrationNumber)
        {
            return _saccoRegistrationPattern.IsMatch(registrationNumber);
        }

        /// <summary>
        /// Determines whether a person's name contains only letters, spaces, hyphens and apostrophes.
        /// </summary>
        /// <param name="fullName">The trimmed full name.</param>
        /// <returns><c>true</c> if every character is permitted; otherwise <c>false</c>.</returns>
        public static bool IsValidPersonName(string fullName)
        {
            return _personNamePattern.IsMatch(fullName);
        }

        /// <summary>
        /// Converts a number plate typed in any form (for example "kda123a" or " KDA  123A ")
        /// into the stored form: upper case with exactly one space between the letters and the digits.
        /// </summary>
        /// <param name="plate">The plate as typed by the user.</param>
        /// <returns>The normalised plate, for example "KDA 123A". Text that does not start with letters
        /// followed by a digit is returned in upper case without spaces so that format validation can reject it.</returns>
        public static string NormalisePlate(string? plate)
        {
            // Remove every space first, so "KDA  123A" and "KDA123A" are treated the same way
            string compact = Regex.Replace(Clean(plate), @"\s+", string.Empty).ToUpperInvariant();

            Match match = _plateSplitPattern.Match(compact);
            return match.Success
                ? $"{match.Groups[1].Value} {match.Groups[2].Value}"
                : compact;
        }

        /// <summary>
        /// Determines whether a date is today or earlier.
        /// </summary>
        /// <param name="date">The date to check (any time part is ignored).</param>
        /// <returns><c>true</c> if the date is not in the future; otherwise <c>false</c>.</returns>
        public static bool IsNotInFuture(DateTime date)
        {
            return date.Date <= DateTime.Today;
        }
    }
}
