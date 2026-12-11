using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KTSMS.App.Interfaces;
using KTSMS.App.Services;
using KTSMS.App.ViewModels;

namespace KTSMS.App.Views
{
    /// <summary>
    /// Interaction logic for CrewView.xaml. The controls are bound to a
    /// <see cref="CrewViewModel"/>, which holds the data and does the work.
    /// </summary>
    public partial class CrewView : UserControl
    {
        //=========================================================
        // CREW VIEW CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="CrewView"/> class.
        /// </summary>
        /// <param name="crewService">Business layer for crew members.</param>
        /// <param name="saccoService">Business layer for SACCOs.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public CrewView(CrewService crewService, SaccoService saccoService, IStatusReporter status)
        {
            this.InitializeComponent();
            this.ViewModel = new CrewViewModel(crewService, saccoService, status);
            this.DataContext = this.ViewModel;
        }

        //=========================================================
        // CREW VIEW PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the view model the screen's controls are bound to.
        /// </summary>
        public CrewViewModel ViewModel { get; private set; }

        //=========================================================
        // CREW VIEW EVENT HANDLERS
        //=========================================================
        // Event handling code for the UI buttons
        private void btnSearch_Click(object sender, RoutedEventArgs e) => this.ViewModel.Search();
        private void btnReset_Click(object sender, RoutedEventArgs e) => this.ViewModel.ResetFilters();
        private void btnSave_Click(object sender, RoutedEventArgs e) => this.ViewModel.SaveCrewMember();
        private void btnDeactivate_Click(object sender, RoutedEventArgs e) => this.ViewModel.DeactivateCrewMember();
        private void btnReactivate_Click(object sender, RoutedEventArgs e) => this.ViewModel.ReactivateCrewMember();
        private void btnClear_Click(object sender, RoutedEventArgs e) => this.ViewModel.ClearForm();
        private void btnAssign_Click(object sender, RoutedEventArgs e) => this.ViewModel.AssignCrewMember();
        private void btnUnassign_Click(object sender, RoutedEventArgs e) => this.ViewModel.UnassignCrewMember();

        // Code to start a new crew member and put the cursor in the SACCO list
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            this.ViewModel.PrepareNewCrewMember();
            this.cboSacco.Focus();
        }

        // Code to run the search when Enter is pressed in the search box
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                this.ViewModel.Search();
        }

        // Code to keep the selected row visible after the grid is reloaded
        private void dgCrew_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.dgCrew.SelectedItem != null)
                this.dgCrew.ScrollIntoView(this.dgCrew.SelectedItem);
        }
    }
}
