using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KTSMS.App.Interfaces;
using KTSMS.App.Services;
using KTSMS.App.ViewModels;

namespace KTSMS.App.Views
{
    /// <summary>
    /// Interaction logic for VehicleView.xaml. The controls are bound to a
    /// <see cref="VehicleViewModel"/>, which holds the data and does the work.
    /// </summary>
    public partial class VehicleView : UserControl
    {
        //=========================================================
        // VEHICLE VIEW CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="VehicleView"/> class.
        /// </summary>
        /// <param name="vehicleService">Business layer for vehicles.</param>
        /// <param name="saccoService">Business layer for SACCOs.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public VehicleView(VehicleService vehicleService, SaccoService saccoService, IStatusReporter status)
        {
            this.InitializeComponent();
            this.ViewModel = new VehicleViewModel(vehicleService, saccoService, status);
            this.DataContext = this.ViewModel;
        }

        //=========================================================
        // VEHICLE VIEW PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the view model the screen's controls are bound to.
        /// </summary>
        public VehicleViewModel ViewModel { get; private set; }

        //=========================================================
        // VEHICLE VIEW EVENT HANDLERS
        //=========================================================
        // Event handling code for the UI buttons
        private void btnSearch_Click(object sender, RoutedEventArgs e) => this.ViewModel.Search();
        private void btnReset_Click(object sender, RoutedEventArgs e) => this.ViewModel.ResetFilters();
        private void btnSave_Click(object sender, RoutedEventArgs e) => this.ViewModel.SaveVehicle();
        private void btnDeactivate_Click(object sender, RoutedEventArgs e) => this.ViewModel.DeactivateVehicle();
        private void btnReactivate_Click(object sender, RoutedEventArgs e) => this.ViewModel.ReactivateVehicle();
        private void btnClear_Click(object sender, RoutedEventArgs e) => this.ViewModel.ClearForm();

        // Code to start a new vehicle and put the cursor in the SACCO list
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            this.ViewModel.PrepareNewVehicle();
            this.cboSacco.Focus();
        }

        // Code to run the search when Enter is pressed in the search box
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                this.ViewModel.Search();
        }

        // Code to keep the selected row visible after the grid is reloaded
        private void dgVehicles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.dgVehicles.SelectedItem != null)
                this.dgVehicles.ScrollIntoView(this.dgVehicles.SelectedItem);
        }
    }
}
