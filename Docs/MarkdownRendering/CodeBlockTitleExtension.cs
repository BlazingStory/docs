using System.Text.RegularExpressions;
using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Toolbelt.Blazor.Prismizor;
using CodeBlock = Markdig.Syntax.CodeBlock;

namespace BlazingStory.Docs.MarkdownRendering;

/// <summary>
/// Renders the <c>title="..."</c> argument of a fenced code block as a title bar above the code,
/// the same way Docusaurus does.
/// </summary>
/// <param name="languageRegistry">The registry that finds the grammar for the language name of a code fence.</param>
public sealed class CodeBlockTitleExtension(IPrismizorLanguageRegistry languageRegistry) : IMarkdownExtension
{
    public void Setup(MarkdownPipelineBuilder pipeline)
    {
    }

    public void Setup(MarkdownPipeline pipeline, IMarkdownRenderer renderer)
    {
        if (renderer is not HtmlRenderer htmlRenderer) return;
        if (htmlRenderer.ObjectRenderers.FindExact<TitledCodeBlockRenderer>() is not null) return;

        htmlRenderer.ObjectRenderers.TryRemove<CodeBlockRenderer>();
        htmlRenderer.ObjectRenderers.Add(new TitledCodeBlockRenderer(languageRegistry));
    }
}

public static class CodeBlockTitleExtensionMethods
{
    public static MarkdownPipelineBuilder UseCodeBlockTitles(this MarkdownPipelineBuilder pipeline, IPrismizorLanguageRegistry languageRegistry)
    {
        pipeline.Extensions.AddIfNotAlready(new CodeBlockTitleExtension(languageRegistry));
        return pipeline;
    }
}

internal sealed partial class TitledCodeBlockRenderer(IPrismizorLanguageRegistry languageRegistry) : CodeBlockRenderer
{
    [GeneratedRegex("title\\s*=\\s*\"(?<title>[^\"]*)\"")]
    private static partial Regex TitleArgument();

    protected override void Write(HtmlRenderer renderer, CodeBlock obj)
    {
        var title = GetTitle(obj);

        renderer.EnsureLine();
        renderer.Write("<div class=\"code-block\">");

        if (title is not null)
        {
            renderer.Write("<div class=\"code-block-title\">");
            renderer.WriteEscape(title);
            renderer.Write("</div>");
        }

        this.WriteHighlightedCode(renderer, obj);
        renderer.WriteLine("</div>");
    }

    // Highlighting here, not in the browser, is what puts the colors into the prerendered HTML.
    private void WriteHighlightedCode(HtmlRenderer renderer, CodeBlock codeBlock)
    {
        var grammar = this.ResolveGrammar((codeBlock as FencedCodeBlock)?.Info);
        var languageClass = "language-" + grammar.Id;

        renderer.Write("<pre class=\"").Write(languageClass).Write("\"><code class=\"").Write(languageClass).Write("\">");
        renderer.Write(PrismizorHighlighter.Highlight(codeBlock.Lines.ToString(), grammar, languageRegistry));
        renderer.WriteLine("</code></pre>");
    }

    // A fence with no language or an unknown one is rendered as plain text.
    private Grammar ResolveGrammar(string? language)
        => language is { Length: > 0 } && languageRegistry.TryGet(language, out var grammar) ? grammar : PrismizorLanguages.Plain;

    private static string? GetTitle(CodeBlock codeBlock)
    {
        if (codeBlock is not FencedCodeBlock { Arguments: { Length: > 0 } arguments }) return null;

        var match = TitleArgument().Match(arguments);
        return match.Success ? match.Groups["title"].Value : null;
    }
}
