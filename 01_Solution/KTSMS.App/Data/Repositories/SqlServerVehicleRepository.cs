using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using KTSMS.App.Enums;
using KTSMS.App.Interfaces;
using KTSMS.App.Models;
using KTSMS.App.Models.Criteria;
using KTSMS.App.Models.Factories;
using Microsoft.Data.SqlClient;

namespace KTSMS.App.Data.Repositories
{
    /// <summary>
    /// SQL Server implementation of <see cref="IVehicleRepository"/>. Every query is parameterised.
    /// </summary>
    public class SqlServerVehicleRepository : SqlServerRepositoryBase, IVehicleRepository
    {
        //=========================================================
        // SQL SERVER VEHICLE REPOSITORY FIELDS
        //=========================================================
        /// <summary>
        /// The columns read for every vehicle, joined to its SACCO for the SACCO name.
        /// </summary>
        private const string SelectVehicles = """
            SELECT v.VehicleId, v.RegistrationNumber, v.VehicleCategory, v.Make, v.Model,
                   v.YearOfManufacture, v.SeatingCapacity, v.SaccoId, s.SaccoName, v.OperationalStatus
            FROM dbo.Vehicles v
            INNER JOIN dbo.Saccos s ON s.SaccoId = v.SaccoId
        """;

        //=========================================================
        // SQL SERVER VEHICLE REPOSITORY CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SqlServerVehicleRepository"/> class.
        /// </summary>
        /// <param name="connectionFactory">The factory that creates database connections.</param>
        public SqlServerVehicleRepository(DbConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        //=========================================================
        // SQL SERVER VEHICLE REPOSITORY METHODS
        //=========================================================
        /// <inheritdoc/>
        public IReadOnlyList<Vehicle> Search(VehicleSearchCriteria criteria)
        {
            // Spaces are removed from both sides of the plate comparison, so "kda123" finds "KDA 123A"
            string sql = SelectVehicles + """
            WHERE (@PlatePattern IS NULL OR REPLACE(v.RegistrationNumber, ' ', '') LIKE @PlatePattern)
              AND (@SaccoId IS NULL OR v.SaccoId = @SaccoId)
              AND (@Category IS NULL OR v.VehicleCategory = @Category)
              AND (@Status IS NULL OR v.OperationalStatus = @Status)
            ORDER BY v.RegistrationNumber;
        """;

            string? plateText = criteria.RegistrationText?.Replace(" ", string.Empty);

            return this.Execute("search the vehicles", connection =>
            {
                List<Vehicle> vehicles;
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@PlatePattern", SqlDbType.NVarChar, ToContainsPattern(plateText), 40);
                AddParameter(command, "@SaccoId", SqlDbType.Int, criteria.SaccoId);
                AddParameter(command, "@Category", SqlDbType.NVarChar, criteria.Category?.ToString(), 12);
                AddParameter(command, "@Status", SqlDbType.NVarChar, criteria.Status?.ToString(), 10);
                vehicles = ReadAll(command, MapVehicle);

                LoadAssignedCrew(connection, vehicles, null);
                return (IReadOnlyList<Vehicle>)vehicles;
            });
        }

        /// <inheritdoc/>
        public IReadOnlyList<Vehicle> GetActive()
        {
            string sql = SelectVehicles + " WHERE v.OperationalStatus = 'Active' ORDER BY v.RegistrationNumber;";

            return this.Execute("load the Active vehicles", connection =>
            {
                List<Vehicle> vehicles;
                using var command = new SqlCommand(sql, connection);
                vehicles = ReadAll(command, MapVehicle);

                LoadAssignedCrew(connection, vehicles, null);
                return (IReadOnlyList<Vehicle>)vehicles;
            });
        }

        /// <inheritdoc/>
        public Vehicle? GetById(int vehicleId)
        {
            string sql = SelectVehicles + " WHERE v.VehicleId = @VehicleId;";

            return this.Execute("load the vehicle", connection =>
            {
                List<Vehicle> vehicles;
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@VehicleId", SqlDbType.Int, vehicleId);
                vehicles = ReadAll(command, MapVehicle);

                LoadAssignedCrew(connection, vehicles, vehicleId);
                return vehicles.FirstOrDefault();
            });
        }

        /// <inheritdoc/>
        public bool RegistrationNumberExists(string registrationNumber, int? excludeVehicleId)
        {
            const string sql = """
                SELECT COUNT(*) FROM dbo.Vehicles
                WHERE RegistrationNumber = @RegistrationNumber
                  AND (@ExcludeVehicleId IS NULL OR VehicleId <> @ExcludeVehicleId);
            """;

            return this.Execute("check the registration number", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@RegistrationNumber", SqlDbType.NVarChar, registrationNumber, 12);
                AddParameter(command, "@ExcludeVehicleId", SqlDbType.Int, excludeVehicleId);
                return (int)command.ExecuteScalar() > 0;
            });
        }

        /// <inheritdoc/>
        public int Add(Vehicle vehicle)
        {
            const string sql = """
                INSERT INTO dbo.Vehicles
                    (RegistrationNumber, VehicleCategory, Make, Model, YearOfManufacture, SeatingCapacity, SaccoId)
                VALUES
                    (@RegistrationNumber, @VehicleCategory, @Make, @Model, @YearOfManufacture, @SeatingCapacity, @SaccoId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

            return this.Execute("register the vehicle", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddDetailParameters(command, vehicle);
                AddParameter(command, "@VehicleCategory", SqlDbType.NVarChar, vehicle.Category.ToString(), 12);
                AddParameter(command, "@SaccoId", SqlDbType.Int, vehicle.SaccoId);
                return (int)command.ExecuteScalar();
            });
        }

        /// <inheritdoc/>
        public void Update(Vehicle vehicle)
        {
            // The category and SACCO cannot change after registration, so they are not updated
            const string sql = """
                UPDATE dbo.Vehicles
                SET RegistrationNumber = @RegistrationNumber,
                    Make = @Make,
                    Model = @Model,
                    YearOfManufacture = @YearOfManufacture,
                    SeatingCapacity = @SeatingCapacity
                WHERE VehicleId = @VehicleId;
            """;

            this.Execute("update the vehicle", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddDetailParameters(command, vehicle);
                AddParameter(command, "@VehicleId", SqlDbType.Int, vehicle.VehicleId);
                return command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc/>
        public void UpdateStatus(int vehicleId, OperationalStatus status)
        {
            const string sql = "UPDATE dbo.Vehicles SET OperationalStatus = @Status WHERE VehicleId = @VehicleId;";

            this.Execute("change the vehicle's status", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@Status", SqlDbType.NVarChar, status.ToString(), 10);
                AddParameter(command, "@VehicleId", SqlDbType.Int, vehicleId);
                return command.ExecuteNonQuery();
            });
        }

        /// <summary>
        /// Adds the parameters for the editable vehicle details, shared by <see cref="Add"/> and <see cref="Update"/>.
        /// </summary>
        /// <param name="command">The command to add the parameters to.</param>
        /// <param name="vehicle">The vehicle supplying the values.</param>
        private static void AddDetailParameters(SqlCommand command, Vehicle vehicle)
        {
            AddParameter(command, "@RegistrationNumber", SqlDbType.NVarChar, vehicle.RegistrationNumber, 12);
            AddParameter(command, "@Make", SqlDbType.NVarChar, vehicle.Make, 50);
            AddParameter(command, "@Model", SqlDbType.NVarChar, vehicle.Model, 50);
            AddParameter(command, "@YearOfManufacture", SqlDbType.Int, vehicle.YearOfManufacture);
            // Polymorphism: a Matatu returns its seats, a Motorcycle returns null (stored as NULL)
            AddParameter(command, "@SeatingCapacity", SqlDbType.Int, vehicle.SeatingCapacity);
        }

        /// <summary>
        /// Loads the names and roles of the Active crew assigned to the given vehicles, so that each
        /// vehicle can work out its own crew status and list its crew.
        /// </summary>
        /// <param name="connection">The open connection to use.</param>
        /// <param name="vehicles">The vehicles that were just loaded.</param>
        /// <param name="onlyVehicleId">Limits the query to one vehicle, or <c>null</c> for all assigned crew.</param>
        private static void LoadAssignedCrew(SqlConnection connection, List<Vehicle> vehicles, int? onlyVehicleId)
        {
            if (vehicles.Count == 0)
                return;

            const string sql = """
                SELECT c.VehicleId, c.CrewRole, c.FullName
                FROM dbo.CrewMembers c
                WHERE c.VehicleId IS NOT NULL
                  AND c.OperationalStatus = 'Active'
                  AND (@VehicleId IS NULL OR c.VehicleId = @VehicleId);
            """;

            Dictionary<int, Vehicle> vehiclesById = vehicles.ToDictionary(vehicle => vehicle.VehicleId);

            using var command = new SqlCommand(sql, connection);
            AddParameter(command, "@VehicleId", SqlDbType.Int, onlyVehicleId);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                // Only crew on vehicles that are part of the current result are attached
                if (vehiclesById.TryGetValue((int)reader["VehicleId"], out Vehicle? vehicle))
                    vehicle.RecordAssignedCrew(Enum.Parse<CrewRole>((string)reader["CrewRole"]), (string)reader["FullName"]);
            }
        }

        /// <summary>
        /// Turns the current row of the reader into a <see cref="Matatu"/> or <see cref="Motorcycle"/>.
        /// </summary>
        /// <param name="reader">A reader positioned on a vehicle row.</param>
        /// <returns>The vehicle object created by the <see cref="VehicleFactory"/>.</returns>
        private static Vehicle MapVehicle(SqlDataReader reader)
        {
            return VehicleFactory.Create(
                Enum.Parse<VehicleCategory>((string)reader["VehicleCategory"]),
                (int)reader["VehicleId"],
                Enum.Parse<OperationalStatus>((string)reader["OperationalStatus"]),
                (string)reader["RegistrationNumber"],
                (string)reader["Make"],
                (string)reader["Model"],
                (int)reader["YearOfManufacture"],
                reader["SeatingCapacity"] == DBNull.Value ? null : (int)reader["SeatingCapacity"],
                (int)reader["SaccoId"],
                (string)reader["SaccoName"]);
        }
    }
}
