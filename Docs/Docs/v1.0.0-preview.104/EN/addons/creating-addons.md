# Creating Custom Addons

This page walks you through creating your own Blazing Story addon (a custom toolbar button, panel tab, preview decorator, or item label in the sidebar) step by step.

> [!TIP]
> **AI-Assisted Addon Creation**
>
> You can also have an AI coding assistant scaffold custom addons for you. Install the Blazing Story agent skills and instruct your AI agent to create and register an addon. See [Agent Skills](../agent-skills) for details.

## Prerequisites

To create a custom addon, you need to reference the `BlazingStory.Addons` NuGet package. If you are adding the addon directly inside your existing Blazing Story app project, the package is already available transitively via `BlazingStory`. If you are creating a **separate Razor Class Library (RCL)** for reuse across projects, add the package explicitly:

```shell
dotnet add package BlazingStory.Addons
```

## Step 1: Create The Razor Components

### Toolbar Content Component

A toolbar content component is a `.razor` file that renders a button, icon, or drop-down in the toolbar area. The `GlobalArguments` cascading parameter is a shared key-value store for passing state from the toolbar to the preview decorator (see [Preview Decorator Component](#preview-decorator-component) below).

```razor title="📄 MyToolbarContent.razor"
@using BlazingStory.Addons

<button @onclick="OnClick">
    @(_enabled ? "✔ Enabled" : "Disabled")
</button>

@code {
    /// <summary>Shared state container for communicating with the preview decorator.</summary>
    [CascadingParameter]
    public GlobalArguments Globals { get; set; } = default!;

    private bool _enabled = false;

    private void OnClick()
    {
        _enabled = !_enabled;
        Globals["myAddon.enabled"] = _enabled;
    }
}
```

Starting from v1.0.0-preview.104, a toolbar content component can also receive the sidebar item of the current page as an `INavigationItem` cascading value (see [INavigationItem](#inavigationitem)). It is `null` on a custom page.

```razor title="📄 MyCaptionToolbarContent.razor"
@using BlazingStory.Abstractions

@if (NavigationItem is not null)
{
    <span>@NavigationItem.Caption</span>
}

@code {
    /// <summary>The sidebar item of the current page.</summary>
    [CascadingParameter]
    public INavigationItem? NavigationItem { get; set; }
}
```

### Panel Component

A panel component is a `.razor` file that appears as a new tab in the addon panel below the canvas. Use the `<PanelTitle>` component to supply the tab label. The content of `<PanelTitle>` is shown in the tab, not inline in the markup of your component, because Blazing Story renders it through a `SectionContent`.

A panel component can receive the following cascading parameters.

| Cascading parameter | Type | Description |
|---------------------|------|-------------|
| `[CascadingParameter(Name = "Story")]` | `IStory?` | The currently displayed story |
| `[CascadingParameter]` | `ViewMode` | The page that shows the panel (see [ViewMode](#viewmode)) |

```razor title="📄 MyPanel.razor"
@using BlazingStory.Abstractions
@using BlazingStory.Addons

@* Set the tab title *@
<PanelTitle>My Panel</PanelTitle>

@* Panel body *@
<div style="padding: 16px;">
    <p>Custom panel content goes here.</p>
    <p>Current story: @Story?.Title / @Story?.Name</p>
</div>

@code {
    /// <summary>The story that is currently displayed.</summary>
    [CascadingParameter(Name = "Story")]
    public IStory? Story { get; set; }
}
```

#### When A Panel Throws An Exception

Starting from v1.0.0-preview.101, an exception in a panel on the canvas page no longer stops the whole app. Blazing Story wraps each panel in an `ErrorBoundary`.

- When a panel throws while it renders, in a lifecycle method, or in an event handler, only that panel stops. It shows "This panel stopped because of an error." and a Retry button.
- The tab title of the stopped panel becomes the name of the panel's component type, such as `MyPanel`.
- When the user selects another story, every stopped panel tries again.

> [!WARNING]
> `ErrorBoundary` cannot catch an exception thrown by `Dispose` or `DisposeAsync`. Such an exception still stops the whole app. So the `Dispose` and `DisposeAsync` methods of a panel must not throw, even when the panel failed to initialize (for example, when its JavaScript module failed to load).

### Preview Decorator Component

A preview decorator is a Blazor component that is **rendered as a sibling** of the story in the same preview frame. It does not wrap or receive the story content. Instead, it renders its own HTML (for example, a `<style>` tag, an overlay `<div>`, or nothing visible at all) and uses the cascading parameters below to react to the current story and toolbar state.

| Cascading parameter | Type | Description |
|---------------------|------|-------------|
| `[CascadingParameter(Name = "Globals")]` | `IReadOnlyDictionary<string, string>?` | Global arguments written by toolbar content components |
| `[CascadingParameter(Name = "Args")]` | `IReadOnlyDictionary<string, string>?` | The current story's control arguments |
| `[CascadingParameter(Name = "Story")]` | `IStory?` | The currently displayed story |
| `[CascadingParameter]` | `ViewMode?` | The page that shows the preview frame (see [ViewMode Inside The Preview Frame](#viewmode-inside-the-preview-frame)) |

A common pattern is to inject a `<style>` tag whose content depends on the `Globals` dictionary, similar to how the built-in Grid addon conditionally loads a stylesheet. The following example renders a CSS outline on the preview body when the toolbar toggle is on:

```razor title="📄 MyPreviewDecorator.razor"
@* Inject a CSS rule into the preview frame when the toggle is enabled. *@
@if (_enabled)
{
    <style>
        body { outline: 3px solid cornflowerblue !important; }
    </style>
}

@code {
    /// <summary>Reads global arguments written by toolbar components.</summary>
    [CascadingParameter(Name = "Globals")]
    public IReadOnlyDictionary<string, string>? Globals { get; set; }

    private bool _enabled =>
        Globals?.TryGetValue("myAddon.enabled", out var v) == true && v == "True";
}
```

> [!NOTE]
> Values in `Globals` are always serialized as strings. A `bool` written as `Globals["key"] = true` arrives in the decorator as the string `"True"`.

For side effects that require JavaScript (such as changing background color or intercepting DOM events), inject `IJSRuntime` and call your JavaScript from `OnAfterRenderAsync`, in the same way as the built-in Background and Actions addons.

### Item Label Component

Starting from v1.0.0-preview.104, an addon can render a small label, such as a badge or an icon, next to the caption of each item in the sidebar. The built-in tag badges (see [Story Tags And Badges](../story-tags-and-badges)) are made in this way.

An item label component implements the `IItemLabel` interface. It has two properties, and both of them must have the `[Parameter]` attribute. Without it, the label fails at run time.

| Property | Type | Description |
|----------|------|-------------|
| `Item` | `INavigationItem` | The sidebar item that this label is rendered for (see [INavigationItem](#inavigationitem)) |
| `Location` | `ItemLabelLocation` | `ItemLabelLocation.NavigationTree` for the navigation tree, or `ItemLabelLocation.NavigationList` for the search results and the history |

The following example shows a lock mark next to the items that have the `internal` tag.

```razor title="📄 InternalMarkLabel.razor"
@using BlazingStory.Abstractions
@using BlazingStory.Addons
@implements IItemLabel

<span title="Internal use only">🔒</span>

@code {
    /// <summary>The sidebar item that this label is rendered for.</summary>
    [Parameter]
    public INavigationItem Item { get; set; } = default!;

    /// <summary>The place where this label is rendered.</summary>
    [Parameter]
    public ItemLabelLocation Location { get; set; }
}
```

Which items get the label is decided when you register it (see [Step 2](#step-2-create-the-addon-class)). So this component does not check the tag by itself.

> [!WARNING]
> If an item label throws an exception, the whole navigation tree, or the whole list of the search results or the history, is replaced with a short error message. The rest of the app keeps working.

#### INavigationItem

`INavigationItem` (namespace `BlazingStory.Abstractions`) represents an item of the sidebar. Item labels receive it as the `Item` parameter, and toolbar contents receive it as a cascading value.

| Property | Type | Description |
|----------|------|-------------|
| `Type` | `NavigationItemType` | The kind of the item. `Container` (a folder), `Component`, `Story`, `Docs`, or `CustomPage` |
| `Caption` | `string` | The text shown for the item, for example `"Primary"` |
| `NavigationPath` | `string` | The navigation path of the item, for example `"examples-button--primary"`. For a story, a "Docs" page, or a custom page, it is also the ID in the [story index](../javascript-api) |
| `Tags` | `IReadOnlyList<string>` | The tags of the item (see [Story Tags And Badges](../story-tags-and-badges)) |
| `Parent` | `INavigationItem?` | The parent item, or `null` for an item at the top level |
| `Story` | `IStory?` | The story of the item, or `null` when the item is not a story |
| `ComponentType` | `Type?` | The type of the target component, or `null` when the item is not a component, its "Docs" page, or its story |

> [!NOTE]
> `NavigationItemType` moved from the `BlazingStory.Internals.Models` namespace to the `BlazingStory.Abstractions` namespace in v1.0.0-preview.104.

The examples above use plain HTML elements to illustrate the fundamentals. In practice, you can build polished, consistent-looking addons using the reusable components described below.

### Styling Addon Components

> [!WARNING]
> Blazor's **scoped CSS** (`*.razor.css`) is **not supported** in addon components at this time. This limitation applies to toolbar content, panel, preview decorator, and item label components.

Instead, define your styles in a regular `.css` file and load it using the `ImportStyleSheet` component from `BlazingStory.ToolKit` (described in the [next section](#importstylesheet)) or a standard `<link>` tag. This limitation may be removed in a future version of Blazing Story.

### Using The BlazingStory.ToolKit

When building addons, you will often want toolbar buttons, popup menus, icons, and other UI elements that match the look and feel of the built-in Blazing Story addons. The **`BlazingStory.ToolKit`** NuGet package provides these reusable components. In fact, all of Blazing Story's built-in addons are built using this same toolkit.

```shell
dotnet add package BlazingStory.ToolKit
```

> [!NOTE]
> If you are adding the addon directly inside your Blazing Story app project, `BlazingStory.ToolKit` is already available transitively. You only need to add the package explicitly when creating a separate class library.

#### IconButton

`IconButton` renders a toolbar-style button with a built-in SVG icon. When used with the `Active` parameter, it visually indicates an on/off state, making it perfect for toggle actions.

```razor
@using BlazingStory.Addons
@using BlazingStory.ToolKit.Buttons
@using BlazingStory.ToolKit.Icons

<IconButton Icon="SvgIconType.Grid"
            Title="Toggle grid overlay"
            Active="@_enabled"
            OnClick="OnClick" />

@code {
    [CascadingParameter]
    public GlobalArguments Globals { get; set; } = default!;

    private bool _enabled;

    private void OnClick()
    {
        _enabled = !_enabled;
        Globals["myAddon.grid"] = _enabled;
    }
}
```

The `SvgIconType` enum includes icons for common toolbar actions such as `Grid`, `Background`, `Measure`, `Outlines`, `Gear`, `ZoomIn`, `ZoomOut`, and more.

#### PopupMenu / MenuItem

`PopupMenu` shows a dropdown menu when a trigger element is clicked. Use it together with `MenuItem` to build selection menus, similar to the built-in **Background** addon.

```razor
@using BlazingStory.ToolKit.Buttons
@using BlazingStory.ToolKit.Icons
@using BlazingStory.ToolKit.Menus

<PopupMenu MarginTop="6">
    <Trigger>
        <IconButton Icon="SvgIconType.Background"
                    Title="Choose a background"
                    Active="@(_selected != "none")" />
    </Trigger>
    <MenuItems>
        <MenuItem Active="@(_selected == "light")"
                  OnClick="() => Select("light")">
            Light
        </MenuItem>
        <MenuItem Active="@(_selected == "dark")"
                  OnClick="() => Select("dark")">
            Dark
        </MenuItem>
    </MenuItems>
</PopupMenu>

@code {
    private string _selected = "none";
    private void Select(string value) => _selected = value;
}
```

You can also use `MenuItemDivider` to insert a horizontal separator between menu items.

#### ImportStyleSheet

`ImportStyleSheet` dynamically adds or removes a `<link>` stylesheet in the document. This is particularly useful in **preview decorators** where you need to conditionally load CSS based on toolbar state.

```razor
@using BlazingStory.ToolKit.Styles

<ImportStyleSheet Href="./_content/MyAddonLibrary/css/my-overlay.css"
                  Disabled="@(!_enabled)" />

@code {
    [CascadingParameter(Name = "Globals")]
    public IReadOnlyDictionary<string, string>? Globals { get; set; }

    private bool _enabled =>
        Globals?.TryGetValue("myAddon.grid", out var v) == true
        && v == "True";
}
```

When `Disabled` is `false` (i.e. the stylesheet should be active), the component injects the stylesheet via JavaScript. When `Disabled` becomes `true`, the stylesheet is removed from the document. This is exactly how the built-in **Grid** addon conditionally loads its background grid CSS.

#### Badge

`Badge` renders a small label, typically placed inside a `<PanelTitle>` to add a notification indicator or counter to a panel tab.

```razor
@using BlazingStory.Addons
@using BlazingStory.ToolKit.Icons

<PanelTitle>Actions <Badge Text="@_count.ToString()" /></PanelTitle>
```

#### ColorBadge

`ColorBadge` (available from v1.0.0-preview.104) renders a small colored badge. It looks the same as the built-in tag badges, and it supports both the light and the dark color schemes. Use it in an item label or a toolbar content component.

| Parameter | Type | Description |
|-----------|------|-------------|
| `Text` | `string` | The text of the badge (required) |
| `Color` | `BadgeColor` | The color of the badge. `Grey` (default), `Green`, `Turquoise`, `Blue`, `Purple`, `Pink`, `Red`, `Orange`, or `Yellow` |
| `Title` | `string?` | The tooltip of the badge |

```razor
@using BlazingStory.ToolKit.Icons

<ColorBadge Text="Internal" Color="BadgeColor.Blue" Title="Internal use only" />
```

## Step 2: Create The Addon Class

Now that the Razor components are ready, create a class that implements the `IAddon` interface from the `BlazingStory.Addons` namespace. Its `Initialize` method receives an `IAddonBuilder` and registers the components you created in Step 1:

```csharp
using BlazingStory.Addons;

public class MyCustomAddon : IAddon
{
    public void Initialize(IAddonBuilder builder)
    {
        // Register a toolbar content component (shown only in Story view)
        builder.AddToolbarContent<MyToolbarContent>(
            order: 1000,
            match: viewMode => viewMode == ViewMode.Story);

        // Register a panel tab component (shown only in Story view)
        builder.AddPanel<MyPanel>(
            order: 1000,
            match: viewMode => viewMode == ViewMode.Story);

        // Register a preview decorator (placed alongside the story in the preview frame)
        builder.AddPreviewDecorator<MyPreviewDecorator>();

        // Register an item label (shown next to the sidebar items that have the "internal" tag)
        builder.AddItemLabel<InternalMarkLabel>(
            order: 1000,
            match: (item, location) => item.Tags.Contains("internal"));
    }
}
```

The `match` predicate of `AddItemLabel` receives the sidebar item and the place where the label would be rendered. Return `true` to render the label for that item. For example, check `location == ItemLabelLocation.NavigationTree` to show the label only in the navigation tree.

### Order Parameter

The `order` parameter controls the position of the component relative to other registered toolbar items, panels, or item labels. Lower values appear first (further to the left in the toolbar or in the row of a sidebar item, or as earlier tabs in the panel). Item labels of the same order keep the order of registration. Built-in addons use orders in the range 100-900, so values like `1000` or higher are safe for custom addons.

### ViewMode

The `match` predicate receives a `ViewMode` value and should return `true` when the component should be visible. `ViewMode` has three members:

| Value | Description |
|-------|-------------|
| `ViewMode.Story` | The individual story canvas view |
| `ViewMode.Docs` | The documentation page view |
| `ViewMode.CustomPage` | A custom page defined by the user |

Use `ViewMode.Story` for most toolbar and panel addons. To show a component in all views, return `true` unconditionally:

```csharp
match: _ => true
```

### ViewMode Inside The Preview Frame

Starting from v1.0.0-preview.101, the same `ViewMode` enum is also used inside the preview frame. A nullable `ViewMode` value is cascaded to the stories, the layouts, and the preview decorators. It tells which page of Blazing Story shows the frame.

| Value | Meaning |
|-------|---------|
| `ViewMode.Story` | The canvas page shows the frame. |
| `ViewMode.Docs` | A Docs page shows the frame. |
| `null` | No page of Blazing Story shows the frame. For example, the frame is opened in a new tab (as in visual regression tests), or a page of another origin embeds it. |

A preview decorator, a story, or a layout can receive the value like this.

```razor
@using BlazingStory.Addons

@code {
    [CascadingParameter]
    public ViewMode? HostViewMode { get; set; }
}
```

The same preview frame can move between a Docs page and the canvas page without navigating. When that happens, the value changes and the component renders again. So a preview decorator can start some work when the frame comes to the canvas page. For example, the built-in Accessibility addon uses this value to run its check only on the canvas page.

Blazing Story renders the story only after the value is known. So `null` never means "not known yet".

## Step 3: Register The Addon

Addons are registered in the `<BlazingStoryApp>` component via the `OnInitialize` callback parameter. This callback receives an `IBlazingStoryBuilder` which exposes the `Addons` property of type `IAddonStore`:

```razor
@* e.g. App.razor in a Blazing Story app *@

<BlazingStoryApp
    Assemblies="[typeof(App).Assembly]"
    OnInitialize="builder => builder.Addons.Register<MyCustomAddon>()" />
```

To register multiple addons, use a separate method:

```razor
<BlazingStoryApp
    Assemblies="[typeof(App).Assembly]"
    OnInitialize="@ConfigureBlazingStory" />

@code {
    private void ConfigureBlazingStory(IBlazingStoryBuilder builder)
    {
        builder.Addons.Register<MyCustomAddon>();
        builder.Addons.Register<AnotherAddon>();
    }
}
```

> [!NOTE]
> The `IBlazingStoryBuilder` interface is in the `BlazingStory.Configurations` namespace. Add a `@using BlazingStory.Configurations` directive if the type is not resolved automatically.

## Complete Example

Here is a minimal end-to-end example of an addon that toggles a CSS grid overlay on the story canvas, using `BlazingStory.ToolKit` components:

```csharp title="📄 MyGridAddon.cs"
using BlazingStory.Addons;

namespace MyAddonLibrary;

public class MyGridAddon : IAddon
{
    public void Initialize(IAddonBuilder builder)
    {
        builder.AddToolbarContent<MyGridToolbar>(order: 1000,
            match: viewMode => viewMode == ViewMode.Story);
        builder.AddPreviewDecorator<MyGridDecorator>();
    }
}
```

The toolbar content component uses `IconButton` of the ToolKit, so it looks the same as the built-in toolbar buttons.

```razor title="📄 MyGridToolbar.razor"
@using BlazingStory.Addons
@using BlazingStory.ToolKit.Buttons
@using BlazingStory.ToolKit.Icons

<IconButton Icon="SvgIconType.Grid"
            Title="Toggle grid"
            Active="@_on"
            OnClick="OnClick" />

@code {
    [CascadingParameter] public GlobalArguments Globals { get; set; } = default!;
    private bool _on;

    private void OnClick()
    {
        _on = !_on;
        Globals["myGrid.enabled"] = _on;
    }
}
```

The preview decorator uses `ImportStyleSheet` of the ToolKit, to load the CSS file only while the grid is on.

```razor title="📄 MyGridDecorator.razor"
@using BlazingStory.ToolKit.Styles

<ImportStyleSheet Href="./_content/MyAddonLibrary/css/grid-overlay.css"
                  Disabled="@(!_on)" />

@code {
    [CascadingParameter(Name = "Globals")]
    public IReadOnlyDictionary<string, string>? Globals { get; set; }

    private bool _on =>
        Globals?.TryGetValue("myGrid.enabled", out var v) == true
        && v == "True";
}
```

Finally, register the addon in `App.razor`.

```razor title="📄 App.razor"
@using MyAddonLibrary

<BlazingStoryApp Assemblies="[typeof(App).Assembly]"
                 OnInitialize="b => b.Addons.Register<MyGridAddon>()">
</BlazingStoryApp>
```
