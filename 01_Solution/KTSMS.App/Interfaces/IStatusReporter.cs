namespace KTSMS.App.Interfaces
{
    /// <summary>
    /// Contract for the part of the user interface that shows the result of the last action (the status bar).
    /// </summary>
    public interface IStatusReporter
    {
        /// <summary>
        /// Shows a message describing the result of the last action.
        /// </summary>
        /// <param name="message">The plain-English message to display.</param>
        void ReportStatus(string message);
    }
}
