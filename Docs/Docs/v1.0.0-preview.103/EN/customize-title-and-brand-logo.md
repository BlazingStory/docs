# Customize The Title And Brand Logo

## Customize The Title

If you want to customize the title of your Blazing Story app, set the `Title` parameter of the `BlazingStoryApp` component in your `App.razor` file.

```razor title="📄 App.razor"
<BlazingStoryApp Title="My Story" ...>
</BlazingStoryApp>
```

The value of the `Title` parameter appears in the title of the browser tab and in the brand logo area at the top of the sidebar.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/change-the-title.png)

## Customize The Brand Logo

You can also replace the whole brand logo at the top of the sidebar with the `BrandLogoArea` render fragment parameter of the `BlazingStoryApp` component, like below.

```razor title="📄 App.razor"
<BlazingStoryApp Title="My Story" ...>

    <!-- replace the brand logo contents entirely. -->
    <BrandLogoArea>
        <div style="font-family:'Comic Sans MS';">
            @context.Title
        </div>
    </BrandLogoArea>

</BlazingStoryApp>
```

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/customize-brand-logo.png)

The `context` argument of the `BrandLogoArea` render fragment is the instance of the `BlazingStoryApp` component. So you can get the value of its `Title` parameter with `@context.Title`.

> [!NOTE]
> The `BlazingStoryApp` component instance is also provided as a cascading value. So any Razor component in your Blazing Story app can get it with a `[CascadingParameter]` property of the `BlazingStoryApp` type.

If you want to change only the logo icon or the URL of the link, and keep the rest of the brand logo, use the built-in `BrandLogo` component instead. The `BrandLogo` component renders the default design of the brand logo, and it has the `IconUrl`, `Url`, and `Title` parameters to customize it.

```razor title="📄 App.razor"
<BlazingStoryApp Title="My Story" ...>
    <BrandLogoArea>
        <BrandLogo IconUrl="https://github.githubassets.com/apple-touch-icon-76x76.png" Url="..." />
    </BrandLogoArea>
</BlazingStoryApp>
```

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/customize-brand-logo-icon.png)

> [!NOTE]
> By default, the `BrandLogo` component shows the `Title` parameter of the `BlazingStoryApp` component. If you set the `Title` parameter of the `BrandLogo` component, it shows that value instead.
