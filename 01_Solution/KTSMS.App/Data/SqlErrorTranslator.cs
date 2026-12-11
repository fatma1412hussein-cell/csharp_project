using System.Diagnostics;
using KTSMS.App.Exceptions;
using Microsoft.Data.SqlClient;

namespace KTSMS.App.Data
{
    /// <summary>
    /// Converts a <see cref="SqlException"/> into an application exception with a friendly message.
    /// </summary>
    public static class SqlErrorTranslator
    {
        //=========================================================
        // SQL ERROR TRANSLATOR FIELDS
        //=========================================================
        /// <summary>SQL Server error: violation of a UNIQUE constraint.</summary>
        private const int UniqueConstraintViolation = 2627;

        /// <summary>SQL Server error: duplicate key in a unique index.</summary>
        private const int UniqueIndexViolation = 2601;

        /// <summary>SQL Server error: CHECK or FOREIGN KEY constraint conflict.</summary>
        private const int ConstraintConflict = 547;

        /// <summary>The message shown for any database problem that has no more specific message.</summary>
        private const string GenericMessage =
            "The system could not complete the request. Please try again or contact the administrator.";

        //=========================================================
        // SQL ERROR TRANSLATOR METHODS
        //=========================================================
        /// <summary>
        /// Builds the application exception that matches a SQL Server error.
        /// </summary>
        /// <param name="exception">The exception raised by SQL Server.</param>
        /// <param name="action">A short description of what was being done, for example "save the SACCO".</param>
        /// <returns>A <see cref="DuplicateRecordException"/> or a <see cref="DataAccessException"/> to be thrown by the caller.</returns>
        public static DataAccessException Translate(SqlException exception, string action)
        {
            // Keep the full technical details for the developer only
            Debug.WriteLine($"[KTSMS] Database error while trying to {action}: #{exception.Number} {exception.Message}");

            switch (exception.Number)
            {
                case UniqueConstraintViolation:
                case UniqueIndexViolation:
                    // The filtered unique index enforces "one active crew member per role per vehicle"
                    if (exception.Message.Contains("UX_CrewMembers_ActiveRolePerVehicle"))
                        return new DuplicateRecordException(
                            "The vehicle already has an active crew member in that role, so the assignment was not saved.", exception);

                    return new DuplicateRecordException(
                        $"Could not {action}: a record with the same registration number or national ID number already exists.", exception);

                case ConstraintConflict:
                    return new DataAccessException(
                        $"Could not {action} because the data breaks one of the database rules. Please check the values and try again.", exception);

                default:
                    // These errors mean SQL Server could not be reached
                    if (exception.Class >= 20 || IsConnectionError(exception.Number))
                        return new DataAccessException(
                            "The system could not connect to the database. Please check that SQL Server is running and try again, or contact the administrator.", exception);

                    return new DataAccessException(GenericMessage, exception);
            }
        }

        /// <summary>
        /// Determines whether a SQL error number means the database could not be reached or opened.
        /// </summary>
        /// <param name="errorNumber">The SQL Server error number.</param>
        /// <returns><c>true</c> for connection, timeout, login and "database not found" errors.</returns>
        private static bool IsConnectionError(int errorNumber)
        {
            switch (errorNumber)
            {
                case -2:      // Timeout expired
                case -1:      // Error locating server/instance
                case 2:       // Server not found or not accessible
                case 53:      // Network path not found
                case 233:     // No process on the other end of the pipe
                case 4060:    // Cannot open the database (KtsmsDb has not been created)
                case 18456:   // Login failed
                case 10060:   // Connection attempt timed out
                case 10061:   // Connection refused
                case 11001:   // Host not known
                    return true;
                default:
                    return false;
            }
        }
    }
}
