using System;
using System.Diagnostics;
using System.Windows;
using KTSMS.App.Exceptions;
using KTSMS.App.Interfaces;

namespace KTSMS.App.Views
{
    /// <summary>
    /// Shared helpers for the module screens: running an action with the standard error handling,
    /// and showing confirmation and success messages. Used by the view models.
    /// </summary>
    public static class ViewHelper
    {
        //=========================================================
        // VIEW HELPER FIELDS
        //=========================================================
        /// <summary>Title shown on every message box.</summary>
        private const string MessageTitle = "KTSMS";

        //=========================================================
        // VIEW HELPER METHODS
        //=========================================================
        /// <summary>
        /// Runs an action that calls the business layer, and turns any exception into a friendly message.
        /// </summary>
        /// <param name="action">The work to run, for example saving a SACCO.</param>
        /// <param name="status">Where to report a failure.</param>
        /// <returns><c>true</c> if the action completed; <c>false</c> if it failed (the user has already been told why).</returns>
        public static bool TryRun(Action action, IStatusReporter status)
        {
            try
            {
                action();
                return true;
            }
            catch (ValidationException ex)
            {
                // Invalid input: every field problem is listed together and nothing is saved
                MessageBox.Show(ex.Message, MessageTitle + " - Please check the details", MessageBoxButton.OK, MessageBoxImage.Warning);
                status.ReportStatus("Nothing was saved: some details need correcting.");
            }
            catch (BusinessRuleException ex)
            {
                // A business rule was broken: explain it in business terms
                MessageBox.Show(ex.Message, MessageTitle + " - Not allowed", MessageBoxButton.OK, MessageBoxImage.Warning);
                status.ReportStatus(ex.Message);
            }
            catch (DataAccessException ex)
            {
                // The message is already friendly; the SQL details only go to the Debug output
                Debug.WriteLine($"[KTSMS] {ex.InnerException}");
                MessageBox.Show(ex.Message, MessageTitle + " - Database problem", MessageBoxButton.OK, MessageBoxImage.Error);
                status.ReportStatus("The last action could not be completed because of a database problem.");
            }
            catch (Exception ex)
            {
                // Anything unexpected: never show a stack trace to the user
                Debug.WriteLine($"[KTSMS] Unexpected error: {ex}");
                MessageBox.Show("The system could not complete the request. Please try again or contact the administrator.",
                    MessageTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                status.ReportStatus("The last action could not be completed.");
            }

            return false;
        }

        /// <summary>
        /// Asks the user a Yes/No question. "No" is the default button, so pressing Enter by
        /// accident does not deactivate anything, and Escape also answers "No".
        /// </summary>
        /// <param name="question">The question, naming the record concerned.</param>
        /// <returns><c>true</c> only if the user clicked Yes.</returns>
        public static bool Confirm(string question)
        {
            return MessageBox.Show(question, MessageTitle + " - Please confirm", MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
        }

        /// <summary>
        /// Tells the user that an action succeeded and updates the status bar.
        /// </summary>
        /// <param name="message">The confirmation message.</param>
        /// <param name="status">Where to report the result.</param>
        public static void ShowSuccess(string message, IStatusReporter status)
        {
            status.ReportStatus(message);
            MessageBox.Show(message, MessageTitle + " - Done", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
