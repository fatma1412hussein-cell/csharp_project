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
    /// SQL Server implementation of <see cref="ISaccoRepository"/>. Every query is parameterised.
    /// </summary>
    public class SqlServerSaccoRepository : SqlServerRepositoryBase, ISaccoRepository
    {
        //=========================================================
        // SQL SERVER SACCO REPOSITORY FIELDS
        //=========================================================
        /// <summary>
        /// The columns read for every SACCO, including how many vehicles and crew members it has.
        /// </summary>
        private const string SelectSaccos = """
            SELECT s.SaccoId, s.SaccoName, s.RegistrationNumber, s.SaccoType, s.County,
                   s.PhysicalAddress, s.TelephoneNumber, s.RegistrationDate, s.OperationalStatus,
                   (SELECT COUNT(*) FROM dbo.Vehicles v WHERE v.SaccoId = s.SaccoId)    AS VehicleCount,
                   (SELECT COUNT(*) FROM dbo.CrewMembers c WHERE c.SaccoId = s.SaccoId) AS CrewCount
            FROM dbo.Saccos s
        """;

        //=========================================================
        // SQL SERVER SACCO REPOSITORY CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SqlServerSaccoRepository"/> class.
        /// </summary>
        /// <param name="connectionFactory">The factory that creates database connections.</param>
        public SqlServerSaccoRepository(DbConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        //=========================================================
        // SQL SERVER SACCO REPOSITORY METHODS
        //=========================================================
        /// <inheritdoc/>
        public IReadOnlyList<Sacco> Search(SaccoSearchCriteria criteria)
        {
            // A null parameter means "All" for that filter
            string sql = SelectSaccos + """
            WHERE (@SearchPattern IS NULL OR s.SaccoName LIKE @SearchPattern OR s.RegistrationNumber LIKE @SearchPattern)
              AND (@SaccoType IS NULL OR s.SaccoType = @SaccoType)
              AND (@Status IS NULL OR s.OperationalStatus = @Status)
              AND (@County IS NULL OR s.County = @County)
            ORDER BY s.SaccoName;
        """;

            return this.Execute("search the SACCOs", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@SearchPattern", SqlDbType.NVarChar, ToContainsPattern(criteria.SearchText), 160);
                AddParameter(command, "@SaccoType", SqlDbType.NVarChar, criteria.SaccoType?.ToString(), 10);
                AddParameter(command, "@Status", SqlDbType.NVarChar, criteria.Status?.ToString(), 10);
                AddParameter(command, "@County", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(criteria.County) ? null : criteria.County, 50);
                return (IReadOnlyList<Sacco>)ReadAll(command, MapSacco);
            });
        }

        /// <inheritdoc/>
        public IReadOnlyList<Sacco> GetActive()
        {
            string sql = SelectSaccos + " WHERE s.OperationalStatus = 'Active' ORDER BY s.SaccoName;";

            return this.Execute("load the Active SACCOs", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                return (IReadOnlyList<Sacco>)ReadAll(command, MapSacco);
            });
        }

        /// <inheritdoc/>
        public Sacco? GetById(int saccoId)
        {
            string sql = SelectSaccos + " WHERE s.SaccoId = @SaccoId;";

            return this.Execute("load the SACCO", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@SaccoId", SqlDbType.Int, saccoId);
                return ReadAll(command, MapSacco).FirstOrDefault();
            });
        }

        /// <inheritdoc/>
        public bool RegistrationNumberExists(string registrationNumber, int? excludeSaccoId)
        {
            // Check whether another SACCO already uses the registration number
            const string sql = """
                SELECT COUNT(*) FROM dbo.Saccos
                WHERE RegistrationNumber = @RegistrationNumber
                  AND (@ExcludeSaccoId IS NULL OR SaccoId <> @ExcludeSaccoId);
            """;

            return this.Execute("check the registration number", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@RegistrationNumber", SqlDbType.NVarChar, registrationNumber, 30);
                AddParameter(command, "@ExcludeSaccoId", SqlDbType.Int, excludeSaccoId);
                return (int)command.ExecuteScalar() > 0;
            });
        }

        /// <inheritdoc/>
        public int Add(Sacco sacco)
        {
            // OperationalStatus is left out so that the column's DEFAULT ('Active') is used
            const string sql = """
                INSERT INTO dbo.Saccos
                    (SaccoName, RegistrationNumber, SaccoType, County, PhysicalAddress, TelephoneNumber, RegistrationDate)
                VALUES
                    (@SaccoName, @RegistrationNumber, @SaccoType, @County, @PhysicalAddress, @TelephoneNumber, @RegistrationDate);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

            return this.Execute("register the SACCO", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddDetailParameters(command, sacco);
                AddParameter(command, "@SaccoType", SqlDbType.NVarChar, sacco.Type.ToString(), 10);
                return (int)command.ExecuteScalar();
            });
        }

        /// <inheritdoc/>
        public void Update(Sacco sacco)
        {
            // SaccoType is deliberately not updated: it cannot change after registration
            const string sql = """
                UPDATE dbo.Saccos
                SET SaccoName = @SaccoName,
                    RegistrationNumber = @RegistrationNumber,
                    County = @County,
                    PhysicalAddress = @PhysicalAddress,
                    TelephoneNumber = @TelephoneNumber,
                    RegistrationDate = @RegistrationDate
                WHERE SaccoId = @SaccoId;
            """;

            this.Execute("update the SACCO", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddDetailParameters(command, sacco);
                AddParameter(command, "@SaccoId", SqlDbType.Int, sacco.SaccoId);
                return command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc/>
        public void UpdateStatus(int saccoId, OperationalStatus status)
        {
            const string sql = "UPDATE dbo.Saccos SET OperationalStatus = @Status WHERE SaccoId = @SaccoId;";

            this.Execute("change the SACCO's status", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@Status", SqlDbType.NVarChar, status.ToString(), 10);
                AddParameter(command, "@SaccoId", SqlDbType.Int, saccoId);
                return command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc/>
        public SaccoDependantCounts CountActiveDependants(int saccoId)
        {
            const string sql = """
                SELECT
                    (SELECT COUNT(*) FROM dbo.Vehicles WHERE SaccoId = @SaccoId AND OperationalStatus = 'Active')    AS ActiveVehicles,
                    (SELECT COUNT(*) FROM dbo.CrewMembers WHERE SaccoId = @SaccoId AND OperationalStatus = 'Active') AS ActiveCrewMembers;
            """;

            return this.Execute("count the SACCO's active vehicles and crew", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@SaccoId", SqlDbType.Int, saccoId);
                return ReadAll(command, reader => new SaccoDependantCounts(
                    (int)reader["ActiveVehicles"],
                    (int)reader["ActiveCrewMembers"])).First();
            });
        }

        /// <summary>
        /// Adds the parameters for the editable SACCO details, shared by <see cref="Add"/> and <see cref="Update"/>.
        /// </summary>
        /// <param name="command">The command to add the parameters to.</param>
        /// <param name="sacco">The SACCO supplying the values.</param>
        private static void AddDetailParameters(SqlCommand command, Sacco sacco)
        {
            AddParameter(command, "@SaccoName", SqlDbType.NVarChar, sacco.SaccoName, 150);
            AddParameter(command, "@RegistrationNumber", SqlDbType.NVarChar, sacco.RegistrationNumber, 30);
            AddParameter(command, "@County", SqlDbType.NVarChar, sacco.County, 50);
            AddParameter(command, "@PhysicalAddress", SqlDbType.NVarChar, sacco.PhysicalAddress, 200);
            AddParameter(command, "@TelephoneNumber", SqlDbType.NVarChar, sacco.TelephoneNumber, 13);
            AddParameter(command, "@RegistrationDate", SqlDbType.Date, sacco.RegistrationDate);
        }

        /// <summary>
        /// Turns the current row of the reader into a <see cref="MatatuSacco"/> or <see cref="BodaBodaSacco"/>.
        /// </summary>
        /// <param name="reader">A reader positioned on a SACCO row.</param>
        /// <returns>The SACCO object created by the <see cref="SaccoFactory"/>.</returns>
        private static Sacco MapSacco(SqlDataReader reader)
        {
            Sacco sacco = SaccoFactory.Create(
                Enum.Parse<SaccoType>((string)reader["SaccoType"]),
                (int)reader["SaccoId"],
                Enum.Parse<OperationalStatus>((string)reader["OperationalStatus"]),
                (string)reader["SaccoName"],
                (string)reader["RegistrationNumber"],
                (string)reader["County"],
                (string)reader["PhysicalAddress"],
                (string)reader["TelephoneNumber"],
                (DateTime)reader["RegistrationDate"]);

            sacco.SetRecordCounts((int)reader["VehicleCount"], (int)reader["CrewCount"]);
            return sacco;
        }
    }
}
