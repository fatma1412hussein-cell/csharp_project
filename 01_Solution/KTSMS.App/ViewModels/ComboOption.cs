using System;
using System.Collections.Generic;

namespace KTSMS.App.ViewModels
{
    /// <summary>
    /// One choice in a ComboBox: the text the user sees and the value the code uses.
    /// </summary>
    public class ComboOption
    {
        //=========================================================
        // COMBO OPTION CONSTRUCTORS
        //=========================================================
        /// <summary>
        /// Initialises a new instance of the <see cref="ComboOption"/> class.
        /// </summary>
        /// <param name="label">The text shown in the ComboBox.</param>
        /// <param name="value">The value behind the text, or <c>null</c> for "All".</param>
        public ComboOption(string label, object? value)
        {
            this.Label = label;
            this.Value = value;
        }

        //=========================================================
        // COMBO OPTION PROPERTIES
        //=========================================================
        /// <summary>Gets the text shown in the ComboBox.</summary>
        public string Label { get; private set; }

        /// <summary>Gets the value behind the text, or <c>null</c> for "All".</summary>
        public object? Value { get; private set; }

        //=========================================================
        // COMBO OPTION METHODS
        //=========================================================
        /// <summary>
        /// Builds one option per value of an enumeration, optionally preceded by an "All" option.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="includeAll">Whether to add an "All" option at the top.</param>
        /// <param name="labelFor">Turns each value into the text shown to the user.</param>
        /// <returns>The list of options.</returns>
        public static List<ComboOption> ForEnum<TEnum>(bool includeAll, Func<TEnum, string> labelFor)
            where TEnum : struct, Enum
        {
            List<ComboOption> options = new List<ComboOption>();
            if (includeAll)
                options.Add(new ComboOption("All", null));

            foreach (TEnum value in Enum.GetValues<TEnum>())
                options.Add(new ComboOption(labelFor(value), value));

            return options;
        }

        /// <summary>
        /// Returns the label, which is what the ComboBox displays.
        /// </summary>
        /// <returns>The label.</returns>
        public override string ToString()
        {
            return this.Label;
        }
    }
}
