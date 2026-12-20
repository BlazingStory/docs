# Story Tags And Badges

Starting from v1.0.0-preview.104, you can give tags to components and stories, such as `beta` or `new`. Blazing Story shows some of those tags as colored badges in the sidebar and the toolbar. Starting from v1.0.0-preview.105, you can also [filter the sidebar by tags](#filtering-the-sidebar-by-tags). Other tools can also read the tags, such as the [JavaScript API](./javascript-api), the [MCP server](./mcp-server-feature), and the [visual regression test project](./visual-regression-testing).

## Adding Tags

The `<Stories>` component and the `<Story>` component have the `Tags` parameter. It takes comma-separated tags.

```razor title="📄 Button.stories.razor"
@attribute [Stories("Examples/Button")]

<Stories TComponent="Button" Tags="beta, version:1.2.0">

    <Story Name="Default">
        <Template>
            <Button @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="Primary" Tags="!beta, new">
        <Template>
            <Button Primary="true" @attributes="context.Args" />
        </Template>
    </Story>

</Stories>
```

The tags work by the following rules.

- Spaces around each tag are removed, and empty entries are ignored.
- A story inherits the tags of its `<Stories>` component.
- A tag that starts with `!` removes that tag from the inherited tags.
- Tags are case-sensitive. `Beta` and `beta` are different tags.

So the example above gives the following tags.

| Item | Tags |
|------|------|
| The "Button" component and its "Docs" page | `beta`, `version:1.2.0` |
| The "Default" story | `beta`, `version:1.2.0` |
| The "Primary" story | `version:1.2.0`, `new` |

## Tag Badges

The built-in tag badges addon shows some tags as colored badges. You don't need to register it. The badges appear in the following places.

- The navigation tree of the sidebar
- The search results and the history in the sidebar
- The toolbar of the canvas page and the "Docs" page

The sidebar shows only one badge for each item. In the navigation tree, an item does not show the same badge as its parent item. It shows its next badge instead, or no badge. The search results and the history don't show the parent item, so they don't skip the badge of the parent. The toolbar shows every badge of the current page.

In the example above, the "Button" component shows the "Beta" badge in the navigation tree. The "Default" story and the "Docs" page under it show the "1.2.0" badge, because the parent already shows "Beta". The "Primary" story shows the "New" badge. In the toolbar, the "Default" story shows both "Beta" and "1.2.0".

The sidebar cuts off a long caption with an ellipsis, so that the badge stays at the right end of the row. Hover over the caption to see all of it as a tooltip.

### The Default Badges

By default, only the following tags become badges. Other tags, such as `foo`, are still kept as tags, but they show no badge.

| Tag | Text of the badge | Color |
|-----|-------------------|-------|
| `new` | New | Green |
| `alpha` | Alpha | Purple |
| `beta` | Beta | Purple |
| `rc` | RC | Purple |
| `experimental` | Experimental | Purple |
| `deprecated` | Deprecated | Orange |
| `outdated` | Outdated | Red |
| `danger` | Danger | Red |
| `code-only` | Code only | Grey |
| `version:*` | The part after `:`, for example `1.2.0` for `version:1.2.0` | Turquoise |
| `v:*` | The part after `:`, for example `2.0` for `v:2.0` | Turquoise |

When an item has more than one of these tags, the sidebar shows the badge that comes first in this table.

### Customizing The Badges

To change which tags become badges, register a `TagBadgeOptions` instance in the `OnInitialize` callback of the `<BlazingStoryApp>` component. A new `TagBadgeOptions` instance already contains the default badges in its `Badges` list. So you can add your own badges to that list, or replace the whole list.

The following example adds an "Internal" badge to the default badges.

```razor title="📄 App.razor"
@using BlazingStory.Addons.BuiltIns.TagBadges
@using BlazingStory.Configurations
@using BlazingStory.ToolKit.Icons
@using Microsoft.Extensions.DependencyInjection

<BlazingStoryApp Assemblies="[typeof(App).Assembly]"
                 OnInitialize="ConfigureBlazingStory" />

@code {
    private void ConfigureBlazingStory(IBlazingStoryBuilder builder)
    {
        var options = new TagBadgeOptions();
        options.Badges.Add(new() { Tag = "internal", Text = "Internal", Color = BadgeColor.Grey });
        builder.Services.AddSingleton(options);
    }
}
```

To show only your own badges, replace the list instead.

```csharp
builder.Services.AddSingleton(new TagBadgeOptions
{
    Badges = [new() { Tag = "internal", Text = "Internal", Color = BadgeColor.Grey }]
});
```

Blazing Story registers its own `TagBadgeOptions` instance first, and the last registration wins. So your instance replaces the default one.

Each item of `Badges` is a `TagBadge` object with the following properties.

| Property | Description |
|----------|-------------|
| `Tag` | The tag that this badge is shown for. It must match the tag exactly. A value that ends with `:*` matches every tag that starts with the part before `*`. For example, `team:*` matches `team:ui` and `team:core`. |
| `Text` | The text of the badge. It is optional. Without it, the badge shows the tag itself, or the part after `:` for a value that ends with `:*`. |
| `Color` | The color of the badge. `BadgeColor` has nine colors, `Grey`, `Green`, `Turquoise`, `Blue`, `Purple`, `Pink`, `Red`, `Orange`, and `Yellow`. |

The order of `Badges` is the priority. Each tag uses the first badge in the list that matches it. The sidebar shows the badge of the highest priority, and the toolbar shows the badges in this order.

## Filtering The Sidebar By Tags

Starting from v1.0.0-preview.105, the search field of the sidebar has the "Tag filters" button. It works like the tag filter of Storybook.

The menu lists "Documentation", which means the "Docs" pages and the custom pages, and every tag that a page has. A tag without a badge is listed too. Each item shows the number of its pages.

- To include an item, check its checkbox.
- To exclude an item, hover over it and click the "Exclude" button.
- "Select all" checks every item, and "Clear filters" removes the selection.

A page is shown when all of the following are true.

- It matches no excluded item.
- If "Documentation" is included, it is a "Docs" page or a custom page.
- If any tag is included, it has at least one of the included tags.

The filter also applies to the search results and to the keyboard navigation.

The selection is kept in the `tags` query parameter of the URL, not in the browser storage. So you can share a filtered view as a link. An excluded item has a `!` prefix, and "Documentation" is written as `$docs`.

```
?path=/story/examples-button--default&tags=beta,!outdated,$docs
```

> [!NOTE]
> Do not use `$docs` as a tag name. It would be mixed up with "Documentation".

## Obsolete Components

If the component of `<Stories TComponent="...">` has the `[Obsolete]` attribute, its stories get the `deprecated` tag automatically. So they show the "Deprecated" badge. To remove the tag, add `Tags="!deprecated"` to the `<Stories>` component.

```csharp
[Obsolete("Use the NewButton component instead.")]
public partial class OldButton { ... }
```

A stories file for an obsolete component causes the C# compiler warning CS0618. To suppress it, put the following lines at the top of the `.stories.razor` file.

```razor title="📄 OldButton.stories.razor"
@attribute [Stories("Examples/OldButton")]
@{
#pragma warning disable CS0618
}

<Stories TComponent="OldButton">
    ...
</Stories>
```

Blazing Story also shows the message of the `[Obsolete]` attribute in two places.

- As the tooltip of the "Deprecated" badge in the toolbar.
- As a "**Deprecated**: Use the NewButton component instead." note under the component name on its "Docs" page.

The note on the "Docs" page comes from the attribute itself, not from the tag. So it is shown even when `Tags="!deprecated"` removes the badge.

## Reading Tags From Code

The tags are also available outside the sidebar.

- `IStory.Tags` returns the tags of a story. The inherited tags are included, and the tags removed with `!` are not.
- An addon can read the tags of each sidebar item through `INavigationItem.Tags`, and render its own labels next to the items. See [Creating Custom Addons](./addons/creating-addons#item-label-component).
- `window.BlazingStory.getStoryIndex()` returns the tags of each entry. See [JavaScript API](./javascript-api#getstoryindex-promisestoryindex).
- The MCP server returns the tags of components and stories. See [MCP Server Feature](./mcp-server-feature#component-and-story-tools).
- The visual regression test project keeps the tags of each story, so a test can skip some stories by their tags. See [Visual Regression Testing](./visual-regression-testing#skipping-stories-by-tags).
