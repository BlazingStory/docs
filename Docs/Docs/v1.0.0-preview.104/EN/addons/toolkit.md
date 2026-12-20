# BlazingStory.ToolKit

When you build addons, you will often want toolbar buttons, popup menus, icons, and other UI elements that match the look and feel of the built-in Blazing Story addons. The **`BlazingStory.ToolKit`** NuGet package provides these reusable components. In fact, all of Blazing Story's built-in addons are built using this same toolkit.

```shell
dotnet add package BlazingStory.ToolKit
```

> [!NOTE]
> If you are adding the addon directly inside your Blazing Story app project, `BlazingStory.ToolKit` is already available transitively. You only need to add the package explicitly when creating a separate class library.

## IconButton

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

## PopupMenu / MenuItem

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

The following parameters are available from v1.0.0-preview.105.

| Parameter | Type | Description |
|-----------|------|-------------|
| `MenuItem.Icon` | `SvgIconType?` | Shows an icon before the content. Use it instead of placing `<SvgIcon>` in the item by hand. |
| `PopupMenu.CloseOnClick` | `bool` | The default is `true`. Set it to `false` to keep the menu open while the user clicks items, for example in a menu with checkboxes. |

## ImportStyleSheet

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

## Badge

`Badge` renders a small label, typically placed inside a `<PanelTitle>` to add a notification indicator or counter to a panel tab.

```razor
@using BlazingStory.Addons
@using BlazingStory.ToolKit.Icons

<PanelTitle>Actions <Badge Text="@_count.ToString()" /></PanelTitle>
```

## ColorBadge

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

