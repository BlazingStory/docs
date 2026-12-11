# Custom Pages & Markdown

Blazing Story allows you to add custom pages that can include any content you want. These pages will be shown in the sidebar's navigation tree. It is helpful for adding a "Welcome" page, "Getting Started" page, or any other custom page. The custom pages are a Razor component so you can use any Blazor features.

You can add a custom page by creating a new Razor component file with the `[CustomPage]` attribute, like below. (The pages only need the `CustomPage` attribute, no filename requirements like "page.custom.razor.")

```razor
@attribute [CustomPage("Examples/Getting Started")]

<h2>🚀 Getting Started</h2>
<h3>Example scenario</h3>
<p>For the example scenario, you already have a Blazor WebAssembly application project, "MyBlazorWasmApp1", that includes the "Button" component.</p>
...

```

After creating a custom page like the one above, you will see the custom page like the following example.

![Example of Custom Pages](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/example-of-custom-pages.png)

You can set the custom page's position in the sidebar navigation tree by specifying the title string of the `CustomPage` attribute parameter, which includes a slash separator. The slash separator works to represent the hierarchy of the sidebar navigation tree, like the one inside the `Stories` attribute parameter.

## Using Markdown Files For Custom Pages

In addition to Razor components, Blazing Story supports using **pure** Markdown files (.md) as Custom Pages through integration with the [**"MD2RazorGenerator"**](https://github.com/jsakamoto/MD2RazorGenerator) NuGet package [![NuGet Package](https://img.shields.io/nuget/v/MD2RazorGenerator.svg)](https://www.nuget.org/packages/MD2RazorGenerator/). This allows you to write documentation in Markdown rather than Razor syntax for a more streamlined authoring experience.

To use Markdown files as Custom Pages:

1. Add the "MD2RazorGenerator" NuGet package to your Blazing Story project. (A project created from the Blazing Story project templates already has it.)

   ```shell
   dotnet add package MD2RazorGenerator
   ```

2. Create Markdown (.md) files in your project and use YAML frontmatter with the `$attribute` key to specify the `CustomPage` attribute:

   ```markdown
   ---
   $attribute: CustomPage("Examples/Getting Started")
   ---
   ## 🚀 Getting Started
   ### Example scenario
   For the example scenario, you already have a Blazor WebAssembly application project, "MyBlazorWasmApp1", that includes the "Button" component.
   ...
   ```

3. The MD2RazorGenerator will automatically convert your Markdown files into Razor components with the `CustomPage` attribute applied.

This approach combines the simplicity of Markdown for documentation with the power of Blazor's component model.

## Code Blocks In Markdown Pages

### Syntax Highlighting

Blazing Story highlights the code blocks in Markdown pages with [Prismizor](https://github.com/jsakamoto/Toolbelt.Blazor.Prismizor), a C# port of Prism.js. The highlighting runs in .NET while the page renders, so no JavaScript is involved. Each code block also gets a "Copy" button.

> [!IMPORTANT]
> This feature needs MD2RazorGenerator version 1.3.0 or later. With an older version, the code blocks of Markdown pages are shown without colors and without the "Copy" button. If your project was created before Blazing Story 1.0.0-preview.100, update the MD2RazorGenerator package.

Blazing Story highlights the following languages by default. Write one of these names after the opening fence of a code block, such as ```` ```razor ````.

| Language | Names for the code block |
|---|---|
| HTML, XML, SVG | `markup`, `html`, `xml`, `svg` |
| CSS | `css` |
| JavaScript | `javascript`, `js` |
| Razor | `cshtml`, `razor` |
| C# | `csharp`, `cs` |

A code block with no language name or with any other name is shown as plain text.

### Highlighting More Languages

To highlight more languages, such as YAML or JSON, register them with the `AddPrismizorLanguageRegistry()` extension method in the `Program.cs` file of your Blazing Story app. For a Blazing Story WebAssembly app, this is the `Program.cs` of the project that has the `App.razor` file. You don't have to add any package for this, because the Blazing Story package brings Prismizor with it.

```csharp title="📄 Program.cs"
using Toolbelt.Blazor.Extensions.DependencyInjection;
using Toolbelt.Blazor.Prismizor;
...
builder.Services.AddPrismizorLanguageRegistry(registry =>
{
    registry.Register(PrismizorLanguages.Yaml, "yml");
    registry.Register(PrismizorLanguages.Json);
    registry.Register(PrismizorLanguages.Typescript, "ts");
    registry.Register(PrismizorLanguages.Bash, "sh", "shell");
});
```

The first argument of `Register()` is the language. `PrismizorLanguages` has one property for each language of Prism.js, named after its Prism.js language ID in Pascal case. The other arguments are extra names that code blocks can use. You can always use the language ID itself, such as `yaml` or `json`, without listing it.

Blazing Story looks for a language in the languages registered in `Program.cs` first, and then in its own default languages.

A project created from the Blazing Story project templates already has this `AddPrismizorLanguageRegistry()` call in its `Program.cs`, with no languages in it. For a project created with an older template, add the call and the two `using` directives shown above.

> [!NOTE]
> Before 1.0.0-preview.100, Blazing Story highlighted code blocks with Prism.js in the browser, and that version also highlighted JSON and TypeScript. If your Markdown pages have JSON or TypeScript code blocks, register these languages in `Program.cs` as shown above.

### Rendering Code Blocks With Your Own Component

You can render the code blocks of Markdown pages with your own Razor component instead of the one of Blazing Story. For example, you may want to show a file name above a code block, or use another highlighter. To do this, set the type name of your component to the `MD2RazorCodeBlockComponent` MSBuild property in the project file (.csproj) of your Blazing Story app.

```xml title="📄 MyBlazorWasmApp1.Stories.csproj"
<PropertyGroup>
  <MD2RazorCodeBlockComponent>MyBlazorWasmApp1.Stories.Shared.MyCodeBlock</MD2RazorCodeBlockComponent>
</PropertyGroup>
```

Blazing Story uses its own component only when this property is not set. Your component receives the `Code`, `Language`, `Arguments`, and `AdditionalAttributes` parameters. See ["Rendering Code Blocks with Your Own Component"](https://github.com/jsakamoto/MD2RazorGenerator#rendering-code-blocks-with-your-own-component) in the README of MD2RazorGenerator for the details of each parameter.

The following component shows the file name of a code block such as ```` ```yaml title="config.yml" ````, and highlights the code with Prismizor.

```razor title="📄 Shared/MyCodeBlock.razor"
@using System.Text.RegularExpressions
@using Toolbelt.Blazor.Prismizor
@inject IPrismizorLanguageRegistry LanguageRegistry

@if (_fileName is not null)
{
    <div class="code-block-file-name">📄 @_fileName</div>
}
<pre @attributes="AdditionalAttributes"><code class="language-@Language">@_highlightedCode</code></pre>

@code {
    [Parameter] public string Code { get; set; } = "";

    [Parameter] public string Language { get; set; } = "";

    [Parameter] public string? Arguments { get; set; }

    [Parameter(CaptureUnmatchedValues = true)] public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string? _fileName;

    private MarkupString _highlightedCode;

    protected override void OnParametersSet()
    {
        // Take the file name from an opening fence such as ```yaml title="config.yml"
        var match = Regex.Match(Arguments ?? "", "title=\"(?<name>[^\"]*)\"");
        _fileName = match.Success ? match.Groups["name"].Value : null;

        var grammar = LanguageRegistry.TryGet(Language, out var found) ? found : PrismizorLanguages.Plain;
        _highlightedCode = new(PrismizorHighlighter.Highlight(Code, grammar, LanguageRegistry));
    }
}
```

Please note the following points.

- Your component renders the whole code block, including the `<pre>` and `<code>` elements. Blazing Story adds neither its highlighting nor its "Copy" button to it.
- The `IPrismizorLanguageRegistry` service that your component injects has only the languages registered in `Program.cs`. The default languages of Blazing Story are not in it. So register every language that your Markdown pages use, including HTML, Razor, and C#.

  ```csharp title="📄 Program.cs"
  builder.Services.AddPrismizorLanguageRegistry(registry =>
  {
      registry.Register(PrismizorLanguages.Markup, "html");
      registry.Register(PrismizorLanguages.Cshtml, "razor");
      registry.Register(PrismizorLanguages.CSharp, "cs");
      registry.Register(PrismizorLanguages.Yaml, "yml");
  });
  ```

- The stylesheet of Blazing Story still styles a `<pre>` element that has a `<code>` element in a custom page. It also colors the token classes that Prismizor and Prism.js output. So a component that renders this structure, like the one above, looks the same as the default one. Style any other elements, such as the file name above, by yourself.
- This setting changes only the code blocks of Markdown pages. The "Show code" view on the "Docs" pages and the Accessibility panel always use the code view of Blazing Story, and you can't replace it.
