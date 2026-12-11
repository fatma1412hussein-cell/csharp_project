using System;
using System.IO;
using System.Text.Json;
using KTSMS.App.Exceptions;
using Microsoft.Data.SqlClient;

namespace KTSMS.App.Data
{
    /// <summary>
    /// Creates new SQL Server connections using the connection string held in appsettings.json.
    /// </summary>
    public class DbConnectionFactory
    {
        //=========================================================
        // DB CONNECTION FACTORY FIELDS
        //=========================================================
        /// <summary>
        /// The full path of the configuration file that holds the connection string.
        /// </summary>
        private readonly string _settingsFilePath;

        /// <summary>
        /// The connection string, read from the configuration file the first time it is needed.
        /// </summary>
        private string? _connectionString;

        //=========================================================
        // DB CONNECTION FACTORY CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="DbConnectionFactory"/> class that reads
        /// appsettings.json from the folder the application runs from.
        /// </summary>
        public DbConnectionFactory()
            : this(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
        {
        }

        /// <summary>
        /// Initialises a new instance of the <see cref="DbConnectionFactory"/> class that reads
        /// the connection string from the given configuration file.
        /// </summary>
        /// <param name="settingsFilePath">The full path of the JSON configuration file.</param>
        public DbConnectionFactory(string settingsFilePath)
        {
            this._settingsFilePath = settingsFilePath;
        }

        //=========================================================
        // DB CONNECTION FACTORY METHODS
        //=========================================================
        /// <summary>
        /// Creates a new, closed connection to the KtsmsDb database. The caller opens it and must dispose of it.
        /// </summary>
        /// <returns>A new <see cref="SqlConnection"/>.</returns>
        /// <exception cref="DataAccessException">Thrown when the configuration file is missing or invalid.</exception>
        public SqlConnection CreateConnection()
        {
            try
            {
                return new SqlConnection(this.GetConnectionString());
            }
            catch (ArgumentException ex)
            {
                // A badly written connection string is reported in plain English
                throw new DataAccessException(
                    "The database connection settings in appsettings.json are not valid. Please contact the administrator.", ex);
            }
        }

        /// <summary>
        /// Reads the "KtsmsDb" connection string from the configuration file and remembers it.
        /// </summary>
        /// <returns>The connection string.</returns>
        /// <exception cref="DataAccessException">Thrown when the file or the connection string cannot be read.</exception>
        private string GetConnectionString()
        {
            if (this._connectionString != null)
                return this._connectionString;

            try
            {
                string json = File.ReadAllText(this._settingsFilePath);
                using var document = JsonDocument.Parse(json);
                string? connectionString = document.RootElement
                    .GetProperty("ConnectionStrings")
                    .GetProperty("KtsmsDb")
                    .GetString();

                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new DataAccessException("The KtsmsDb connection string in appsettings.json is empty.", null);

                this._connectionString = connectionString;
                return connectionString;
            }
            catch (IOException ex)
            {
                throw new DataAccessException("The configuration file appsettings.json could not be read. Please contact the administrator.", ex);
            }
            catch (JsonException ex)
            {
                throw new DataAccessException("The configuration file appsettings.json is not in the expected format. Please contact the administrator.", ex);
            }
            catch (System.Collections.Generic.KeyNotFoundException ex)
            {
                throw new DataAccessException("The KtsmsDb connection string is missing from appsettings.json. Please contact the administrator.", ex);
            }
        }
    }
}
