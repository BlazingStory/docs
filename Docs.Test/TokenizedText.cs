namespace BlazingStory.Docs.Test;

/// <summary>
/// The result of normalizing and tokenizing one text.
/// </summary>
/// <param name="NormalizedText">The text after the normalization.</param>
/// <param name="TokenIds">The token ids of the normalized text.</param>
public sealed record class TokenizedText(string NormalizedText, IReadOnlyList<int> TokenIds);
