using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazingStory.Docs;
using BlazingStory.Docs.Services;
using Toolbelt.Blazor.Extensions.DependencyInjection;
using Toolbelt.Blazor.Prismizor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

ConfigureServices(builder.Services, builder.HostEnvironment.BaseAddress);

var host = builder.Build();
await host.Services.GetRequiredService<DocumentPreloadService>().PreloadCurrentDocumentAsync();
await host.RunAsync();

static void ConfigureServices(IServiceCollection services, string baseAddress)
{
    services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(baseAddress) });
    services.AddScoped<DocsCatalogService>();
    services.AddScoped<MarkdownService>();
    services.AddScoped<DocumentPreloadService>();
    services.AddScoped<DocsUiState>();
    services.AddSingleton<EmbeddingService>();
    services.AddScoped<SearchIndexService>();
    services.AddScoped<ThemeService>();
    services.AddScoped<AnalyticsConsentService>();
    services.AddHotKeys2();

    // The language names that the code fences of the documents use. Only the grammars listed here survive trimming.
    services.AddPrismizorLanguageRegistry(registry =>
    {
        registry.Register(PrismizorLanguages.CSharp, "cs");
        registry.Register(PrismizorLanguages.Cshtml, "razor");
        registry.Register(PrismizorLanguages.Markup, "html", "xml");
        registry.Register(PrismizorLanguages.Css);
        registry.Register(PrismizorLanguages.JavaScript, "js");
        registry.Register(PrismizorLanguages.Typescript, "ts");
        registry.Register(PrismizorLanguages.Json);
        registry.Register(PrismizorLanguages.Bash, "sh", "shell");
        registry.Register(PrismizorLanguages.Nginx);
        registry.Register(PrismizorLanguages.Markdown, "md");
    });
}
