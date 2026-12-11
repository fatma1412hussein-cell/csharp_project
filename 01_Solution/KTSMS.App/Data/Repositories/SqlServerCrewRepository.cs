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
    /// SQL Server implementation of <see cref="ICrewRepository"/>. Every query is parameterised.
    /// </summary>
    public class SqlServerCrewRepository : SqlServerRepositoryBase, ICrewRepository
    {
        //=========================================================
        // SQL SERVER CREW REPOSITORY FIELDS
        //=========================================================
        /// <summary>
        /// The columns read for every crew member, joined to the SACCO name and (if assigned) the vehicle plate.
        /// </summary>
        private const string SelectCrew = """
            SELECT c.CrewId, c.FullName, c.NationalIdNumber, c.TelephoneNumber, c.CrewRole,
                   c.SaccoId, s.SaccoName, c.VehicleId, v.RegistrationNumber AS VehicleRegistrationNumber,
                   c.EmploymentDate, c.OperationalStatus
            FROM dbo.CrewMembers c
            INNER JOIN dbo.Saccos s ON s.SaccoId = c.SaccoId
            LEFT JOIN dbo.Vehicles v ON v.VehicleId = c.VehicleId
        """;

        //=========================================================
        // SQL SERVER CREW REPOSITORY CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SqlServerCrewRepository"/> class.
        /// </summary>
        /// <param name="connectionFactory">The factory that creates database connections.</param>
        public SqlServerCrewRepository(DbConnectionFactory connectionFactory)
            : base(connectionFactory)
        {
        }

        //=========================================================
        // SQL SERVER CREW REPOSITORY METHODS
        //=========================================================
        /// <inheritdoc/>
        public IReadOnlyList<CrewMember> Search(CrewSearchCriteria criteria)
        {
            string sql = SelectCrew + """
            WHERE (@SearchPattern IS NULL OR c.FullName LIKE @SearchPattern OR c.NationalIdNumber LIKE @SearchPattern)
              AND (@CrewRole IS NULL OR c.CrewRole = @CrewRole)
              AND (@SaccoId IS NULL OR c.SaccoId = @SaccoId)
              AND (@Status IS NULL OR c.OperationalStatus = @Status)
              AND (@IsAssigned IS NULL
                   OR (@IsAssigned = 1 AND c.VehicleId IS NOT NULL)
                   OR (@IsAssigned = 0 AND c.VehicleId IS NULL))
            ORDER BY c.FullName;
        """;

            return this.Execute("search the crew members", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@SearchPattern", SqlDbType.NVarChar, ToContainsPattern(criteria.SearchText), 110);
                AddParameter(command, "@CrewRole", SqlDbType.NVarChar, criteria.Role?.ToString(), 10);
                AddParameter(command, "@SaccoId", SqlDbType.Int, criteria.SaccoId);
                AddParameter(command, "@Status", SqlDbType.NVarChar, criteria.Status?.ToString(), 10);
                AddParameter(command, "@IsAssigned", SqlDbType.Bit, criteria.IsAssigned);
                return (IReadOnlyList<CrewMember>)ReadAll(command, MapCrewMember);
            });
        }

        /// <inheritdoc/>
        public CrewMember? GetById(int crewId)
        {
            string sql = SelectCrew + " WHERE c.CrewId = @CrewId;";

            return this.Execute("load the crew member", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@CrewId", SqlDbType.Int, crewId);
                return ReadAll(command, MapCrewMember).FirstOrDefault();
            });
        }

        /// <inheritdoc/>
        public bool NationalIdNumberExists(string nationalIdNumber, int? excludeCrewId)
        {
            const string sql = """
                SELECT COUNT(*) FROM dbo.CrewMembers
                WHERE NationalIdNumber = @NationalIdNumber
                  AND (@ExcludeCrewId IS NULL OR CrewId <> @ExcludeCrewId);
            """;

            return this.Execute("check the national ID number", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@NationalIdNumber", SqlDbType.NVarChar, nationalIdNumber, 8);
                AddParameter(command, "@ExcludeCrewId", SqlDbType.Int, excludeCrewId);
                return (int)command.ExecuteScalar() > 0;
            });
        }

        /// <inheritdoc/>
        public int Add(CrewMember crewMember)
        {
            // VehicleId and OperationalStatus are left out so a new crew member is Unassigned and Active
            const string sql = """
                INSERT INTO dbo.CrewMembers
                    (FullName, NationalIdNumber, TelephoneNumber, CrewRole, SaccoId, EmploymentDate)
                VALUES
                    (@FullName, @NationalIdNumber, @TelephoneNumber, @CrewRole, @SaccoId, @EmploymentDate);
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

            return this.Execute("register the crew member", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddDetailParameters(command, crewMember);
                AddParameter(command, "@SaccoId", SqlDbType.Int, crewMember.SaccoId);
                return (int)command.ExecuteScalar();
            });
        }

        /// <inheritdoc/>
        public void Update(CrewMember crewMember)
        {
            // SaccoId is deliberately not updated: it cannot change after registration
            const string sql = """
                UPDATE dbo.CrewMembers
                SET FullName = @FullName,
                    NationalIdNumber = @NationalIdNumber,
                    TelephoneNumber = @TelephoneNumber,
                    CrewRole = @CrewRole,
                    EmploymentDate = @EmploymentDate
                WHERE CrewId = @CrewId;
            """;

            this.Execute("update the crew member", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddDetailParameters(command, crewMember);
                AddParameter(command, "@CrewId", SqlDbType.Int, crewMember.CrewId);
                return command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc/>
        public void UpdateStatusAndAssignment(CrewMember crewMember)
        {
            // Save the status and the vehicle together so deactivating also clears the assignment
            const string sql = """
                UPDATE dbo.CrewMembers
                SET OperationalStatus = @Status,
                    VehicleId = @VehicleId
                WHERE CrewId = @CrewId;
            """;

            this.Execute("save the crew member's status and assignment", connection =>
            {
                using var command = new SqlCommand(sql, connection);
                AddParameter(command, "@Status", SqlDbType.NVarChar, crewMember.Status.ToString(), 10);
                AddParameter(command, "@VehicleId", SqlDbType.Int, crewMember.VehicleId);
                AddParameter(command, "@CrewId", SqlDbType.Int, crewMember.CrewId);
                return command.ExecuteNonQuery();
            });
        }

        /// <summary>
        /// Adds the parameters for the editable crew details, shared by <see cref="Add"/> and <see cref="Update"/>.
        /// </summary>
        /// <param name="command">The command to add the parameters to.</param>
        /// <param name="crewMember">The crew member supplying the values.</param>
        private static void AddDetailParameters(SqlCommand command, CrewMember crewMember)
        {
            AddParameter(command, "@FullName", SqlDbType.NVarChar, crewMember.FullName, 100);
            AddParameter(command, "@NationalIdNumber", SqlDbType.NVarChar, crewMember.NationalIdNumber, 8);
            AddParameter(command, "@TelephoneNumber", SqlDbType.NVarChar, crewMember.TelephoneNumber, 13);
            // Polymorphism: each derived class reports its own role
            AddParameter(command, "@CrewRole", SqlDbType.NVarChar, crewMember.Role.ToString(), 10);
            AddParameter(command, "@EmploymentDate", SqlDbType.Date, crewMember.EmploymentDate);
        }

        /// <summary>
        /// Turns the current row of the reader into a <see cref="Driver"/>, <see cref="Conductor"/> or <see cref="Rider"/>.
        /// </summary>
        /// <param name="reader">A reader positioned on a crew row.</param>
        /// <returns>The crew member object created by the <see cref="CrewMemberFactory"/>.</returns>
        private static CrewMember MapCrewMember(SqlDataReader reader)
        {
            return CrewMemberFactory.Create(
                Enum.Parse<CrewRole>((string)reader["CrewRole"]),
                (int)reader["CrewId"],
                Enum.Parse<OperationalStatus>((string)reader["OperationalStatus"]),
                (string)reader["FullName"],
                (string)reader["NationalIdNumber"],
                (string)reader["TelephoneNumber"],
                (int)reader["SaccoId"],
                (string)reader["SaccoName"],
                reader["VehicleId"] == DBNull.Value ? null : (int)reader["VehicleId"],
                reader["VehicleRegistrationNumber"] == DBNull.Value ? null : (string)reader["VehicleRegistrationNumber"],
                (DateTime)reader["EmploymentDate"]);
        }
    }
}
