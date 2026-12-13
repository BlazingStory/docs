# Enhancing Documentation

By default, the "Docs" pages in Blazing Story do not contain detailed descriptions. This page explains how to add descriptions to the parameters, the components, and the stories, and what the "Show code" view of the "Docs" pages shows.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/docs-page-with-no-description.png)

## Adding Descriptions To Parameters

To add descriptions of component parameters to the "Docs" pages, write a summary of each parameter in the .razor file of your UI component, in the ["XML documentation comment"](https://learn.microsoft.com/dotnet/csharp/language-reference/xmldoc/) format, as shown below.

```razor
@code {
    ...
    // 👇 Add these triple slash comments.
    //    See also: https://learn.microsoft.com/dotnet/csharp/language-reference/xmldoc/

    /// <summary>
    /// Set a text that is button caption.
    /// </summary>
    [Parameter, EditorRequired]
    public string? Text { get; set; }

    /// <summary>
    /// Set a color of the button. <see cref="ButtonColor.Default"/> is default.
    /// </summary>
    [Parameter]
    public ButtonColor Color { get; set; } = ButtonColor.Default;
    ...
```

Next, turn on the generation of the XML documentation file in the project file (.csproj) of your UI component library.

If you use Visual Studio, turn on the "Documentation file - Generate a file containing API documentation" option in the properties window of the project. You can find that option in the "Build" > "Output" category, or by searching for "Documentation file" in the properties window.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/configure-xml-doc-comment.png)

Or, set the `<GenerateDocumentationFile>` MSBuild property to `true` in the project file (.csproj) of your UI component library, like below.

```xml
<!-- 📄 This is a project file (.csproj) of your UI component library -->
<Project Sdk="Microsoft.NET.Sdk.Razor">
  <PropertyGroup>
    ...
    <!-- 👇 Add this entry. -->
    <GenerateDocumentationFile>True</GenerateDocumentationFile>
    ...
```

After doing that, the XML documentation comments you added to parameters will appear on the "Docs" pages.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/docs-page-with-parameter-description.png)

## Adding Descriptions To Components

To add a description of the component itself, rather than of each of its parameters, create a partial class file for the .razor file. (A .razor file has no place to write an XML documentation comment for the component class.)

For example, if you have a "Button.razor" component, add a "Button.razor.cs" file next to it, and write the summary of the component in that file, as shown below.

```csharp
// 📄 This is a partial class file "Button.razor.cs" 
//     of the "Button.razor" Razor component file.

// 👇 Add the triple slash comments to the component class.

/// <summary>
/// This is basic button component.
/// </summary>
public partial class Button
{
}
```

After doing that, the summary of the component will appear on the "Docs" pages.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/docs-page-with-component-description.png)

## Adding Descriptions To Individual Stories

You can also add a description to each story. This is useful to explain the purpose of a particular story.

To add a description to a story, use the `<Description>` render fragment parameter of the `<Story>` component in your `.stories.razor` file. The content of the `<Description>` render fragment is rendered on the "Docs" page, below the name of the story.

Here's an example of how to add a description to a story:

```razor
    ...
    <Story Name="Default">
        <!--
        👇 Add a description for this story inside 
        the <Description> render fragment, as shown below:
        -->
        <Description>
            <b>Description:</b>
            <span>
            This section describes the usual usage of
            the <code>&lt;IconButton&gt;</code> component.
            </span>
        </Description>
        ...
```

This will display the provided HTML content as the description for the "Default" story on the "Docs" page, as shown below:

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/docs-page-with-story-description.png)

You can use any HTML markup within the `<Description>` render fragment to format your story's description.

## Marking A Component As Deprecated

Starting from v1.0.0-preview.104, if a component has the `[Obsolete]` attribute, its "Docs" page shows a "**Deprecated**" note under the component name, together with the message of the attribute. Its stories also get the "Deprecated" badge. See [Obsolete Components](./story-tags-and-badges#obsolete-components) for details.

## The "Show code" View

Each story preview on a "Docs" page has a "Show code" button. It opens a view that shows the markup inside the `<Template>` of that story. The values of the story's arguments are filled in as attributes, and the code is highlighted as Razor.

When you build the Blazing Story app, Blazing Story cuts this markup out of each file whose name ends with `.stories.razor`, and embeds it into the app's assembly. Nothing else of the file goes into the assembly, not even its file path. (Versions before 1.0.0-preview.100 embedded the whole `.stories.razor` files, and the path of the project folder where the app was built.)

> [!NOTE]
> The code view is part of Blazing Story, and you can't replace it with your own component. The `MD2RazorCodeBlockComponent` setting described in [Custom Pages & Markdown](./custom-pages-and-markdown#rendering-code-blocks-with-your-own-component) changes only the code blocks of Markdown pages.
