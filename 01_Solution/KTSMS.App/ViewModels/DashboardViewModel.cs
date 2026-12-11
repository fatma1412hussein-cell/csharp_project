using System;
using KTSMS.App.Interfaces;
using KTSMS.App.Models;
using KTSMS.App.Services;
using KTSMS.App.Views;

namespace KTSMS.App.ViewModels
{
    /// <summary>
    /// Represents the data and actions of Screen S2, the dashboard.
    /// </summary>
    public class DashboardViewModel : ViewModelBase
    {
        //=========================================================
        // DASHBOARD VIEW MODEL FIELDS
        //=========================================================
        /// <summary>Business layer for the dashboard.</summary>
        private readonly DashboardService _dashboardService;

        /// <summary>Backing field for <see cref="Statistics"/>.</summary>
        private DashboardStatistics? _statistics;

        /// <summary>Backing field for <see cref="LastRefreshedText"/>.</summary>
        private string _lastRefreshedText = string.Empty;

        //=========================================================
        // DASHBOARD VIEW MODEL CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="DashboardViewModel"/> class and loads the figures.
        /// </summary>
        /// <param name="dashboardService">Business layer for the dashboard.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public DashboardViewModel(DashboardService dashboardService, IStatusReporter status)
            : base(status)
        {
            this._dashboardService = dashboardService;
            this.LoadData();
        }

        //=========================================================
        // DASHBOARD VIEW MODEL PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets or sets the latest figures, or <c>null</c> before they have been loaded.
        /// </summary>
        public DashboardStatistics? Statistics
        {
            get => this._statistics;
            set => this.SetProperty(ref this._statistics, value, nameof(this.Statistics));
        }

        /// <summary>
        /// Gets or sets the line that says when the figures were last calculated.
        /// </summary>
        public string LastRefreshedText
        {
            get => this._lastRefreshedText;
            set => this.SetProperty(ref this._lastRefreshedText, value, nameof(this.LastRefreshedText));
        }

        //=========================================================
        // DASHBOARD VIEW MODEL METHODS
        //=========================================================
        /// <summary>
        /// Asks the business layer for the latest figures. No figure is hard-coded.
        /// </summary>
        public void LoadData()
        {
            ViewHelper.TryRun(() =>
            {
                this.Statistics = this._dashboardService.GetStatistics();
                this.LastRefreshedText = $"Figures calculated by SQL Server at {DateTime.Now:HH:mm:ss}.";
                this.Status.ReportStatus("Dashboard figures refreshed.");
            }, this.Status);
        }
    }
}
