using System.Text.Json;
using BlazingStory.Docs.IndexGenerator;
using Toolbelt;

namespace BlazingStory.Docs.Test;

/// <summary>
/// Locates the files of this repository that the tests read.
/// </summary>
public static class Repository
{
    private static readonly string _RootDir = FileIO.FindContainerDirToAncestor("*.slnx");

    /// <summary>The "wwwroot" folder of the site.</summary>
    public static string WebRootDir { get; } = Path.Combine(_RootDir, "Docs", "wwwroot");

    /// <summary>The source folder of the JavaScript files that the tests run on Node.js.</summary>
    public static string TestScriptsDir { get; } = Path.Combine(_RootDir, "Docs.Test", "js");

    /// <summary>
    /// Reads every page of the default documentation version that is listed in its "sidebar.json".
    /// </summary>
    public static async Task<IReadOnlyList<(string Slug, string Markdown)>> ReadDefaultVersionPagesAsync()
    {
        var contentDir = Path.Combine(_RootDir, "Docs", "Docs");
        var catalog = await ReadJsonAsync<VersionCatalog>(Path.Combine(contentDir, "versions.json"));
        var versionDir = Path.Combine(contentDir, catalog.DefaultVersion);
        var sidebar = await ReadJsonAsync<SidebarDefinition>(Path.Combine(versionDir, "sidebar.json"));

        var pages = new List<(string Slug, string Markdown)>();
        foreach (var slug in sidebar.AllSlugs)
        {
            pages.Add((slug, await File.ReadAllTextAsync(Path.Combine(versionDir, "EN", slug + ".md"))));
        }
        return pages;
    }

    private static async Task<T> ReadJsonAsync<T>(string path)
        => JsonSerializer.Deserialize<T>(await File.ReadAllTextAsync(path), JsonSerializerOptions.Web)
            ?? throw new InvalidDataException($"\"{path}\" could not be read.");
}
