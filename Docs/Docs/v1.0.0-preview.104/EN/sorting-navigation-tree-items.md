# Sorting Navigation Tree Items

By default, the items at the same level of the sidebar navigation tree are sorted alphabetically by title. Components come before custom pages. (A custom page comes after all components, even if its title comes first alphabetically.)

To change the order, set the `NavigationTreeOrder` parameter of the `BlazingStoryApp` component in your `App.razor`. This parameter accepts a list built with `NavigationTreeOrderBuilder.N[...]`, like this.

```razor title="📄 App.razor"
@using static BlazingStory.Types.NavigationTreeOrderBuilder

<BlazingStoryApp Assemblies="[typeof(App).Assembly]" 
    NavigationTreeOrder="@N[
      "Welcome",                    // top-level items 
      "Components", 
         N["Layouts",               // children under "Components" 
             N["Header", "Footer"], // children under "Layouts" 
           "Button"], 
      "Templates"]" />
```

The list works by the following rules.

- Each title must match the caption shown at that level. In the example above, "Components" is a top-level item, and "Layouts" is a child of "Components".
- If an item is immediately followed by an `N[...]` group, that group specifies the order of the children of that item. This works at any depth.
- Items that are not in the list come after the listed items, in the default order (alphabetical, and components before custom pages).
- Among the children of a component, the "Docs" item and the stories always come first, in their original order. Custom pages listed among the children of a component still come after the "Docs" item and the stories.
