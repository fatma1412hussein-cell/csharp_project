using System.Windows;
using System.Windows.Controls;
using KTSMS.App.Interfaces;
using KTSMS.App.Services;
using KTSMS.App.ViewModels;

namespace KTSMS.App.Views
{
    /// <summary>
    /// Interaction logic for DashboardView.xaml. The figures are bound to a
    /// <see cref="DashboardViewModel"/>.
    /// </summary>
    public partial class DashboardView : UserControl
    {
        //=========================================================
        // DASHBOARD VIEW CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="DashboardView"/> class.
        /// </summary>
        /// <param name="dashboardService">Business layer for the dashboard.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public DashboardView(DashboardService dashboardService, IStatusReporter status)
        {
            this.InitializeComponent();
            this.ViewModel = new DashboardViewModel(dashboardService, status);
            this.DataContext = this.ViewModel;
        }

        //=========================================================
        // DASHBOARD VIEW PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the view model the screen's controls are bound to.
        /// </summary>
        public DashboardViewModel ViewModel { get; private set; }

        //=========================================================
        // DASHBOARD VIEW EVENT HANDLERS
        //=========================================================
        // Event handling code for the Refresh button
        private void btnRefresh_Click(object sender, RoutedEventArgs e) => this.ViewModel.LoadData();
    }
}
