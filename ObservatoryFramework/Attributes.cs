namespace Observatory.Framework
{
    #region Plugin attributes

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class PluginGuid(string guid) : Attribute
    {
        public Guid Guid { get; } = new(guid);
    }

    #endregion

    #region Settings class attributes
    /// <summary>
    /// Specifies the width of a settings column in the settings view. There are two columns.
    /// </summary>
    /// <remarks>
    /// Specifies the width of a settings column in the settings view. There are two columns.
    /// </remarks>
    /// <param name="width">Provides a hint of the width of a settings column.</param>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    [Obsolete("This Attribute no longer has any effect as of Observatory Core 1.2.3")]
    public class SettingSuggestedColumnWidth(int width) : Attribute
    {
        /// <summary>
        /// Provides a hint of the width of a settings column.
        /// </summary>
        public int Width { get; } = width;
    }
    #endregion

    #region Setting property attributes

    /// <summary>
    /// Specifies text to display as the name of the setting in the UI instead of the property name.
    /// </summary>
    /// <param name="name">Name to display</param>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class SettingDisplayName(string name) : Attribute
    {
        private string name = name;

        /// <summary>
        /// Accessor to get/set displayed name.
        /// </summary>
        public string DisplayName
        {
            get => name;
            set => name = value;
        }
    }

    /// <summary>
    /// Starts a new visual group of settings beginning with the current setting with an optional label.
    /// </summary>
    /// <param name="label">An optional label describing the group.</param>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class SettingNewGroup(string label = "") : Attribute
    {
        /// <summary>
        /// An optional label describing the group.
        /// </summary>
        public string Label { get; } = label;
    }

    /// <summary>
    /// Indicates that the property should not be displayed to the user in the UI.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class SettingIgnore : Attribute { }

    /// <summary>
    /// Indicates numeric properly should use a slider control instead of a numeric textbox with roller.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class SettingNumericUseSlider : Attribute { }

    /// <summary>
    /// Specify backing value used by Dictionary&lt;string, object&gt; to indicate selected option.
    /// </summary>
    /// <param name="property">Property name for backing value.</param>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class SettingBackingValue(string property) : Attribute
    {
        private string property = property;

        /// <summary>
        /// Accessor to get/set backing value property name.
        /// </summary>
        public string BackingProperty
        {
            get => property;
            set => property = value;
        }
    }

    /// <summary>
    /// Specify bounds for numeric inputs.
    /// </summary>
    /// <param name="minimum">Minimum allowed value.</param>
    /// <param name="maximum">Maximum allowed value.</param>
    /// <param name="increment">Increment between allowed values in slider/roller inputs.</param>
    /// <param name="precision">The number of digits to display for non integer values.</param>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class SettingNumericBounds(
        double minimum,
        double maximum,
        double increment = 1.0,
        int precision = 1
    ) : Attribute
    {
        private double minimum = minimum;
        private double maximum = maximum;
        private double increment = increment;
        private int precision = precision;

        /// <summary>
        /// Minimum allowed value.
        /// </summary>
        public double Minimum
        {
            get => minimum;
            set => minimum = value;
        }

        /// <summary>
        /// Maximum allowed value.
        /// </summary>
        public double Maximum
        {
            get => maximum;
            set => maximum = value;
        }

        /// <summary>
        /// Increment between allowed values in slider/roller inputs.
        /// </summary>
        public double Increment
        {
            get => increment;
            set => increment = value;
        }

        /// <summary>
        /// The number of digits to display for non integer values.
        /// </summary>
        public int Precision
        {
            get => precision;
            set => precision = value;
        }
    }

    /// <summary>
    /// Specify a file filter for FileInfo browse dialogs.
    /// </summary>
    /// <param name="filter">The file filter string (e.g., "Text Files (*.txt)|*.txt|All Files (*.*)|*.*").</param>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class SettingFileFilter(string filter) : Attribute
    {
        private string filter = filter;

        /// <summary>
        /// The file filter string.
        /// </summary>
        public string Filter
        {
            get => filter;
            set => filter = value;
        }
    }
    #endregion

    #region BasicUI attributes
    /// <summary>
    /// Suggests default column width when building basic plugin grid UI.
    /// </summary>
    /// <param name="width">The suggested width of the annotated column.</param>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
    public class ColumnSuggestedWidth(int width) : Attribute
    {
        /// <summary>
        /// The suggested width of the annotated column.
        /// </summary>
        public int Width { get; } = width;
    }
    #endregion
}
