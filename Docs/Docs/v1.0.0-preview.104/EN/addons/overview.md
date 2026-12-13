# Addons Overview

## What Is An Addon?

Blazing Story supports an **addon mechanism** that lets you extend the UI with your own custom components. You can add items to the toolbar, add tabs to the addon panel below the canvas, place additional Blazor components alongside the story preview, or show labels next to the items of the sidebar, all by writing standard Blazor components.

An addon is a class that implements the `IAddon` interface. Through the `Initialize(IAddonBuilder builder)` method, the addon registers its Blazor component types with the Blazing Story runtime, which then renders them at the appropriate locations.

## Addon Component Types

There are four types of component slots that an addon can contribute to:

| Type | Location | Typical use |
|------|----------|-------------|
| **Toolbar content** | Toolbar above the story canvas | Toggle switches, drop-down menus, buttons that affect preview state |
| **Panel** | Tabs of the addon panel below the canvas | Information displays, logs, property editors |
| **Preview decorator** | Rendered alongside the story in the preview frame | Injecting CSS rules, applying JavaScript-driven side effects (e.g., background color, event interception), or rendering additional DOM content |
| **Item label** | Next to the caption of each item in the sidebar, including the search results and the history | Badges or icons that show the status of a component or a story |

## NuGet Packages

The addon API is distributed in separate NuGet packages:

| Package | Purpose |
|---------|---------|
| `BlazingStory.Addons` | Public API: `IAddon`, `IAddonBuilder`, `IAddonStore`, `GlobalArguments`, `ViewMode`, `PanelTitle` |
| `BlazingStory.Addons.BuiltIns` | Built-in addons shipped with Blazing Story |
| `BlazingStory.ToolKit` | Reusable UI components (buttons, menus, icons, etc.) and utilities for building addons. See [BlazingStory.ToolKit](./toolkit) |

> [!NOTE]
> The main `BlazingStory` package depends on `BlazingStory.Addons.BuiltIns`, which in turn depends on `BlazingStory.Addons` and `BlazingStory.ToolKit`. When using the standard Blazing Story project templates, all packages are already available. You only need to explicitly reference `BlazingStory.Addons` (and optionally `BlazingStory.ToolKit`) when creating a **separate class library project** for your own addon.

## Built-in Addons

Blazing Story comes with the following addons pre-installed:

### Toolbar Addons

| Addon | Description |
|-------|-------------|
| **Grid** | Toggles a background grid overlay on the story canvas |
| **Background** | Changes the background color of the canvas between light, dark, and transparent |
| **Measure** | Toggles measurement guides to inspect spacing and dimensions |
| **Outlines** | Highlights the outlines of all elements on the canvas |
| **Change Size** | Lets you select a preset viewport size for the canvas |
| **Vision Filter** | Simulates vision deficiencies, such as blurred vision and several types of color blindness, on the canvas |

### Panel Addons

| Addon | Description |
|-------|-------------|
| **Controls** | Displays the interactive controls panel for component parameters |
| **Actions** | Logs component events as they are fired during story interaction |
| **Accessibility** | Checks the story on the canvas with axe-core, and lists the accessibility violations with their impact and how to fix them |

### Other Addons

| Addon | Description |
|-------|-------------|
| **Tag Badges** | Shows the tags of components and stories as colored badges in the sidebar and the toolbar. See [Story Tags And Badges](../story-tags-and-badges) |

## Sharing State: GlobalArguments

A toolbar content component often needs to communicate its state to a preview decorator. For example, the **Background** addon toolbar sets a background color that the preview decorator then applies to the canvas.

This is done with "global arguments". A toolbar content component receives a `GlobalArguments` object, a dictionary-like object provided by the Blazing Story runtime, as a cascading parameter. A value that the toolbar content component writes into it is sent to the preview frame automatically. A preview decorator runs inside the preview frame, so it does not receive the `GlobalArguments` object. Instead, it receives the same values as a read-only dictionary named `"Globals"`, where every value is converted to a string.

```csharp
// Toolbar content component: write a value
[CascadingParameter]
public GlobalArguments Globals { get; set; } = default!;
...
Globals["myAddon.enabled"] = true;

// Preview decorator: read the value (it arrives as the string "True")
[CascadingParameter(Name = "Globals")]
public IReadOnlyDictionary<string, string>? Globals { get; set; }
...
if (Globals?.TryGetValue("myAddon.enabled", out var value) == true) { ... }
```

See [Creating Custom Addons](./creating-addons) for a full walkthrough.
