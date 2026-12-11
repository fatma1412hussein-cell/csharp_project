using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace KTSMS.App.Data
{
    /// <summary>
    /// Shared plumbing for the SQL Server repositories: opening and disposing connections,
    /// translating SQL errors and building safe search patterns.
    /// </summary>
    public abstract class SqlServerRepositoryBase
    {
        //=========================================================
        // SQL SERVER REPOSITORY BASE FIELDS
        //=========================================================
        /// <summary>
        /// Creates the connections used by the repository.
        /// </summary>
        private readonly DbConnectionFactory _connectionFactory;

        //=========================================================
        // SQL SERVER REPOSITORY BASE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises the repository with the factory that creates its database connections.
        /// </summary>
        /// <param name="connectionFactory">The connection factory.</param>
        protected SqlServerRepositoryBase(DbConnectionFactory connectionFactory)
        {
            this._connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        //=========================================================
        // SQL SERVER REPOSITORY BASE METHODS
        //=========================================================
        /// <summary>
        /// Opens a new connection, runs the supplied database work on it and closes it again.
        /// </summary>
        /// <typeparam name="T">The type of result produced by the work.</typeparam>
        /// <param name="action">A short description of the work for error messages, for example "load the SACCOs".</param>
        /// <param name="databaseWork">The code that runs the SQL commands on the open connection.</param>
        /// <returns>The result of <paramref name="databaseWork"/>.</returns>
        /// <exception cref="Exceptions.DataAccessException">Thrown when SQL Server reports an error.</exception>
        protected T Execute<T>(string action, Func<SqlConnection, T> databaseWork)
        {
            try
            {
                // Open the connection; 'using var' closes it when the work is finished
                using var connection = this._connectionFactory.CreateConnection();
                connection.Open();
                return databaseWork(connection);
            }
            catch (SqlException ex)
            {
                throw SqlErrorTranslator.Translate(ex, action);
            }
        }

        /// <summary>
        /// Builds a "contains" pattern for a LIKE comparison from text typed by the user.
        /// </summary>
        /// <param name="text">The search text, which may be empty.</param>
        /// <returns>The pattern, or <see cref="DBNull.Value"/> when there is nothing to search for (which means "All").</returns>
        protected static object ToContainsPattern(string? text)
        {
            string trimmed = text?.Trim() ?? string.Empty;
            if (trimmed.Length == 0)
                return DBNull.Value;

            string escaped = trimmed
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("_", "[_]");

            return "%" + escaped + "%";
        }

        /// <summary>
        /// Converts an optional value into a value that can be given to a <see cref="SqlParameter"/>.
        /// </summary>
        /// <param name="value">The value, or <c>null</c>.</param>
        /// <returns>The value itself, or <see cref="DBNull.Value"/> when it is <c>null</c>.</returns>
        protected static object ToDbValue(object? value)
        {
            return value ?? DBNull.Value;
        }

        /// <summary>
        /// Adds a parameter with an explicit SQL type, so SQL Server never has to guess the type.
        /// </summary>
        /// <param name="command">The command to add the parameter to.</param>
        /// <param name="name">The parameter name, including the @ sign.</param>
        /// <param name="type">The SQL Server data type.</param>
        /// <param name="value">The value, or <c>null</c> for a database NULL.</param>
        /// <param name="size">The size for text types; 0 for types that have no size.</param>
        protected static void AddParameter(SqlCommand command, string name, SqlDbType type, object? value, int size = 0)
        {
            SqlParameter parameter = size > 0
                ? command.Parameters.Add(name, type, size)
                : command.Parameters.Add(name, type);
            parameter.Value = ToDbValue(value);
        }

        /// <summary>
        /// Reads every row returned by a command and converts each one into an object.
        /// </summary>
        /// <typeparam name="T">The type of object each row becomes.</typeparam>
        /// <param name="command">The command to execute.</param>
        /// <param name="map">Converts the current row of the reader into an object.</param>
        /// <returns>The objects, one per row.</returns>
        protected static List<T> ReadAll<T>(SqlCommand command, Func<SqlDataReader, T> map)
        {
            List<T> results = new List<T>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                results.Add(map(reader));
            return results;
        }
    }
}
