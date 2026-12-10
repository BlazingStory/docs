using System.Text.Json;
using System.Text.RegularExpressions;
using BlazingStory.Docs.IndexGenerator;
using Microsoft.Playwright;

namespace BlazingStory.Docs.Test;

/// <summary>
/// Computes embedding vectors in a real browser, with the same JavaScript files that the search box of the site runs.
/// </summary>
public static partial class BrowserEmbedder
{
    // No server listens here. Playwright answers the requests to this origin with the files of the site.
    private const string Origin = "https://docs.test";

    [GeneratedRegex("""<meta\s+http-equiv="Content-Security-Policy".*?/>""", RegexOptions.Singleline)]
    private static partial Regex CspMetaTag { get; }

    /// <summary>
    /// Computes the embedding vectors of the given texts on one page, under the Content Security Policy of the site.
    /// </summary>
    /// <param name="texts">The texts to embed, before the normalization.</param>
    public static async Task<IReadOnlyList<float[]>> EmbedAsync(IEnumerable<string> texts)
    {
        Microsoft.Playwright.Program.Main(["install", "chromium", "--only-shell"]).Is(0);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        page.Console += (_, message) => TestContext.Progress.WriteLine($"[browser {message.Type}] {message.Text}");

        await page.RouteAsync($"{Origin}/**", FulfillWithSiteFileAsync);
        await page.GotoAsync($"{Origin}/");

        var json = await page.EvaluateAsync<string>("""
            async ({ modelId, texts }) => {
                const { initModel, embed } = await import('/js/search-embeddings.js');
                await initModel(modelId);
                const vectors = [];
                for (const text of texts) vectors.push(await embed(text));
                return JSON.stringify(vectors);
            }
            """, new { modelId = EmbeddingModel.ModelId, texts = texts.ToArray() });
        return JsonSerializer.Deserialize<float[][]>(json) ?? [];
    }

    private static async Task FulfillWithSiteFileAsync(IRoute route)
    {
        var path = new Uri(route.Request.Url).AbsolutePath;
        if (path == "/")
        {
            // An empty page is enough, because the tests need the policy of "index.html" but not the Blazor app.
            var indexHtml = await File.ReadAllTextAsync(Path.Combine(Repository.WebRootDir, "index.html"));
            var cspMetaTag = CspMetaTag.Match(indexHtml);
            cspMetaTag.Success.IsTrue();

            // The build replaces this placeholder with a real hash. The empty page has no import map, so it is just dropped.
            var csp = cspMetaTag.Value.Replace("'sha256-{importmap}'", "");
            await route.FulfillAsync(new() { ContentType = "text/html", Body = $"<!DOCTYPE html><html><head>{csp}</head></html>" });
            return;
        }

        var filePath = Path.Combine(Repository.WebRootDir, path.TrimStart('/'));
        if (!File.Exists(filePath))
        {
            await route.FulfillAsync(new() { Status = 404 });
            return;
        }

        // Playwright does not know the MIME type of ".wasm", and the browser insists on the right one.
        var contentType = Path.GetExtension(filePath) == ".wasm" ? "application/wasm" : null;
        await route.FulfillAsync(new() { Path = filePath, ContentType = contentType });
    }
}
