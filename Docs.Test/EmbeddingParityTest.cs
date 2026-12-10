using BlazingStory.Docs.IndexGenerator;

namespace BlazingStory.Docs.Test;

/// <summary>
/// Checks that the index generator and the browser side compute nearly the same vector for the same text.
/// </summary>
public class EmbeddingParityTest
{
    // Measured values are 0.9986 on average and 0.994 at worst. Using the fp32 model on one side gives 0.9916 and 0.973.
    private const double MinAverage = 0.995;

    private const double MinWorst = 0.99;

    [Test]
    public async Task VectorsOfBothSides_AreNearlyEqual_Test()
    {
        using var embedder = await EmbeddingModel.CreateEmbedderAsync(EmbeddingModel.DefaultModelDir);
        string[] texts = [.. SampleTexts.HandPicked, .. await SampleTexts.GetDefaultVersionChunksAsync(embedder)];

        var browserVectors = await BrowserEmbedder.EmbedAsync(texts);
        browserVectors.Count.Is(texts.Length);

        var similarities = texts
            .Zip(browserVectors, (text, browserVector) => (Text: text, Value: Dot(embedder.Embed(MarkdownChunker.NormalizeForEmbedding(text)), browserVector)))
            .OrderBy(similarity => similarity.Value)
            .ToArray();
        var worst = similarities[0];
        var average = similarities.Average(similarity => similarity.Value);
        var summary = $"Average: {average:F4}, worst: {worst.Value:F4} ({worst.Text})";
        TestContext.Out.WriteLine(summary);

        (average >= MinAverage).IsTrue(message: summary);
        (worst.Value >= MinWorst).IsTrue(message: summary);
    }

    private static float Dot(float[] a, float[] b)
    {
        a.Length.Is(b.Length);
        return a.Zip(b, (x, y) => x * y).Sum();
    }
}
