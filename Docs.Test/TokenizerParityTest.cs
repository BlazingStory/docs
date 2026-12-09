using BlazingStory.Docs.IndexGenerator;

namespace BlazingStory.Docs.Test;

/// <summary>
/// Checks that the index generator and the browser side split the same text into the same tokens.
/// A difference causes no error on the site, only meaningless search results.
/// </summary>
public class TokenizerParityTest
{
    private MiniLmEmbedder _embedder = null!;

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        this._embedder = await EmbeddingModel.CreateEmbedderAsync(EmbeddingModel.DefaultModelDir);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown() => this._embedder?.Dispose();

    [Test]
    public async Task HandPickedTexts_AreTokenizedEqually_Test()
    {
        await this.AssertTokenizedEquallyAsync([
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
        ]);
    }

    [Test]
    public async Task EveryChunkOfDefaultVersion_IsTokenizedEqually_Test()
    {
        var pages = await Repository.ReadDefaultVersionPagesAsync();
        var texts = pages
            .SelectMany(page => MarkdownChunker.Split(page.Slug, page.Markdown, this._embedder.CountTokens))
            .Select(chunk => chunk.EmbedText)
            .ToArray();
        texts.Any().IsTrue();

        await this.AssertTokenizedEquallyAsync(texts);
    }

    private async Task AssertTokenizedEquallyAsync(IReadOnlyList<string> texts)
    {
        var browserResults = await BrowserTokenizer.TokenizeAsync(texts);
        browserResults.Count.Is(texts.Count);

        // Every text is compared before the assertion, so that one run reports all the differences.
        var differences = texts.Zip(browserResults, this.DescribeDifference).OfType<string>().ToArray();
        differences.Length.Is(0, message: string.Join("\n\n", differences));
    }

    private string? DescribeDifference(string text, TokenizedText browser)
    {
        var normalizedText = MarkdownChunker.NormalizeForEmbedding(text);
        var tokenIds = this._embedder.Tokenize(normalizedText);
        if (tokenIds.SequenceEqual(browser.TokenIds)) return null;

        return $"""
            Text: {text}
              Index generator: "{normalizedText}" [{string.Join(", ", tokenIds)}]
              Browser        : "{browser.NormalizedText}" [{string.Join(", ", browser.TokenIds)}]
            """;
    }
}
