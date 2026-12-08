namespace GCFoundation.Components.Enums
{
    /// <summary>
    /// How the autocomplete presents suggestions.
    /// </summary>
    public enum FDCPAutocompleteMode
    {
        /// <summary>
        /// Suggestions appear in a list under the input.
        /// </summary>
        List,

        /// <summary>
        /// Suggestions appear in a list, and the first one that starts with the typed text is also filled into the input as selected text.
        /// </summary>
        InlineWithList
    }
}
