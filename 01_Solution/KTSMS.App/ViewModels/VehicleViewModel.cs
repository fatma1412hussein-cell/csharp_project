using System.Collections.Generic;
using System.Linq;
using KTSMS.App.Enums;
using KTSMS.App.Interfaces;
using KTSMS.App.Models;
using KTSMS.App.Models.Criteria;
using KTSMS.App.Models.Inputs;
using KTSMS.App.Services;
using KTSMS.App.Views;

namespace KTSMS.App.ViewModels
{
    /// <summary>
    /// Represents the data and actions of Screen S4: registering, viewing, editing, searching,
    /// deactivating and reactivating vehicles.
    /// </summary>
    public class VehicleViewModel : ViewModelBase
    {
        //=========================================================
        // VEHICLE VIEW MODEL FIELDS
        //=========================================================
        /// <summary>Business layer for vehicles.</summary>
        private readonly VehicleService _vehicleService;

        /// <summary>Business layer for SACCOs, used to fill the SACCO lists.</summary>
        private readonly SaccoService _saccoService;

        /// <summary>The Active SACCOs offered when registering a vehicle.</summary>
        private IReadOnlyList<Sacco> _activeSaccos = new List<Sacco>();

        /// <summary>The vehicle shown in the form in Edit mode, or <c>null</c> in Add mode.</summary>
        private Vehicle? _editingVehicle;

        private IReadOnlyList<Vehicle> _vehicles = new List<Vehicle>();
        private Vehicle? _selectedVehicle;
        private IReadOnlyList<ComboOption> _saccoFilterOptions = new List<ComboOption>();
        private string _searchText = string.Empty;
        private ComboOption? _selectedSaccoFilter;
        private ComboOption? _selectedCategoryFilter;
        private ComboOption? _selectedStatusFilter;
        private IReadOnlyList<Sacco> _saccoChoices = new List<Sacco>();
        private Sacco? _chosenSacco;
        private ComboOption? _chosenCategory;
        private string _registrationNumber = string.Empty;
        private string _make = string.Empty;
        private string _model = string.Empty;
        private string _yearText = string.Empty;
        private string _seatsText = string.Empty;
        private string _statusText = string.Empty;
        private string _assignedCrewText = string.Empty;
        private string _modeText = string.Empty;
        private bool _isSaccoEnabled;
        private bool _isCategoryEnabled;
        private bool _isSeatsEnabled;
        private bool _canDeactivate;
        private bool _canReactivate;

        //=========================================================
        // VEHICLE VIEW MODEL CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="VehicleViewModel"/> class, fills the lists
        /// and loads the vehicles.
        /// </summary>
        /// <param name="vehicleService">Business layer for vehicles.</param>
        /// <param name="saccoService">Business layer for SACCOs.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public VehicleViewModel(VehicleService vehicleService, SaccoService saccoService, IStatusReporter status)
            : base(status)
        {
            this._vehicleService = vehicleService;
            this._saccoService = saccoService;

            this.CategoryFilterOptions = ComboOption.ForEnum<VehicleCategory>(true, category => category.ToString());
            this.StatusFilterOptions = ComboOption.ForEnum<OperationalStatus>(true, status => status.ToString());

            // The user always chooses the category so the SACCO type rule can be tested
            this.CategoryOptions = ComboOption.ForEnum<VehicleCategory>(false, category => category.ToString());

            ViewHelper.TryRun(() =>
            {
                // The filter lists every SACCO; the form lists only Active SACCOs
                this.SaccoFilterOptions = new[] { new ComboOption("All", null) }
                    .Concat(this._saccoService.GetAll().Select(sacco => new ComboOption(sacco.SaccoName, sacco.SaccoId))).ToList();

                this._activeSaccos = this._saccoService.GetActive();
            }, this.Status);

            this.ResetFilterValues();
            this.SetAddMode();
            this.LoadVehicles(null);
        }

        //=========================================================
        // VEHICLE VIEW MODEL LIST PROPERTIES
        //=========================================================
        /// <summary>Gets or sets the choices of the SACCO filter (every SACCO).</summary>
        public IReadOnlyList<ComboOption> SaccoFilterOptions
        {
            get => this._saccoFilterOptions;
            set => this.SetProperty(ref this._saccoFilterOptions, value, nameof(this.SaccoFilterOptions));
        }

        /// <summary>Gets the choices of the Category filter.</summary>
        public IReadOnlyList<ComboOption> CategoryFilterOptions { get; private set; }

        /// <summary>Gets the choices of the Status filter.</summary>
        public IReadOnlyList<ComboOption> StatusFilterOptions { get; private set; }

        /// <summary>Gets the vehicle categories offered in the form.</summary>
        public IReadOnlyList<ComboOption> CategoryOptions { get; private set; }

        /// <summary>Gets or sets the SACCOs offered in the form.</summary>
        public IReadOnlyList<Sacco> SaccoChoices
        {
            get => this._saccoChoices;
            set => this.SetProperty(ref this._saccoChoices, value, nameof(this.SaccoChoices));
        }

        //=========================================================
        // VEHICLE VIEW MODEL SEARCH AND GRID PROPERTIES
        //=========================================================
        /// <summary>Gets or sets the vehicles shown in the grid with their crew status.</summary>
        public IReadOnlyList<Vehicle> Vehicles
        {
            get => this._vehicles;
            set => this.SetProperty(ref this._vehicles, value, nameof(this.Vehicles));
        }

        /// <summary>
        /// Gets or sets the row selected in the grid. Selecting a row puts the form into Edit mode.
        /// </summary>
        public Vehicle? SelectedVehicle
        {
            get => this._selectedVehicle;
            set
            {
                if (this.SetProperty(ref this._selectedVehicle, value, nameof(this.SelectedVehicle)) && value != null)
                    this.SetEditMode(value);
            }
        }

        /// <summary>Gets or sets the part of the number plate searched for.</summary>
        public string SearchText
        {
            get => this._searchText;
            set => this.SetProperty(ref this._searchText, value, nameof(this.SearchText));
        }

        /// <summary>Gets or sets the selected SACCO filter.</summary>
        public ComboOption? SelectedSaccoFilter
        {
            get => this._selectedSaccoFilter;
            set => this.SetProperty(ref this._selectedSaccoFilter, value, nameof(this.SelectedSaccoFilter));
        }

        /// <summary>Gets or sets the selected Category filter.</summary>
        public ComboOption? SelectedCategoryFilter
        {
            get => this._selectedCategoryFilter;
            set => this.SetProperty(ref this._selectedCategoryFilter, value, nameof(this.SelectedCategoryFilter));
        }

        /// <summary>Gets or sets the selected Status filter.</summary>
        public ComboOption? SelectedStatusFilter
        {
            get => this._selectedStatusFilter;
            set => this.SetProperty(ref this._selectedStatusFilter, value, nameof(this.SelectedStatusFilter));
        }

        //=========================================================
        // VEHICLE VIEW MODEL FORM PROPERTIES
        //=========================================================
        /// <summary>Gets or sets the SACCO chosen in the form.</summary>
        public Sacco? ChosenSacco
        {
            get => this._chosenSacco;
            set => this.SetProperty(ref this._chosenSacco, value, nameof(this.ChosenSacco));
        }

        /// <summary>
        /// Gets or sets the category chosen in the form. The Seats field is enabled only for a Matatu
        /// and is emptied otherwise.
        /// </summary>
        public ComboOption? ChosenCategory
        {
            get => this._chosenCategory;
            set
            {
                if (!this.SetProperty(ref this._chosenCategory, value, nameof(this.ChosenCategory)))
                    return;

                this.IsSeatsEnabled = value?.Value is VehicleCategory.Matatu;
                if (!this.IsSeatsEnabled)
                    this.SeatsText = string.Empty;
            }
        }

        /// <summary>Gets or sets the number plate typed in the form.</summary>
        public string RegistrationNumber
        {
            get => this._registrationNumber;
            set => this.SetProperty(ref this._registrationNumber, value, nameof(this.RegistrationNumber));
        }

        /// <summary>Gets or sets the make typed in the form.</summary>
        public string Make
        {
            get => this._make;
            set => this.SetProperty(ref this._make, value, nameof(this.Make));
        }

        /// <summary>Gets or sets the model typed in the form.</summary>
        public string Model
        {
            get => this._model;
            set => this.SetProperty(ref this._model, value, nameof(this.Model));
        }

        /// <summary>Gets or sets the year of manufacture exactly as typed (checked by the business layer).</summary>
        public string YearText
        {
            get => this._yearText;
            set => this.SetProperty(ref this._yearText, value, nameof(this.YearText));
        }

        /// <summary>Gets or sets the seating capacity exactly as typed (checked by the business layer).</summary>
        public string SeatsText
        {
            get => this._seatsText;
            set => this.SetProperty(ref this._seatsText, value, nameof(this.SeatsText));
        }

        /// <summary>Gets or sets the status and crew status shown (read-only) in the form.</summary>
        public string StatusText
        {
            get => this._statusText;
            set => this.SetProperty(ref this._statusText, value, nameof(this.StatusText));
        }

        /// <summary>Gets or sets the names of the crew assigned to the vehicle.</summary>
        public string AssignedCrewText
        {
            get => this._assignedCrewText;
            set => this.SetProperty(ref this._assignedCrewText, value, nameof(this.AssignedCrewText));
        }

        /// <summary>Gets or sets the line that says whether the form is in Add or Edit mode.</summary>
        public string ModeText
        {
            get => this._modeText;
            set => this.SetProperty(ref this._modeText, value, nameof(this.ModeText));
        }

        /// <summary>Gets or sets a value indicating whether the SACCO can be chosen (Add mode only).</summary>
        public bool IsSaccoEnabled
        {
            get => this._isSaccoEnabled;
            set => this.SetProperty(ref this._isSaccoEnabled, value, nameof(this.IsSaccoEnabled));
        }

        /// <summary>Gets or sets a value indicating whether the category can be chosen (Add mode only).</summary>
        public bool IsCategoryEnabled
        {
            get => this._isCategoryEnabled;
            set => this.SetProperty(ref this._isCategoryEnabled, value, nameof(this.IsCategoryEnabled));
        }

        /// <summary>Gets or sets a value indicating whether the Seats field is enabled (Matatus only).</summary>
        public bool IsSeatsEnabled
        {
            get => this._isSeatsEnabled;
            set => this.SetProperty(ref this._isSeatsEnabled, value, nameof(this.IsSeatsEnabled));
        }

        /// <summary>Gets or sets a value indicating whether the Deactivate button is enabled.</summary>
        public bool CanDeactivate
        {
            get => this._canDeactivate;
            set => this.SetProperty(ref this._canDeactivate, value, nameof(this.CanDeactivate));
        }

        /// <summary>Gets or sets a value indicating whether the Reactivate button is enabled.</summary>
        public bool CanReactivate
        {
            get => this._canReactivate;
            set => this.SetProperty(ref this._canReactivate, value, nameof(this.CanReactivate));
        }

        //=========================================================
        // VEHICLE VIEW MODEL ACTIONS (called by the screen's buttons)
        //=========================================================
        /// <summary>
        /// Runs the search with the current criteria.
        /// </summary>
        public void Search() => this.LoadVehicles(this._editingVehicle?.VehicleId);

        /// <summary>
        /// Clears every search criterion and shows all vehicles again.
        /// </summary>
        public void ResetFilters()
        {
            this.ResetFilterValues();
            this.LoadVehicles(this._editingVehicle?.VehicleId);
        }

        /// <summary>
        /// Starts entering a new vehicle.
        /// </summary>
        public void PrepareNewVehicle()
        {
            this.SetAddMode();
            this.Status.ReportStatus("Enter the details of the new vehicle.");
        }

        /// <summary>
        /// Clears the form (Add mode) or discards unsaved changes (Edit mode).
        /// </summary>
        public void ClearForm()
        {
            if (this._editingVehicle != null)
            {
                this.ShowInForm(this._editingVehicle);
                this.Status.ReportStatus("Unsaved changes were discarded.");
            }
            else
            {
                this.ClearFields();
                this.Status.ReportStatus("Form cleared.");
            }
        }

        /// <summary>
        /// Registers a new vehicle in Add mode or saves the changes in Edit mode.
        /// </summary>
        public void SaveVehicle()
        {
            VehicleInput input = this.ReadForm();
            Vehicle? saved = null;
            Vehicle? editing = this._editingVehicle;

            bool succeeded = ViewHelper.TryRun(() =>
            {
                saved = editing == null
                    ? this._vehicleService.Register(input)
                    : this._vehicleService.Update(editing.VehicleId, input);
            }, this.Status);

            if (!succeeded || saved == null)
                return;

            this.LoadVehicles(saved.VehicleId);
            ViewHelper.ShowSuccess(editing == null
                ? $"{saved.Category} {saved.RegistrationNumber} was registered successfully under {saved.SaccoName}. Crew status: {saved.CrewStatus}."
                : $"Vehicle {saved.RegistrationNumber} was updated successfully.", this.Status);
        }

        /// <summary>
        /// Deactivates the selected vehicle after a Yes/No confirmation.
        /// </summary>
        public void DeactivateVehicle()
        {
            if (this._editingVehicle == null)
                return;

            Vehicle vehicle = this._editingVehicle;
            if (!ViewHelper.Confirm($"Are you sure you want to deactivate {vehicle.DisplayName} ({vehicle.SaccoName})?\n\n"
                + "The record will be kept in the database and can be reactivated later."))
            {
                this.Status.ReportStatus("Deactivation cancelled. Nothing was changed.");
                return;
            }

            if (ViewHelper.TryRun(() => this._vehicleService.Deactivate(vehicle.VehicleId), this.Status))
            {
                this.LoadVehicles(vehicle.VehicleId);
                ViewHelper.ShowSuccess($"Vehicle {vehicle.RegistrationNumber} was deactivated. The record has been kept.", this.Status);
            }
        }

        /// <summary>
        /// Reactivates the selected vehicle.
        /// </summary>
        public void ReactivateVehicle()
        {
            if (this._editingVehicle == null)
                return;

            Vehicle vehicle = this._editingVehicle;
            if (ViewHelper.TryRun(() => this._vehicleService.Reactivate(vehicle.VehicleId), this.Status))
            {
                this.LoadVehicles(vehicle.VehicleId);
                ViewHelper.ShowSuccess($"Vehicle {vehicle.RegistrationNumber} was reactivated and is now Active.", this.Status);
            }
        }

        //=========================================================
        // VEHICLE VIEW MODEL HELPER METHODS
        //=========================================================
        /// <summary>
        /// Loads the vehicles that match the current search criteria from the database.
        /// </summary>
        /// <param name="vehicleIdToSelect">A vehicle to select after loading, or <c>null</c>.</param>
        private void LoadVehicles(int? vehicleIdToSelect)
        {
            VehicleSearchCriteria criteria = new VehicleSearchCriteria
            {
                RegistrationText = this.SearchText,
                SaccoId = this.SelectedSaccoFilter?.Value as int?,
                Category = this.SelectedCategoryFilter?.Value as VehicleCategory?,
                Status = this.SelectedStatusFilter?.Value as OperationalStatus?
            };

            bool loaded = ViewHelper.TryRun(() =>
            {
                this.Vehicles = this._vehicleService.Search(criteria);
                this.ReportResultCount(this.Vehicles.Count, "vehicle(s)");
            }, this.Status);

            if (!loaded)
                return;

            Vehicle? match = this.Vehicles.FirstOrDefault(vehicle => vehicle.VehicleId == vehicleIdToSelect);

            if (match != null)
            {
                this._selectedVehicle = null;   // so that selecting the reloaded row always refreshes the form
                this.SelectedVehicle = match;
            }
            else if (this._editingVehicle != null)
            {
                this.SetAddMode();
            }
        }

        /// <summary>
        /// Puts the form into Add mode: SACCO and category enabled, status buttons disabled.
        /// </summary>
        private void SetAddMode()
        {
            this._editingVehicle = null;
            this.SelectedVehicle = null;
            this.SaccoChoices = this._activeSaccos;
            this.ClearFields();
            this.IsSaccoEnabled = true;
            this.IsCategoryEnabled = true;
            this.StatusText = "Active (new record)";
            this.AssignedCrewText = "-";
            this.ModeText = "Add mode - enter a new vehicle and click Save";
            this.CanDeactivate = false;
            this.CanReactivate = false;
        }

        /// <summary>
        /// Puts the form into Edit mode for the selected vehicle. SACCO and category are disabled.
        /// </summary>
        /// <param name="vehicle">The vehicle to edit.</param>
        private void SetEditMode(Vehicle vehicle)
        {
            this._editingVehicle = vehicle;

            // Add the vehicle's SACCO to the list if it is Inactive so it can still be shown
            List<Sacco> saccoChoices = new List<Sacco>(this._activeSaccos);
            if (!saccoChoices.Exists(sacco => sacco.SaccoId == vehicle.SaccoId))
                ViewHelper.TryRun(() => saccoChoices.Add(this._saccoService.GetById(vehicle.SaccoId)), this.Status);
            this.SaccoChoices = saccoChoices;

            this.ShowInForm(vehicle);
            this.IsSaccoEnabled = false;
            this.IsCategoryEnabled = false;
            this.ModeText = $"Edit mode - vehicle ID {vehicle.VehicleId}";
            this.CanDeactivate = vehicle.IsActive;
            this.CanReactivate = !vehicle.IsActive;
        }

        /// <summary>
        /// Copies a vehicle's details into the form.
        /// </summary>
        /// <param name="vehicle">The vehicle to show.</param>
        private void ShowInForm(Vehicle vehicle)
        {
            Sacco? vehicleSacco = this.SaccoChoices.FirstOrDefault(sacco => sacco.SaccoId == vehicle.SaccoId);

            this.ChosenSacco = vehicleSacco;
            this.ChosenCategory = FindOption(this.CategoryOptions, vehicle.Category);
            this.RegistrationNumber = vehicle.RegistrationNumber;
            this.Make = vehicle.Make;
            this.Model = vehicle.Model;
            this.YearText = vehicle.YearOfManufacture.ToString();
            this.SeatsText = vehicle.SeatingCapacity?.ToString() ?? string.Empty;
            this.StatusText = $"{vehicle.Status}  -  Crew: {vehicle.CrewStatus}";
            this.AssignedCrewText = vehicle.AssignedCrewSummary;
        }

        /// <summary>
        /// Empties every input field in the form.
        /// </summary>
        private void ClearFields()
        {
            this.ChosenSacco = null;
            this.ChosenCategory = null;
            this.RegistrationNumber = string.Empty;
            this.Make = string.Empty;
            this.Model = string.Empty;
            this.YearText = string.Empty;
            this.SeatsText = string.Empty;
        }

        /// <summary>
        /// Copies the form's values into a <see cref="VehicleInput"/> for the business layer.
        /// </summary>
        /// <returns>The values entered by the user.</returns>
        private VehicleInput ReadForm()
        {
            return new VehicleInput
            {
                SaccoId = this.ChosenSacco?.SaccoId,
                Category = this.ChosenCategory?.Value as VehicleCategory?,
                RegistrationNumber = this.RegistrationNumber,
                Make = this.Make,
                Model = this.Model,
                YearOfManufactureText = this.YearText,
                SeatingCapacityText = this.SeatsText
            };
        }

        /// <summary>
        /// Sets every filter back to "All" and empties the search box.
        /// </summary>
        private void ResetFilterValues()
        {
            this.SearchText = string.Empty;
            this.SelectedSaccoFilter = this.SaccoFilterOptions.Count > 0 ? this.SaccoFilterOptions[0] : null;
            this.SelectedCategoryFilter = this.CategoryFilterOptions[0];
            this.SelectedStatusFilter = this.StatusFilterOptions[0];
        }
    }
}
