using BlazingStory.Docs.IndexGenerator;

namespace BlazingStory.Docs.Test;

/// <summary>
/// The texts that the tests compare between the index generator and the browser side.
/// </summary>
public static class SampleTexts
{
    /// <summary>Short texts that cover the characters on which the two tokenizers are likely to disagree.</summary>
    public static IReadOnlyList<string> HandPicked { get; } = [
        "How do I add a custom addon?",
        "HTML and CSS in UPPER CASE",
        "it's a \"quoted\" text, isn't it? (yes; really!)",
        "v1.0.0-preview.103",
        "dotnet new install BlazingStory.ProjectTemplates::1.0.0",
        "https://github.com/jsakamoto/BlazingStory#readme",
        "my_component and __init__",
        "<Story Name=\"Default\"> a => b + c | d ~ e ^ f `g` $h",
        "Settings → Theme © 2026 ™ 100€",
        "“curly quotes” ‘single’ em—dash en–dash ellipsis…",
        "line one\r\nline two\n\n\tindented no-break space",
        "café naïve Ångström",
        "日本語のドキュメント、コンポーネントを追加する",
        "Enjoy it 😀 🚀",
        "Pneumonoultramicroscopicsilicovolcanoconiosis",
        "",
    ];

    /// <summary>
    /// Returns the text of every chunk that gets indexed for the default documentation version.
    /// </summary>
    /// <param name="embedder">The embedder that counts the tokens of a chunk.</param>
    public static async Task<IReadOnlyList<string>> GetDefaultVersionChunksAsync(MiniLmEmbedder embedder)
    {
        var pages = await Repository.ReadDefaultVersionPagesAsync();
        var texts = pages
            .SelectMany(page => MarkdownChunker.Split(page.Slug, page.Markdown, embedder.CountTokens))
            .Select(chunk => chunk.EmbedText)
            .ToArray();
        texts.Any().IsTrue();
        return texts;
    }
}
