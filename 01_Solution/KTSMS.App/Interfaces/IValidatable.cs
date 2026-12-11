using System.Collections.Generic;

namespace KTSMS.App.Interfaces
{
    /// <summary>
    /// Contract for objects that can check their own data against the business rules.
    /// </summary>
    public interface IValidatable
    {
        /// <summary>
        /// Checks the object's data and reports every rule that is broken.
        /// </summary>
        /// <returns>A list of user-friendly error messages; the list is empty when the object is valid.</returns>
        IReadOnlyList<string> Validate();
    }
}
