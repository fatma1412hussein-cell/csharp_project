using System;

namespace KTSMS.App.Exceptions
{
    /// <summary>
    /// Raised by the data access layer when the database cannot complete a request.
    /// </summary>
    public class DataAccessException : Exception
    {
        //=========================================================
        // DATA ACCESS EXCEPTION CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="DataAccessException"/> class.
        /// </summary>
        /// <param name="message">A user-friendly message describing what could not be done.</param>
        /// <param name="innerException">The technical exception that caused the failure.</param>
        public DataAccessException(string message, Exception? innerException)
            : base(message, innerException)
        {
        }
    }
}
