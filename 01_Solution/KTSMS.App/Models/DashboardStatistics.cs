namespace KTSMS.App.Models
{
    /// <summary>
    /// The figures shown on the dashboard. Every figure is calculated by SQL Server.
    /// </summary>
    public class DashboardStatistics
    {
        /// <summary>Gets the total number of SACCOs, Active and Inactive.</summary>
        public int TotalSaccos { get; init; }

        /// <summary>Gets the total number of Matatu SACCOs.</summary>
        public int MatatuSaccos { get; init; }

        /// <summary>Gets the total number of Boda Boda SACCOs.</summary>
        public int BodaBodaSaccos { get; init; }

        /// <summary>Gets the number of Active SACCOs.</summary>
        public int ActiveSaccos { get; init; }

        /// <summary>Gets the number of Inactive SACCOs.</summary>
        public int InactiveSaccos { get; init; }

        /// <summary>Gets the total number of registered vehicles, Active and Inactive.</summary>
        public int TotalVehicles { get; init; }

        /// <summary>Gets the total number of registered crew members, Active and Inactive.</summary>
        public int TotalCrewMembers { get; init; }

        /// <summary>Gets the number of Matatu vehicles.</summary>
        public int MatatuVehicles { get; init; }

        /// <summary>Gets the number of motorcycles.</summary>
        public int Motorcycles { get; init; }

        /// <summary>Gets the number of Drivers.</summary>
        public int Drivers { get; init; }

        /// <summary>Gets the number of Conductors.</summary>
        public int Conductors { get; init; }

        /// <summary>Gets the number of Riders.</summary>
        public int Riders { get; init; }

        /// <summary>Gets the number of Active vehicles whose crew status is Incomplete.</summary>
        public int IncompleteVehicles { get; init; }
    }
}
