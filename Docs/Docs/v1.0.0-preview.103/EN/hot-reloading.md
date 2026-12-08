# Hot Reloading [Preview] [Unstable]

Unfortunately, hot reloading does not work well with "Blazing Story" yet. Contributors are working on it, but it is not finished.

However, if you want to try it, set the `EnableHotReloading` parameter of the `BlazingStoryApp` component to `true` in your `App.razor` file.

```razor
<BlazingStoryApp EnableHotReloading="true">
    <!-- ... -->
</BlazingStoryApp>
```

After that, the changes you make in the "stories" files and in the component library projects are reflected in the preview area of "Blazing Story" without restarting the app.

But please remember that it is really unstable. In our experience, it doesn't work on a "Docs" page. Visiting a "Docs" page often stops the entire "Blazing Story" app. Once that happens, as far as we know, the only way to recover is to restart the app (when you use the `dotnet watch` command, press `Ctrl` + `R`).

That is why the hot reloading feature is still a preview feature. We are working on it, but we cannot promise that it will work well in the future.
