using System;

namespace KTSMS.App.Exceptions
{
    /// <summary>
    /// Raised when the database rejects a row because a UNIQUE constraint or unique index was broken.
    /// </summary>
    public class DuplicateRecordException : DataAccessException
    {
        //=========================================================
        // DUPLICATE RECORD EXCEPTION CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="DuplicateRecordException"/> class.
        /// </summary>
        /// <param name="message">A user-friendly message describing the duplicate.</param>
        /// <param name="innerException">The <c>SqlException</c> raised by SQL Server.</param>
        public DuplicateRecordException(string message, Exception? innerException)
            : base(message, innerException)
        {
        }
    }
}
