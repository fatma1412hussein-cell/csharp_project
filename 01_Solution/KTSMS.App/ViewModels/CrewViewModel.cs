using System;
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
    /// Represents the data and actions of Screen S5: registering, viewing, editing, searching,
    /// deactivating and reactivating crew members, and assigning them to vehicles.
    /// </summary>
    public class CrewViewModel : ViewModelBase
    {
        //=========================================================
        // CREW VIEW MODEL FIELDS
        //=========================================================
        /// <summary>The hint shown in the assignment panel before a vehicle is chosen.</summary>
        private const string ChooseVehicleHint = "Select a crew member in the grid, then choose a vehicle.";

        /// <summary>Business layer for crew members and assignments.</summary>
        private readonly CrewService _crewService;

        /// <summary>Business layer for SACCOs, used to fill the SACCO lists.</summary>
        private readonly SaccoService _saccoService;

        /// <summary>The Active SACCOs offered when registering a crew member.</summary>
        private IReadOnlyList<Sacco> _activeSaccos = new List<Sacco>();

        /// <summary>The crew member shown in the form in Edit mode, or <c>null</c> in Add mode.</summary>
        private CrewMember? _editingCrewMember;

        private IReadOnlyList<CrewMember> _crewMembers = new List<CrewMember>();
        private CrewMember? _selectedCrewMember;
        private IReadOnlyList<ComboOption> _saccoFilterOptions = new List<ComboOption>();
        private string _searchText = string.Empty;
        private ComboOption? _selectedRoleFilter;
        private ComboOption? _selectedSaccoFilter;
        private ComboOption? _selectedStatusFilter;
        private ComboOption? _selectedAssignmentFilter;
        private IReadOnlyList<Sacco> _saccoChoices = new List<Sacco>();
        private Sacco? _chosenSacco;
        private ComboOption? _chosenRole;
        private string _fullName = string.Empty;
        private string _nationalIdNumber = string.Empty;
        private string _telephoneNumber = string.Empty;
        private DateTime? _employmentDate;
        private string _statusText = string.Empty;
        private string _assignedVehicleText = string.Empty;
        private string _modeText = string.Empty;
        private bool _isSaccoEnabled;
        private bool _canDeactivate;
        private bool _canReactivate;
        private bool _canAssign;
        private bool _canUnassign;
        private IReadOnlyList<Vehicle> _vehicleChoices = new List<Vehicle>();
        private Vehicle? _chosenVehicle;
        private string _vehicleCrewText = ChooseVehicleHint;

        //=========================================================
        // CREW VIEW MODEL CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="CrewViewModel"/> class, fills the lists
        /// and loads the crew members and the vehicles available for assignment.
        /// </summary>
        /// <param name="crewService">Business layer for crew members.</param>
        /// <param name="saccoService">Business layer for SACCOs.</param>
        /// <param name="status">Where the result of the last action is reported.</param>
        public CrewViewModel(CrewService crewService, SaccoService saccoService, IStatusReporter status)
            : base(status)
        {
            this._crewService = crewService;
            this._saccoService = saccoService;

            this.RoleFilterOptions = ComboOption.ForEnum<CrewRole>(true, role => role.ToString());
            this.StatusFilterOptions = ComboOption.ForEnum<OperationalStatus>(true, status => status.ToString());
            this.AssignmentFilterOptions = new List<ComboOption>
            {
                new ComboOption("All", null),
                new ComboOption("Assigned", true),
                new ComboOption("Unassigned", false)
            };
            this.RoleOptions = ComboOption.ForEnum<CrewRole>(false, role => role.ToString());

            ViewHelper.TryRun(() =>
            {
                this.SaccoFilterOptions = new[] { new ComboOption("All", null) }
                    .Concat(this._saccoService.GetAll().Select(sacco => new ComboOption(sacco.SaccoName, sacco.SaccoId))).ToList();

                this._activeSaccos = this._saccoService.GetActive();
            }, this.Status);

            this.ResetFilterValues();
            this.SetAddMode();
            this.LoadVehicleChoices();
            this.LoadCrew(null);
        }

        //=========================================================
        // CREW VIEW MODEL LIST PROPERTIES
        //=========================================================
        /// <summary>Gets the choices of the Role filter.</summary>
        public IReadOnlyList<ComboOption> RoleFilterOptions { get; private set; }

        /// <summary>Gets or sets the choices of the SACCO filter (every SACCO).</summary>
        public IReadOnlyList<ComboOption> SaccoFilterOptions
        {
            get => this._saccoFilterOptions;
            set => this.SetProperty(ref this._saccoFilterOptions, value, nameof(this.SaccoFilterOptions));
        }

        /// <summary>Gets the choices of the Status filter.</summary>
        public IReadOnlyList<ComboOption> StatusFilterOptions { get; private set; }

        /// <summary>Gets the choices of the Assignment filter (All, Assigned, Unassigned).</summary>
        public IReadOnlyList<ComboOption> AssignmentFilterOptions { get; private set; }

        /// <summary>Gets the crew roles offered in the form.</summary>
        public IReadOnlyList<ComboOption> RoleOptions { get; private set; }

        /// <summary>Gets or sets the SACCOs offered in the form.</summary>
        public IReadOnlyList<Sacco> SaccoChoices
        {
            get => this._saccoChoices;
            set => this.SetProperty(ref this._saccoChoices, value, nameof(this.SaccoChoices));
        }

        /// <summary>Gets or sets every Active vehicle, offered in the assignment panel.</summary>
        public IReadOnlyList<Vehicle> VehicleChoices
        {
            get => this._vehicleChoices;
            set => this.SetProperty(ref this._vehicleChoices, value, nameof(this.VehicleChoices));
        }

        //=========================================================
        // CREW VIEW MODEL SEARCH AND GRID PROPERTIES
        //=========================================================
        /// <summary>Gets or sets the crew members shown in the grid.</summary>
        public IReadOnlyList<CrewMember> CrewMembers
        {
            get => this._crewMembers;
            set => this.SetProperty(ref this._crewMembers, value, nameof(this.CrewMembers));
        }

        /// <summary>
        /// Gets or sets the row selected in the grid. Selecting a row puts the form into Edit mode.
        /// </summary>
        public CrewMember? SelectedCrewMember
        {
            get => this._selectedCrewMember;
            set
            {
                if (this.SetProperty(ref this._selectedCrewMember, value, nameof(this.SelectedCrewMember)) && value != null)
                    this.SetEditMode(value);
            }
        }

        /// <summary>Gets or sets the text searched for in the full name and national ID number.</summary>
        public string SearchText
        {
            get => this._searchText;
            set => this.SetProperty(ref this._searchText, value, nameof(this.SearchText));
        }

        /// <summary>Gets or sets the selected Role filter.</summary>
        public ComboOption? SelectedRoleFilter
        {
            get => this._selectedRoleFilter;
            set => this.SetProperty(ref this._selectedRoleFilter, value, nameof(this.SelectedRoleFilter));
        }

        /// <summary>Gets or sets the selected SACCO filter.</summary>
        public ComboOption? SelectedSaccoFilter
        {
            get => this._selectedSaccoFilter;
            set => this.SetProperty(ref this._selectedSaccoFilter, value, nameof(this.SelectedSaccoFilter));
        }

        /// <summary>Gets or sets the selected Status filter.</summary>
        public ComboOption? SelectedStatusFilter
        {
            get => this._selectedStatusFilter;
            set => this.SetProperty(ref this._selectedStatusFilter, value, nameof(this.SelectedStatusFilter));
        }

        /// <summary>Gets or sets the selected Assignment filter.</summary>
        public ComboOption? SelectedAssignmentFilter
        {
            get => this._selectedAssignmentFilter;
            set => this.SetProperty(ref this._selectedAssignmentFilter, value, nameof(this.SelectedAssignmentFilter));
        }

        //=========================================================
        // CREW VIEW MODEL FORM PROPERTIES
        //=========================================================
        /// <summary>Gets or sets the SACCO chosen in the form.</summary>
        public Sacco? ChosenSacco
        {
            get => this._chosenSacco;
            set => this.SetProperty(ref this._chosenSacco, value, nameof(this.ChosenSacco));
        }

        /// <summary>Gets or sets the role chosen in the form.</summary>
        public ComboOption? ChosenRole
        {
            get => this._chosenRole;
            set => this.SetProperty(ref this._chosenRole, value, nameof(this.ChosenRole));
        }

        /// <summary>Gets or sets the full name typed in the form.</summary>
        public string FullName
        {
            get => this._fullName;
            set => this.SetProperty(ref this._fullName, value, nameof(this.FullName));
        }

        /// <summary>Gets or sets the national ID number typed in the form.</summary>
        public string NationalIdNumber
        {
            get => this._nationalIdNumber;
            set => this.SetProperty(ref this._nationalIdNumber, value, nameof(this.NationalIdNumber));
        }

        /// <summary>Gets or sets the telephone number typed in the form.</summary>
        public string TelephoneNumber
        {
            get => this._telephoneNumber;
            set => this.SetProperty(ref this._telephoneNumber, value, nameof(this.TelephoneNumber));
        }

        /// <summary>Gets or sets the employment date picked in the form.</summary>
        public DateTime? EmploymentDate
        {
            get => this._employmentDate;
            set => this.SetProperty(ref this._employmentDate, value, nameof(this.EmploymentDate));
        }

        /// <summary>Gets or sets the status shown (read-only) in the form.</summary>
        public string StatusText
        {
            get => this._statusText;
            set => this.SetProperty(ref this._statusText, value, nameof(this.StatusText));
        }

        /// <summary>Gets or sets the vehicle the crew member is assigned to, shown (read-only) in the form.</summary>
        public string AssignedVehicleText
        {
            get => this._assignedVehicleText;
            set => this.SetProperty(ref this._assignedVehicleText, value, nameof(this.AssignedVehicleText));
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

        /// <summary>Gets or sets a value indicating whether the Assign button is enabled (any selected crew member).</summary>
        public bool CanAssign
        {
            get => this._canAssign;
            set => this.SetProperty(ref this._canAssign, value, nameof(this.CanAssign));
        }

        /// <summary>Gets or sets a value indicating whether the Unassign button is enabled (an assigned crew member).</summary>
        public bool CanUnassign
        {
            get => this._canUnassign;
            set => this.SetProperty(ref this._canUnassign, value, nameof(this.CanUnassign));
        }

        //=========================================================
        // CREW VIEW MODEL ASSIGNMENT PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets or sets the vehicle chosen in the assignment panel. Choosing one shows its current crew.
        /// </summary>
        public Vehicle? ChosenVehicle
        {
            get => this._chosenVehicle;
            set
            {
                if (!this.SetProperty(ref this._chosenVehicle, value, nameof(this.ChosenVehicle)))
                    return;

                this.VehicleCrewText = value == null
                    ? ChooseVehicleHint
                    : $"Current crew on {value.RegistrationNumber}: {value.AssignedCrewSummary}.  Crew status: {value.CrewStatus}.";
            }
        }

        /// <summary>Gets or sets the chosen vehicle's current crew and crew status.</summary>
        public string VehicleCrewText
        {
            get => this._vehicleCrewText;
            set => this.SetProperty(ref this._vehicleCrewText, value, nameof(this.VehicleCrewText));
        }

        //=========================================================
        // CREW VIEW MODEL ACTIONS (called by the screen's buttons)
        //=========================================================
        /// <summary>
        /// Runs the search with the current criteria.
        /// </summary>
        public void Search() => this.LoadCrew(this._editingCrewMember?.CrewId);

        /// <summary>
        /// Clears every search criterion and shows all crew members again.
        /// </summary>
        public void ResetFilters()
        {
            this.ResetFilterValues();
            this.LoadCrew(this._editingCrewMember?.CrewId);
        }

        /// <summary>
        /// Starts entering a new crew member.
        /// </summary>
        public void PrepareNewCrewMember()
        {
            this.SetAddMode();
            this.Status.ReportStatus("Enter the details of the new crew member.");
        }

        /// <summary>
        /// Clears the form (Add mode) or discards unsaved changes (Edit mode).
        /// </summary>
        public void ClearForm()
        {
            if (this._editingCrewMember != null)
            {
                this.ShowInForm(this._editingCrewMember);
                this.Status.ReportStatus("Unsaved changes were discarded.");
            }
            else
            {
                this.ClearFields();
                this.Status.ReportStatus("Form cleared.");
            }
        }

        /// <summary>
        /// Registers a new crew member in Add mode or saves the changes in Edit mode.
        /// </summary>
        public void SaveCrewMember()
        {
            CrewInput input = this.ReadForm();
            CrewMember? saved = null;
            CrewMember? editing = this._editingCrewMember;

            bool succeeded = ViewHelper.TryRun(() =>
            {
                saved = editing == null
                    ? this._crewService.Register(input)
                    : this._crewService.Update(editing.CrewId, input);
            }, this.Status);

            if (!succeeded || saved == null)
                return;

            this.LoadCrew(saved.CrewId);
            ViewHelper.ShowSuccess(editing == null
                ? $"{saved.Role} {saved.FullName} was registered successfully under {saved.SaccoName} as Active and Unassigned."
                : $"Crew member {saved.FullName} was updated successfully.", this.Status);
        }

        /// <summary>
        /// Deactivates the selected crew member after a Yes/No confirmation. Any assignment is cleared.
        /// </summary>
        public void DeactivateCrewMember()
        {
            if (this._editingCrewMember == null)
                return;

            CrewMember member = this._editingCrewMember;
            string assignmentNote = member.IsAssigned
                ? $"\n\nThey will also be unassigned from {member.VehicleRegistrationNumber}."
                : string.Empty;

            if (!ViewHelper.Confirm($"Are you sure you want to deactivate {member.DisplayName}?{assignmentNote}\n\n"
                + "The record will be kept in the database and can be reactivated later."))
            {
                this.Status.ReportStatus("Deactivation cancelled. Nothing was changed.");
                return;
            }

            if (ViewHelper.TryRun(() => this._crewService.Deactivate(member.CrewId), this.Status))
            {
                this.LoadVehicleChoices();
                this.LoadCrew(member.CrewId);
                ViewHelper.ShowSuccess(member.IsAssigned
                    ? $"{member.FullName} was deactivated and unassigned from {member.VehicleRegistrationNumber}. The record has been kept."
                    : $"{member.FullName} was deactivated. The record has been kept.", this.Status);
            }
        }

        /// <summary>
        /// Reactivates the selected crew member, who returns as Unassigned.
        /// </summary>
        public void ReactivateCrewMember()
        {
            if (this._editingCrewMember == null)
                return;

            CrewMember member = this._editingCrewMember;
            if (ViewHelper.TryRun(() => this._crewService.Reactivate(member.CrewId), this.Status))
            {
                this.LoadCrew(member.CrewId);
                ViewHelper.ShowSuccess($"{member.FullName} was reactivated and is Active and Unassigned.", this.Status);
            }
        }

        /// <summary>
        /// Assigns the selected crew member to the chosen vehicle. The business layer runs the assignment checks.
        /// </summary>
        public void AssignCrewMember()
        {
            if (this._editingCrewMember == null)
                return;

            CrewMember member = this._editingCrewMember;
            int? vehicleId = this.ChosenVehicle?.VehicleId;
            Vehicle? vehicle = null;

            if (ViewHelper.TryRun(() => vehicle = this._crewService.Assign(member.CrewId, vehicleId), this.Status) && vehicle != null)
            {
                this.LoadVehicleChoices();
                this.LoadCrew(member.CrewId);
                ViewHelper.ShowSuccess(
                    $"{member.FullName} was assigned to {vehicle.RegistrationNumber}. Vehicle crew status: {vehicle.CrewStatus}.", this.Status);
            }
        }

        /// <summary>
        /// Removes the selected crew member from their vehicle.
        /// </summary>
        public void UnassignCrewMember()
        {
            if (this._editingCrewMember == null)
                return;

            CrewMember member = this._editingCrewMember;
            Vehicle? vehicle = null;

            if (ViewHelper.TryRun(() => vehicle = this._crewService.Unassign(member.CrewId), this.Status) && vehicle != null)
            {
                this.LoadVehicleChoices();
                this.LoadCrew(member.CrewId);
                ViewHelper.ShowSuccess(
                    $"{member.FullName} was unassigned from {vehicle.RegistrationNumber}. Vehicle crew status: {vehicle.CrewStatus}.", this.Status);
            }
        }

        //=========================================================
        // CREW VIEW MODEL HELPER METHODS
        //=========================================================
        /// <summary>
        /// Loads the crew members that match the current search criteria from the database.
        /// </summary>
        /// <param name="crewIdToSelect">A crew member to select after loading, or <c>null</c>.</param>
        private void LoadCrew(int? crewIdToSelect)
        {
            CrewSearchCriteria criteria = new CrewSearchCriteria
            {
                SearchText = this.SearchText,
                Role = this.SelectedRoleFilter?.Value as CrewRole?,
                SaccoId = this.SelectedSaccoFilter?.Value as int?,
                Status = this.SelectedStatusFilter?.Value as OperationalStatus?,
                IsAssigned = this.SelectedAssignmentFilter?.Value as bool?
            };

            bool loaded = ViewHelper.TryRun(() =>
            {
                this.CrewMembers = this._crewService.Search(criteria);
                this.ReportResultCount(this.CrewMembers.Count, "crew member(s)");
            }, this.Status);

            if (!loaded)
                return;

            CrewMember? match = this.CrewMembers.FirstOrDefault(member => member.CrewId == crewIdToSelect);

            if (match != null)
            {
                this._selectedCrewMember = null;   // so that selecting the reloaded row always refreshes the form
                this.SelectedCrewMember = match;
            }
            else if (this._editingCrewMember != null)
            {
                this.SetAddMode();
            }
        }

        /// <summary>
        /// Loads every Active vehicle into the assignment list, keeping the current choice if possible.
        /// </summary>
        private void LoadVehicleChoices()
        {
            int? previousVehicleId = this.ChosenVehicle?.VehicleId;

            ViewHelper.TryRun(() =>
            {
                this.VehicleChoices = this._crewService.GetVehiclesForAssignment();

                Vehicle? previous = this.VehicleChoices.FirstOrDefault(vehicle => vehicle.VehicleId == previousVehicleId);

                // Set to null first so that the reloaded vehicle's latest crew is always shown
                this.ChosenVehicle = null;
                this.ChosenVehicle = previous;
            }, this.Status);
        }

        /// <summary>
        /// Puts the form into Add mode: SACCO enabled, status and assignment buttons disabled.
        /// </summary>
        private void SetAddMode()
        {
            this._editingCrewMember = null;
            this.SelectedCrewMember = null;
            this.SaccoChoices = this._activeSaccos;
            this.ClearFields();
            this.IsSaccoEnabled = true;
            this.StatusText = "Active (new record)";
            this.AssignedVehicleText = "Unassigned";
            this.ModeText = "Add mode - enter a new crew member and click Save";
            this.CanDeactivate = false;
            this.CanReactivate = false;
            this.CanAssign = false;
            this.CanUnassign = false;
        }

        /// <summary>
        /// Puts the form into Edit mode for the selected crew member. The SACCO is disabled.
        /// The role stays enabled so that the business rule for changing it can be demonstrated.
        /// </summary>
        /// <param name="member">The crew member to edit.</param>
        private void SetEditMode(CrewMember member)
        {
            this._editingCrewMember = member;

            // The crew member's SACCO may be Inactive, so make sure it can be displayed
            List<Sacco> saccoChoices = new List<Sacco>(this._activeSaccos);
            if (!saccoChoices.Exists(sacco => sacco.SaccoId == member.SaccoId))
                ViewHelper.TryRun(() => saccoChoices.Add(this._saccoService.GetById(member.SaccoId)), this.Status);
            this.SaccoChoices = saccoChoices;

            this.ShowInForm(member);
            this.IsSaccoEnabled = false;
            this.ModeText = $"Edit mode - crew ID {member.CrewId}";
            this.CanDeactivate = member.IsActive;
            this.CanReactivate = !member.IsActive;

            // Assign is enabled for any selected crew member; Unassign only when they are assigned
            this.CanAssign = true;
            this.CanUnassign = member.IsAssigned;
        }

        /// <summary>
        /// Copies a crew member's details into the form.
        /// </summary>
        /// <param name="member">The crew member to show.</param>
        private void ShowInForm(CrewMember member)
        {
            Sacco? memberSacco = this.SaccoChoices.FirstOrDefault(sacco => sacco.SaccoId == member.SaccoId);

            this.ChosenSacco = memberSacco;
            this.ChosenRole = FindOption(this.RoleOptions, member.Role);
            this.FullName = member.FullName;
            this.NationalIdNumber = member.NationalIdNumber;
            this.TelephoneNumber = member.TelephoneNumber;
            this.EmploymentDate = member.EmploymentDate;
            this.StatusText = member.Status.ToString();
            this.AssignedVehicleText = member.AssignedVehicleDisplay;
        }

        /// <summary>
        /// Empties every input field in the form.
        /// </summary>
        private void ClearFields()
        {
            this.ChosenSacco = null;
            this.ChosenRole = null;
            this.FullName = string.Empty;
            this.NationalIdNumber = string.Empty;
            this.TelephoneNumber = string.Empty;
            this.EmploymentDate = null;
        }

        /// <summary>
        /// Copies the form's values into a <see cref="CrewInput"/> for the business layer.
        /// </summary>
        /// <returns>The values entered by the user.</returns>
        private CrewInput ReadForm()
        {
            return new CrewInput
            {
                SaccoId = this.ChosenSacco?.SaccoId,
                Role = this.ChosenRole?.Value as CrewRole?,
                FullName = this.FullName,
                NationalIdNumber = this.NationalIdNumber,
                TelephoneNumber = this.TelephoneNumber,
                EmploymentDate = this.EmploymentDate
            };
        }

        /// <summary>
        /// Sets every filter back to "All" and empties the search box.
        /// </summary>
        private void ResetFilterValues()
        {
            this.SearchText = string.Empty;
            this.SelectedRoleFilter = this.RoleFilterOptions[0];
            this.SelectedSaccoFilter = this.SaccoFilterOptions.Count > 0 ? this.SaccoFilterOptions[0] : null;
            this.SelectedStatusFilter = this.StatusFilterOptions[0];
            this.SelectedAssignmentFilter = this.AssignmentFilterOptions[0];
        }
    }
}
