using KTSMS.App.Interfaces;
using KTSMS.App.Models;
using Microsoft.Data.SqlClient;

namespace KTSMS.App.Data.Repositories
{
    /// <summary>
    /// SQL Server implementation of <see cref="IDashboardRepository"/>.
    /// </summary>
    public class SqlServerDashboardRepository : SqlServerRepositoryBase, IDashboardRepository
    {
        //=========================================================
        // SQL SERVER DASHBOARD REPOSITORY CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SqlServerDashboardRepository"/> class.
        /// </summary>
        /// <param name="connectionFactory">The factory that creates database connections.</param>
        public SqlServerDashboardRepository(DbConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        //=========================================================
        // SQL SERVER DASHBOARD REPOSITORY METHODS
        //=========================================================
        /// <inheritdoc/>
        public DashboardStatistics GetStatistics()
        {
            // Totals count all records; the incomplete figure counts Active vehicles only
            const string sql = """
                SELECT
                    (SELECT COUNT(*) FROM dbo.Saccos)                                        AS TotalSaccos,
                    (SELECT COUNT(*) FROM dbo.Saccos WHERE SaccoType = 'Matatu')             AS MatatuSaccos,
                    (SELECT COUNT(*) FROM dbo.Saccos WHERE SaccoType = 'BodaBoda')           AS BodaBodaSaccos,
                    (SELECT COUNT(*) FROM dbo.Saccos WHERE OperationalStatus = 'Active')     AS ActiveSaccos,
                    (SELECT COUNT(*) FROM dbo.Saccos WHERE OperationalStatus = 'Inactive')   AS InactiveSaccos,
                    (SELECT COUNT(*) FROM dbo.Vehicles)                                      AS TotalVehicles,
                    (SELECT COUNT(*) FROM dbo.CrewMembers)                                   AS TotalCrewMembers,
                    (SELECT COUNT(*) FROM dbo.Vehicles WHERE VehicleCategory = 'Matatu')     AS MatatuVehicles,
                    (SELECT COUNT(*) FROM dbo.Vehicles WHERE VehicleCategory = 'Motorcycle') AS Motorcycles,
                    (SELECT COUNT(*) FROM dbo.CrewMembers WHERE CrewRole = 'Driver')         AS Drivers,
                    (SELECT COUNT(*) FROM dbo.CrewMembers WHERE CrewRole = 'Conductor')      AS Conductors,
                    (SELECT COUNT(*) FROM dbo.CrewMembers WHERE CrewRole = 'Rider')          AS Riders,
                    (SELECT COUNT(*)
                     FROM dbo.Vehicles v
                     WHERE v.OperationalStatus = 'Active'
                       AND (
                            -- A Matatu is incomplete unless it has an active Driver AND an active Conductor
                            (v.VehicleCategory = 'Matatu'
                             AND (SELECT COUNT(DISTINCT c.CrewRole)
                                  FROM dbo.CrewMembers c
                                  WHERE c.VehicleId = v.VehicleId
                                    AND c.OperationalStatus = 'Active'
                                    AND c.CrewRole IN ('Driver', 'Conductor')) < 2)
                            OR
                            -- A motorcycle is incomplete unless it has an active Rider
                            (v.VehicleCategory = 'Motorcycle'
                             AND NOT EXISTS (SELECT 1
                                             FROM dbo.CrewMembers c
                                             WHERE c.VehicleId = v.VehicleId
                                               AND c.OperationalStatus = 'Active'
                                               AND c.CrewRole = 'Rider'))
                           ))                                                                AS IncompleteVehicles;
            """;

            return this.Execute("calculate the dashboard figures", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                using var reader = command.ExecuteReader();
                reader.Read();
                return new DashboardStatistics
                {
                    TotalSaccos = (int)reader["TotalSaccos"],
                    MatatuSaccos = (int)reader["MatatuSaccos"],
                    BodaBodaSaccos = (int)reader["BodaBodaSaccos"],
                    ActiveSaccos = (int)reader["ActiveSaccos"],
                    InactiveSaccos = (int)reader["InactiveSaccos"],
                    TotalVehicles = (int)reader["TotalVehicles"],
                    TotalCrewMembers = (int)reader["TotalCrewMembers"],
                    MatatuVehicles = (int)reader["MatatuVehicles"],
                    Motorcycles = (int)reader["Motorcycles"],
                    Drivers = (int)reader["Drivers"],
                    Conductors = (int)reader["Conductors"],
                    Riders = (int)reader["Riders"],
                    IncompleteVehicles = (int)reader["IncompleteVehicles"]
                };
            });
        }
    }
}
