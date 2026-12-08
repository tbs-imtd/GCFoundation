using System.Text.Json.Serialization;

namespace GCFoundation.Components.Models
{
    /// <summary>
    /// One page of suggestions returned by an <c>fdcp-autocomplete</c> data source.
    /// The JSON names are fixed, so the response matches what the script reads whatever naming policy the app sets.
    /// </summary>
    /// <param name="Total">The total number of matches for the search term, across all pages.</param>
    /// <param name="Items">The matches for the requested page.</param>
    public sealed record FDCPAutocompleteResult(
        [property: JsonPropertyName("total")] int Total,
        [property: JsonPropertyName("items")] IReadOnlyList<FDCPAutocompleteItem> Items);
}
