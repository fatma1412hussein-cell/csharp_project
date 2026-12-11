using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;
using KTSMS.App.Interfaces;

namespace KTSMS.App.ViewModels
{
    /// <summary>
    /// Represents the shared behaviour of every screen's view model: telling the screen when a
    /// property changes (<see cref="INotifyPropertyChanged"/>) and reporting results to the status bar.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        //=========================================================
        // VIEW MODEL BASE FIELDS
        //=========================================================
        /// <summary>Backing field for <see cref="HasNoRecords"/>.</summary>
        private bool _hasNoRecords;

        //=========================================================
        // VIEW MODEL BASE CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="ViewModelBase"/> class.
        /// </summary>
        /// <param name="status">Where the result of the last action is reported.</param>
        protected ViewModelBase(IStatusReporter status)
        {
            this.Status = status;
        }

        //=========================================================
        // VIEW MODEL BASE EVENTS
        //=========================================================
        /// <summary>
        /// Occurs when a property value changes, so that the bound control can refresh itself.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        //=========================================================
        // VIEW MODEL BASE PROPERTIES
        //=========================================================
        /// <summary>
        /// Gets or sets a value indicating whether the last search returned no rows,
        /// which shows the "No records found" message over the grid.
        /// </summary>
        public bool HasNoRecords
        {
            get => this._hasNoRecords;
            set => this.SetProperty(ref this._hasNoRecords, value, nameof(this.HasNoRecords));
        }

        /// <summary>
        /// Gets where the result of the last action is reported (the main window's status bar).
        /// </summary>
        protected IStatusReporter Status { get; private set; }

        //=========================================================
        // VIEW MODEL BASE METHODS
        //=========================================================
        /// <summary>
        /// Raises <see cref="PropertyChanged"/> for the named property.
        /// </summary>
        /// <param name="name">The name of the property that changed.</param>
        protected void OnPropertyChanged(string name) =>
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Stores a new property value and, if it changed, tells the screen.
        /// </summary>
        /// <typeparam name="T">The property type.</typeparam>
        /// <param name="field">The backing field.</param>
        /// <param name="value">The new value.</param>
        /// <param name="name">The name of the property.</param>
        /// <returns><c>true</c> if the value changed.</returns>
        protected bool SetProperty<T>(ref T field, T value, string name)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            this.OnPropertyChanged(name);
            return true;
        }

        /// <summary>
        /// Shows or hides the "No records found" message and reports how many rows were loaded.
        /// </summary>
        /// <param name="count">The number of rows loaded.</param>
        /// <param name="recordName">The plural name of the records, for example "SACCO(s)".</param>
        protected void ReportResultCount(int count, string recordName)
        {
            this.HasNoRecords = count == 0;
            this.Status.ReportStatus(count == 0 ? "No records found." : $"{count} {recordName} listed.");
        }

        /// <summary>
        /// Finds the option whose value equals <paramref name="value"/>, so that a ComboBox can show it.
        /// </summary>
        /// <param name="options">The options shown in the ComboBox.</param>
        /// <param name="value">The value to find, or <c>null</c> for "All".</param>
        /// <returns>The matching option, or <c>null</c> if there is none.</returns>
        protected static ComboOption? FindOption(IEnumerable<ComboOption> options, object? value)
        {
            return options.FirstOrDefault(option => Equals(option.Value, value));
        }
    }
}
