namespace KTSMS.App.Models
{
    /// <summary>
    /// The number of Active vehicles and Active crew members that still belong to a SACCO.
    /// Used to block the deactivation of a SACCO that is still in use.
    /// </summary>
    public class SaccoDependantCounts
    {
        //=========================================================
        // SACCO DEPENDANT COUNTS CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="SaccoDependantCounts"/> class.
        /// </summary>
        /// <param name="activeVehicles">The number of Active vehicles under the SACCO.</param>
        /// <param name="activeCrewMembers">The number of Active crew members employed by the SACCO.</param>
        public SaccoDependantCounts(int activeVehicles, int activeCrewMembers)
        {
            this.ActiveVehicles = activeVehicles;
            this.ActiveCrewMembers = activeCrewMembers;
        }

        //=========================================================
        // SACCO DEPENDANT COUNTS PROPERTIES
        //=========================================================
        /// <summary>Gets the number of Active vehicles.</summary>
        public int ActiveVehicles { get; private set; }

        /// <summary>Gets the number of Active crew members.</summary>
        public int ActiveCrewMembers { get; private set; }

        /// <summary>Gets a value indicating whether anything Active still belongs to the SACCO.</summary>
        public bool HasActiveDependants => this.ActiveVehicles > 0 || this.ActiveCrewMembers > 0;
    }
}
