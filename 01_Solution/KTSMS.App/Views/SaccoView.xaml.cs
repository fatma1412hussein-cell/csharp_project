using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KTSMS.App.Interfaces;
using KTSMS.App.Services;
using KTSMS.App.ViewModels;

namespace KTSMS.App.Views
{
    /// <summary>
    /// Interaction logic for SaccoView.xaml. The controls are bound to a
    /// <see cref="SaccoViewModel"/>, which holds the data and does the work.
    /// </summary>
    public partial class SaccoView : UserControl
    {
        //=========================================================
        // SACCO VIEW CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SaccoView"/> class.
        /// </summary>
        /// <param name="saccoService">Business layer for SACCOs.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public SaccoView(SaccoService saccoService, IStatusReporter status)
        {
            this.InitializeComponent();
            this.ViewModel = new SaccoViewModel(saccoService, status);
            this.DataContext = this.ViewModel;
        }

        //=========================================================
        // SACCO VIEW PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets the view model the screen's controls are bound to.
        /// </summary>
        public SaccoViewModel ViewModel { get; private set; }

        //=========================================================
        // SACCO VIEW EVENT HANDLERS
        //=========================================================
        // Event handling code for the UI buttons
        private void btnSearch_Click(object sender, RoutedEventArgs e) => this.ViewModel.Search();
        private void btnReset_Click(object sender, RoutedEventArgs e) => this.ViewModel.ResetFilters();
        private void btnSave_Click(object sender, RoutedEventArgs e) => this.ViewModel.SaveSacco();
        private void btnDeactivate_Click(object sender, RoutedEventArgs e) => this.ViewModel.DeactivateSacco();
        private void btnReactivate_Click(object sender, RoutedEventArgs e) => this.ViewModel.ReactivateSacco();
        private void btnClear_Click(object sender, RoutedEventArgs e) => this.ViewModel.ClearForm();

        // Code to start a new SACCO and put the cursor in the Name box
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            this.ViewModel.PrepareNewSacco();
            this.txtName.Focus();
        }

        // Code to run the search when Enter is pressed in the search box
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                this.ViewModel.Search();
        }

        // Code to keep the selected row visible after the grid is reloaded
        private void dgSaccos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.dgSaccos.SelectedItem != null)
                this.dgSaccos.ScrollIntoView(this.dgSaccos.SelectedItem);
        }
    }
}
