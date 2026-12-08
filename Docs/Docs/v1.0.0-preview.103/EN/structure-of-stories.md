# Structure Of "stories"

- The `[Stories]` attribute on a Razor component indicates to the Blazing Story runtime that the Razor component will include stories.
- The slash-separated title string of the parameter of the `[Stories]` attribute configures the navigation tree and represents the title of the stories container (we called it "Component").
- The `<Stories>` component indicates to the Blazing Story runtime what is the target component of the story with its `TComponent` type parameter. The "Controls" panel will be built from this component-type information.
- The `<Stories>` component can include one or more `<Story>` components. The `<Story>` component has the `Name` parameter, which will be shown in the sidebar navigation tree to identify each story.
- The `<Template>` render fragment parameter inside the `<Story>` component will be rendered in the canvas area when that story is selected in the sidebar navigation tree.
- The Blazing Story runtime passes the parameters users inputted from the "Control" panel through the `context.Args` inside the `<Template>` render fragment, so you should apply it to the component by using the `@attributes=...`,  [attribute splatting syntax](https://learn.microsoft.com/aspnet/core/blazor/components/#attribute-splatting-and-arbitrary-parameters).
- The markup inside the `<Template>` render fragment is also what the "Show code" button on the "Docs" page shows. See [The "Show code" View](./enhancing-documentation#the-show-code-view).

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/structure-of-story.png)

## Stories In Another Assembly

Blazing Story looks for stories and custom pages only in the assemblies passed to the `Assemblies` parameter of the `<BlazingStoryApp>` component. The project templates pass only the assembly of the Blazing Story app itself.

```razor
<BlazingStoryApp Assemblies="[typeof(App).Assembly]" ... />
```

If your `.stories.razor` files (or custom pages) live in another project, such as a shared Razor class library, add a project reference to that project. Then add its assembly to the list. You can use any type from that project to get the assembly.

```razor
<BlazingStoryApp Assemblies="[typeof(App).Assembly, typeof(MySharedStories.Marker).Assembly]" ... />
```

> [!NOTE]
> Blazing Story does not report an error for stories in an assembly that is not listed. They simply do not appear in the sidebar.
