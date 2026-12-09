using System.Text.Json;
using BlazingStory.Docs.IndexGenerator;
using Toolbelt;
using Toolbelt.Diagnostics;

namespace BlazingStory.Docs.Test;

/// <summary>
/// Tokenizes texts on Node.js, with the same JavaScript files that the search box of the site runs in the browser.
/// </summary>
public static class BrowserTokenizer
{
    /// <summary>
    /// Normalizes and tokenizes the given texts in one Node.js process.
    /// </summary>
    /// <param name="texts">The texts to tokenize, before the normalization.</param>
    public static async Task<IReadOnlyList<TokenizedText>> TokenizeAsync(IEnumerable<string> texts)
    {
        // The texts go through files, because the console encoding can break non-ASCII characters on Windows.
        using var workDir = new WorkDirectory();
        var inputPath = Path.Combine(workDir, "input.json");
        var outputPath = Path.Combine(workDir, "output.json");
        await File.WriteAllTextAsync(inputPath, JsonSerializer.Serialize(texts));

        var scriptPath = Path.Combine(Repository.TestScriptsDir, "tokenize.mjs");
        var arguments = $"\"{scriptPath}\" \"{Repository.WebRootDir}\" \"{EmbeddingModel.ModelId}\" \"{inputPath}\" \"{outputPath}\"";
        using var process = await XProcess.Start("node", arguments).WaitForExitAsync();
        process.ExitCode.Is(0, message: process.Output);

        return JsonSerializer.Deserialize<TokenizedText[]>(await File.ReadAllTextAsync(outputPath), JsonSerializerOptions.Web) ?? [];
    }
}
