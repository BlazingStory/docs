using System.Runtime.CompilerServices;

namespace BlazingStory.Docs.IndexGenerator;

/// <summary>
/// Downloads the files of the embedding model and loads them.
/// </summary>
public static class EmbeddingModel
{
    /// <summary>The identifier of the model on the Hugging Face Hub.</summary>
    public const string ModelId = "Xenova/all-MiniLM-L6-v2";

    /// <summary>
    /// The default cache folder of the model files, which is under the project folder, so that the
    /// same cache is used no matter where this program is started from.
    /// </summary>
    public static string DefaultModelDir { get; } = Path.Combine(GetProjectDir(), ".model-cache");

    /// <summary>
    /// Creates an embedder from the model files in the given folder, and downloads the missing ones first.
    /// </summary>
    /// <param name="modelDir">The folder where the model files are cached.</param>
    public static async Task<MiniLmEmbedder> CreateEmbedderAsync(string modelDir)
    {
        // The quantized model file has to be the same one transformers.js v2 loads in the browser,
        // otherwise the vectors of the two sides do not match and the search results become meaningless.
        var onnxModelPath = Path.Combine(modelDir, "model_quantized.onnx");
        var vocabPath = Path.Combine(modelDir, "vocab.txt");

        Directory.CreateDirectory(modelDir);
        if (!File.Exists(onnxModelPath)) await DownloadFileAsync($"https://huggingface.co/{ModelId}/resolve/main/onnx/model_quantized.onnx", onnxModelPath);
        if (!File.Exists(vocabPath)) await DownloadFileAsync($"https://huggingface.co/{ModelId}/resolve/main/vocab.txt", vocabPath);

        return new MiniLmEmbedder(onnxModelPath, vocabPath);
    }

    private static async Task DownloadFileAsync(string url, string destinationPath)
    {
        Console.WriteLine($"Downloading {url}...");
        using var client = new HttpClient();
        using var stream = await client.GetStreamAsync(url);
        await using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write);
        await stream.CopyToAsync(fileStream);
    }

    // Keep this private. [CallerFilePath] returns the path of the caller, which has to be this file.
    private static string GetProjectDir([CallerFilePath] string sourceFilePath = "")
        => Path.GetDirectoryName(sourceFilePath) ?? Directory.GetCurrentDirectory();
}
