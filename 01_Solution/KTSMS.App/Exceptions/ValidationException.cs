using System;
using System.Collections.Generic;
using System.Linq;

namespace KTSMS.App.Exceptions
{
    /// <summary>
    /// Raised when the data entered for a record breaks one or more field rules.
    /// </summary>
    public class ValidationException : BusinessRuleException
    {
        //=========================================================
        // VALIDATION EXCEPTION FIELDS
        //=========================================================
        /// <summary>
        /// The individual error messages, one per broken rule.
        /// </summary>
        private readonly List<string> _errors;

        //=========================================================
        // VALIDATION EXCEPTION CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="ValidationException"/> class
        /// with the list of field errors that were found.
        /// </summary>
        /// <param name="errors">The user-friendly error messages; at least one is expected.</param>
        public ValidationException(IEnumerable<string> errors)
            : this(errors.ToList())
        {
        }

        /// <summary>
        /// Private constructor that builds the combined message from an already materialised list,
        /// so the errors are only enumerated once.
        /// </summary>
        /// <param name="errors">The user-friendly error messages.</param>
        private ValidationException(List<string> errors)
            : base(BuildMessage(errors))
        {
            this._errors = errors;
        }

        //=========================================================
        // VALIDATION EXCEPTION PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the individual error messages (read-only so that callers cannot change them).
        /// </summary>
        public IReadOnlyList<string> Errors => this._errors.AsReadOnly();

        //=========================================================
        // VALIDATION EXCEPTION METHODS
        //=========================================================
        /// <summary>
        /// Combines the individual errors into one message, one bullet per line.
        /// </summary>
        /// <param name="errors">The error messages to combine.</param>
        /// <returns>The message shown to the user.</returns>
        private static string BuildMessage(List<string> errors)
        {
            return "Please correct the following and try again:" + Environment.NewLine
                + string.Join(Environment.NewLine, errors.Select(error => "  • " + error));
        }
    }
}
