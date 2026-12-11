using System;
using KTSMS.App.Interfaces;
using KTSMS.App.Models;

namespace KTSMS.App.Services
{
    /// <summary>
    /// Business layer for Module D (Dashboard).
    /// </summary>
    public class DashboardService
    {
        //=========================================================
        // DASHBOARD SERVICE FIELDS
        //=========================================================
        /// <summary>The dashboard data store.</summary>
        private readonly IDashboardRepository _dashboardRepository;

        //=========================================================
        // DASHBOARD SERVICE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="DashboardService"/> class.
        /// </summary>
        /// <param name="dashboardRepository">The dashboard data store.</param>
        public DashboardService(IDashboardRepository dashboardRepository)
        {
            this._dashboardRepository = dashboardRepository ?? throw new ArgumentNullException(nameof(dashboardRepository));
        }

        //=========================================================
        // DASHBOARD SERVICE METHODS
        //=========================================================
        /// <summary>
        /// Gets the latest dashboard figures. They are recalculated by SQL Server on every call,
        /// so nothing is cached or hard-coded.
        /// </summary>
        /// <returns>The current figures.</returns>
        public DashboardStatistics GetStatistics()
        {
            return this._dashboardRepository.GetStatistics();
        }
    }
}
