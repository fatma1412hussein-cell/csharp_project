using System;
using System.Windows;
using KTSMS.App.Interfaces;
using KTSMS.App.Services;

namespace KTSMS.App.Views
{
    /// <summary>
    /// The main window: navigation on the left, the selected screen on the right and a status bar at the bottom.
    /// </summary>
    public partial class MainWindow : Window, IStatusReporter
    {
        //=========================================================
        // MAIN WINDOW FIELDS
        //=========================================================
        /// <summary>Business layer for the dashboard.</summary>
        private readonly DashboardService _dashboardService;

        /// <summary>Business layer for SACCOs.</summary>
        private readonly SaccoService _saccoService;

        /// <summary>Business layer for vehicles.</summary>
        private readonly VehicleService _vehicleService;

        /// <summary>Business layer for crew members.</summary>
        private readonly CrewService _crewService;

        //=========================================================
        // MAIN WINDOW CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises the main window with the services that the module screens need.
        /// </summary>
        /// <param name="dashboardService">Business layer for the dashboard.</param>
        /// <param name="saccoService">Business layer for SACCOs.</param>
        /// <param name="vehicleService">Business layer for vehicles.</param>
        /// <param name="crewService">Business layer for crew members.</param>
        public MainWindow(DashboardService dashboardService, SaccoService saccoService,
            VehicleService vehicleService, CrewService crewService)
        {
            this._dashboardService = dashboardService;
            this._saccoService = saccoService;
            this._vehicleService = vehicleService;
            this._crewService = crewService;

            this.InitializeComponent();

            this.txtToday.Text = DateTime.Today.ToString("dddd dd MMMM yyyy");

            // Open on the dashboard; checking the item raises NavigationItem_Checked
            this.rbDashboard.IsChecked = true;
        }

        //=========================================================
        // MAIN WINDOW METHODS
        //=========================================================
        /// <inheritdoc/>
        public void ReportStatus(string message)
        {
            this.txtStatusMessage.Text = $"{DateTime.Now:HH:mm}  {message}";
        }

        /// <summary>
        /// Shows the screen that matches the navigation item the user selected. A new screen is
        /// created each time so its data is always freshly loaded from the database.
        /// </summary>
        /// <param name="sender">The navigation RadioButton that was checked.</param>
        /// <param name="e">Event data.</param>
        private void NavigationItem_Checked(object sender, RoutedEventArgs e)
        {
            if (sender == this.rbDashboard)
                this.ccContent.Content = new DashboardView(this._dashboardService, this);
            else if (sender == this.rbSaccos)
                this.ccContent.Content = new SaccoView(this._saccoService, this);
            else if (sender == this.rbVehicles)
                this.ccContent.Content = new VehicleView(this._vehicleService, this._saccoService, this);
            else if (sender == this.rbCrew)
                this.ccContent.Content = new CrewView(this._crewService, this._saccoService, this);
        }

        /// <summary>
        /// Closes the application after the user confirms.
        /// </summary>
        /// <param name="sender">The Exit button.</param>
        /// <param name="e">Event data.</param>
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            if (ViewHelper.Confirm("Are you sure you want to exit KTSMS?"))
                Application.Current.Shutdown();
        }
    }
}
