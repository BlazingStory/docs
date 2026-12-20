# Structure Of "stories"

The following picture shows a "stories" file and where each part of it appears in the Blazing Story app. The list below the picture explains each part.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/structure-of-story.png)

- The `[Stories]` attribute on a Razor component tells the Blazing Story runtime that the Razor component contains stories.
- The parameter of the `[Stories]` attribute is a slash-separated title string. It decides the position in the navigation tree, and it is the title of the stories container (we call it a "Component").
- The `TComponent` type parameter of the `<Stories>` component tells the Blazing Story runtime which component the stories are for. The "Controls" panel is built from this component type.
- The `<Stories>` component can include one or more `<Story>` components. The `Name` parameter of the `<Story>` component identifies each story, and it is shown in the sidebar navigation tree.
- The `<Template>` render fragment parameter inside the `<Story>` component is rendered in the canvas area when that story is selected in the sidebar navigation tree.
- The Blazing Story runtime passes the parameter values that users enter in the "Controls" panel through `context.Args` inside the `<Template>` render fragment. So apply them to the component with `@attributes="context.Args"`, the [attribute splatting syntax](https://learn.microsoft.com/aspnet/core/blazor/components/#attribute-splatting-and-arbitrary-parameters).
- The markup inside the `<Template>` render fragment is also what the "Show code" button on the "Docs" page shows. See [The "Show code" View](./enhancing-documentation#the-show-code-view).

To learn how to configure the "Controls" panel and the initial values of the parameters, see [Configure Arguments](./configure-arguments). To give tags such as `beta` or `new` to components and stories, see [Story Tags And Badges](./story-tags-and-badges). For components that need services, the sign-in state, or a form, see [Components That Depend On The App](./components-with-dependencies).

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
