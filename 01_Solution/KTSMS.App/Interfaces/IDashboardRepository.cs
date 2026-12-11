using KTSMS.App.Models;

namespace KTSMS.App.Interfaces
{
    /// <summary>
    /// Data access contract for the dashboard figures.
    /// </summary>
    public interface IDashboardRepository
    {
        /// <summary>
        /// Calculates every dashboard figure in the database using aggregate queries.
        /// </summary>
        /// <returns>The current figures.</returns>
        DashboardStatistics GetStatistics();
    }
}
