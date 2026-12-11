namespace KTSMS.App.Enums
{
    /// <summary>
    /// The operational status of a SACCO, vehicle or crew member.
    /// </summary>
    public enum OperationalStatus
    {
        /// <summary>The record is in use.</summary>
        Active,

        /// <summary>The record has been soft-deleted (deactivated) and can be reactivated.</summary>
        Inactive
    }
}
