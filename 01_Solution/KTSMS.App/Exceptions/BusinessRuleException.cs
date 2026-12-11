using System;

namespace KTSMS.App.Exceptions
{
    /// <summary>
    /// Raised by the business layer when a request breaks one of the KTSMS business rules
    /// (for example, assigning a Rider to a Matatu).
    /// </summary>
    public class BusinessRuleException : Exception
    {
        //=========================================================
        // BUSINESS RULE EXCEPTION CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="BusinessRuleException"/> class
        /// with a user-friendly message.
        /// </summary>
        /// <param name="message">A plain-English explanation of the rule that was broken.</param>
        public BusinessRuleException(string message)
            : base(message)
        {
        }
    }
}
