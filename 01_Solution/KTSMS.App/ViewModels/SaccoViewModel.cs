using System;
using System.Collections.Generic;
using System.Linq;
using KTSMS.App.Enums;
using KTSMS.App.Helpers;
using KTSMS.App.Interfaces;
using KTSMS.App.Models;
using KTSMS.App.Models.Criteria;
using KTSMS.App.Models.Inputs;
using KTSMS.App.Services;
using KTSMS.App.Views;

namespace KTSMS.App.ViewModels
{
    /// <summary>
    /// Represents the data and actions of the SACCO screen.
    /// </summary>
    public class SaccoViewModel : ViewModelBase
    {
        //=========================================================
        // SACCO VIEW MODEL FIELDS
        //=========================================================
        private readonly SaccoService _saccoService;
        private Sacco? _editingSacco;
        private IReadOnlyList<Sacco> _saccos = new List<Sacco>();
        private Sacco? _selectedSacco;
        private string _saccoName = string.Empty;
        private string _registrationNumber = string.Empty;
        private ComboOption? _selectedType;
        private string? _county;
        private string _physicalAddress = string.Empty;
        private string _telephoneNumber = string.Empty;
        private DateTime? _registrationDate;
        private string _searchText = string.Empty;
        private ComboOption? _selectedTypeFilter;
        private ComboOption? _selectedStatusFilter;
        private ComboOption? _selectedCountyFilter;
        private string _statusText = string.Empty;
        private string _modeText = string.Empty;
        private bool _isTypeEnabled;
        private bool _canDeactivate;
        private bool _canReactivate;

        //=========================================================
        // SACCO VIEW MODEL CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SaccoViewModel"/> class and loads the SACCOs.
        /// </summary>
        /// <param name="saccoService">The SACCO business layer.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public SaccoViewModel(SaccoService saccoService, IStatusReporter status)
            : base(status)
        {
            this._saccoService = saccoService;

            // The filters start with "All"; the form's lists do not
            this.TypeFilterOptions = ComboOption.ForEnum<SaccoType>(true, type => type.ToDisplayName());
            this.StatusFilterOptions = ComboOption.ForEnum<OperationalStatus>(true, status => status.ToString());
            this.CountyFilterOptions = new[] { new ComboOption("All", null) }
                .Concat(KenyanCounties.All.Select(county => new ComboOption(county, county))).ToList();
            this.TypeOptions = ComboOption.ForEnum<SaccoType>(false, type => type.ToDisplayName());
            this.Counties = KenyanCounties.All;

            this.ResetFilterValues();
            this.SetAddMode();
            this.LoadSaccos(null);
        }

        //=========================================================
        // SACCO VIEW MODEL PROPERTIES
        //=========================================================
        /// <summary>Gets the choices of the Type filter.</summary>
        public IReadOnlyList<ComboOption> TypeFilterOptions { get; private set; }

        /// <summary>Gets the choices of the Status filter.</summary>
        public IReadOnlyList<ComboOption> StatusFilterOptions { get; private set; }

        /// <summary>Gets the choices of the County filter.</summary>
        public IReadOnlyList<ComboOption> CountyFilterOptions { get; private set; }

        /// <summary>Gets the SACCO types offered in the form.</summary>
        public IReadOnlyList<ComboOption> TypeOptions { get; private set; }

        /// <summary>Gets the counties offered in the form.</summary>
        public IReadOnlyList<string> Counties { get; private set; }

        /// <summary>Gets or sets the SACCOs shown in the grid.</summary>
        public IReadOnlyList<Sacco> Saccos
        {
            get => this._saccos;
            set => this.SetProperty(ref this._saccos, value, nameof(this.Saccos));
        }

        /// <summary>Gets or sets the row selected in the grid; selecting a row shows it in the form.</summary>
        public Sacco? SelectedSacco
        {
            get => this._selectedSacco;
            set
            {
                if (this.SetProperty(ref this._selectedSacco, value, nameof(this.SelectedSacco)) && value != null)
                    this.SetEditMode(value);
            }
        }

        /// <summary>Gets or sets the SACCO name.</summary>
        public string SaccoName
        {
            get => this._saccoName;
            set => this.SetProperty(ref this._saccoName, value, nameof(this.SaccoName));
        }

        /// <summary>Gets or sets the registration number.</summary>
        public string RegistrationNumber
        {
            get => this._registrationNumber;
            set => this.SetProperty(ref this._registrationNumber, value, nameof(this.RegistrationNumber));
        }

        /// <summary>Gets or sets the SACCO type chosen in the form.</summary>
        public ComboOption? SelectedType
        {
            get => this._selectedType;
            set => this.SetProperty(ref this._selectedType, value, nameof(this.SelectedType));
        }

        /// <summary>Gets or sets the county chosen in the form.</summary>
        public string? County
        {
            get => this._county;
            set => this.SetProperty(ref this._county, value, nameof(this.County));
        }

        /// <summary>Gets or sets the physical address.</summary>
        public string PhysicalAddress
        {
            get => this._physicalAddress;
            set => this.SetProperty(ref this._physicalAddress, value, nameof(this.PhysicalAddress));
        }

        /// <summary>Gets or sets the telephone number.</summary>
        public string TelephoneNumber
        {
            get => this._telephoneNumber;
            set => this.SetProperty(ref this._telephoneNumber, value, nameof(this.TelephoneNumber));
        }

        /// <summary>Gets or sets the registration date.</summary>
        public DateTime? RegistrationDate
        {
            get => this._registrationDate;
            set => this.SetProperty(ref this._registrationDate, value, nameof(this.RegistrationDate));
        }

        /// <summary>Gets or sets the text searched for in the SACCO name and registration number.</summary>
        public string SearchText
        {
            get => this._searchText;
            set => this.SetProperty(ref this._searchText, value, nameof(this.SearchText));
        }

        /// <summary>Gets or sets the selected Type filter.</summary>
        public ComboOption? SelectedTypeFilter
        {
            get => this._selectedTypeFilter;
            set => this.SetProperty(ref this._selectedTypeFilter, value, nameof(this.SelectedTypeFilter));
        }

        /// <summary>Gets or sets the selected Status filter.</summary>
        public ComboOption? SelectedStatusFilter
        {
            get => this._selectedStatusFilter;
            set => this.SetProperty(ref this._selectedStatusFilter, value, nameof(this.SelectedStatusFilter));
        }

        /// <summary>Gets or sets the selected County filter.</summary>
        public ComboOption? SelectedCountyFilter
        {
            get => this._selectedCountyFilter;
            set => this.SetProperty(ref this._selectedCountyFilter, value, nameof(this.SelectedCountyFilter));
        }

        /// <summary>Gets or sets the status shown in the form.</summary>
        public string StatusText
        {
            get => this._statusText;
            set => this.SetProperty(ref this._statusText, value, nameof(this.StatusText));
        }

        /// <summary>Gets or sets the text that says whether the form is in Add or Edit mode.</summary>
        public string ModeText
        {
            get => this._modeText;
            set => this.SetProperty(ref this._modeText, value, nameof(this.ModeText));
        }

        /// <summary>Gets or sets a value indicating whether the SACCO type can be chosen (Add mode only).</summary>
        public bool IsTypeEnabled
        {
            get => this._isTypeEnabled;
            set => this.SetProperty(ref this._isTypeEnabled, value, nameof(this.IsTypeEnabled));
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
        // SACCO VIEW MODEL METHODS
        //=========================================================
        /// <summary>Runs the search with the current filters.</summary>
        public void Search() => this.LoadSaccos(this._editingSacco?.SaccoId);

        /// <summary>Clears the filters and shows all SACCOs again.</summary>
        public void ResetFilters()
        {
            this.ResetFilterValues();
            this.LoadSaccos(this._editingSacco?.SaccoId);
        }

        /// <summary>Gets the form ready for a new SACCO.</summary>
        public void PrepareNewSacco()
        {
            this.SetAddMode();
            this.Status.ReportStatus("Enter the details of the new SACCO.");
        }

        /// <summary>Empties the form, or in Edit mode shows the saved values again.</summary>
        public void ClearForm()
        {
            if (this._editingSacco == null)
                this.ClearFields();
            else
                this.ShowInForm(this._editingSacco);
            this.Status.ReportStatus(this._editingSacco == null ? "Form cleared." : "Unsaved changes were discarded.");
        }

        /// <summary>Registers a new SACCO in Add mode or saves the changes in Edit mode.</summary>
        public void SaveSacco()
        {
            Sacco? editing = this._editingSacco;
            Sacco? saved = null;

            if (!ViewHelper.TryRun(() => saved = editing == null
                    ? this._saccoService.Register(this.ReadForm())
                    : this._saccoService.Update(editing.SaccoId, this.ReadForm()), this.Status) || saved == null)
                return;

            this.LoadSaccos(saved.SaccoId);
            ViewHelper.ShowSuccess(editing == null
                ? $"{saved.TypeDisplayName} SACCO '{saved.SaccoName}' ({saved.RegistrationNumber}) was registered successfully as Active."
                : $"SACCO '{saved.SaccoName}' ({saved.RegistrationNumber}) was updated successfully.", this.Status);
        }

        /// <summary>Deactivates the selected SACCO after the user confirms.</summary>
        public void DeactivateSacco()
        {
            Sacco? sacco = this._editingSacco;
            if (sacco == null)
                return;

            if (!ViewHelper.Confirm($"Are you sure you want to deactivate {sacco.DisplayName}?\n\nThe record will be kept and can be reactivated later."))
            {
                this.Status.ReportStatus("Deactivation cancelled. Nothing was changed.");
                return;
            }

            if (ViewHelper.TryRun(() => this._saccoService.Deactivate(sacco.SaccoId), this.Status))
            {
                this.LoadSaccos(sacco.SaccoId);
                ViewHelper.ShowSuccess($"SACCO '{sacco.SaccoName}' was deactivated. The record has been kept.", this.Status);
            }
        }

        /// <summary>Reactivates the selected SACCO.</summary>
        public void ReactivateSacco()
        {
            Sacco? sacco = this._editingSacco;
            if (sacco != null && ViewHelper.TryRun(() => this._saccoService.Reactivate(sacco.SaccoId), this.Status))
            {
                this.LoadSaccos(sacco.SaccoId);
                ViewHelper.ShowSuccess($"SACCO '{sacco.SaccoName}' was reactivated and is now Active.", this.Status);
            }
        }

        // Method to load the SACCOs that match the filters and re-select the given SACCO
        private void LoadSaccos(int? saccoIdToSelect)
        {
            SaccoSearchCriteria criteria = new SaccoSearchCriteria
            {
                SearchText = this.SearchText,
                SaccoType = this.SelectedTypeFilter?.Value as SaccoType?,
                Status = this.SelectedStatusFilter?.Value as OperationalStatus?,
                County = this.SelectedCountyFilter?.Value as string
            };

            if (!ViewHelper.TryRun(() => this.Saccos = this._saccoService.Search(criteria), this.Status))
                return;

            this.ReportResultCount(this.Saccos.Count, "SACCO(s)");
            Sacco? match = this.Saccos.FirstOrDefault(sacco => sacco.SaccoId == saccoIdToSelect);
            if (match != null)
            {
                this._selectedSacco = null;   // so that the reloaded row is always shown again
                this.SelectedSacco = match;
            }
            else if (this._editingSacco != null)
            {
                this.SetAddMode();
            }
        }

        // Method to put the form into Add mode
        private void SetAddMode()
        {
            this._editingSacco = null;
            this.SelectedSacco = null;
            this.ClearFields();
            this.IsTypeEnabled = true;
            this.StatusText = "Active (new record)";
            this.ModeText = "Add mode - enter a new SACCO and click Save";
            this.CanDeactivate = false;
            this.CanReactivate = false;
        }

        // Method to put the form into Edit mode for the selected SACCO (the type cannot be changed)
        private void SetEditMode(Sacco sacco)
        {
            this._editingSacco = sacco;
            this.ShowInForm(sacco);
            this.IsTypeEnabled = false;
            this.StatusText = sacco.Status.ToString();
            this.ModeText = $"Edit mode - SACCO ID {sacco.SaccoId}";
            this.CanDeactivate = sacco.IsActive;
            this.CanReactivate = !sacco.IsActive;
        }

        // Method to show a SACCO's saved values in the form
        private void ShowInForm(Sacco sacco)
        {
            this.SaccoName = sacco.SaccoName;
            this.RegistrationNumber = sacco.RegistrationNumber;
            this.SelectedType = FindOption(this.TypeOptions, sacco.Type);
            this.County = sacco.County;
            this.PhysicalAddress = sacco.PhysicalAddress;
            this.TelephoneNumber = sacco.TelephoneNumber;
            this.RegistrationDate = sacco.RegistrationDate;
        }

        // Method to empty the form fields
        private void ClearFields()
        {
            this.SaccoName = this.RegistrationNumber = this.PhysicalAddress = this.TelephoneNumber = string.Empty;
            this.SelectedType = null;
            this.County = null;
            this.RegistrationDate = null;
        }

        // Method to copy the values typed in the form into a SaccoInput for the business layer
        private SaccoInput ReadForm() => new SaccoInput
        {
            SaccoName = this.SaccoName,
            RegistrationNumber = this.RegistrationNumber,
            SaccoType = this.SelectedType?.Value as SaccoType?,
            County = this.County,
            PhysicalAddress = this.PhysicalAddress,
            TelephoneNumber = this.TelephoneNumber,
            RegistrationDate = this.RegistrationDate
        };

        // Method to set every filter back to "All"
        private void ResetFilterValues()
        {
            this.SearchText = string.Empty;
            this.SelectedTypeFilter = this.TypeFilterOptions[0];
            this.SelectedStatusFilter = this.StatusFilterOptions[0];
            this.SelectedCountyFilter = this.CountyFilterOptions[0];
        }
    }
}
