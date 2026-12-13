# Prefers Color Scheme

By default, the "Blazing Story" app follows the color scheme of the system, "dark" or "light". If you want the "Blazing Story" app to always use one color scheme regardless of the system, set the `AvailableColorSchemes` parameter of the `BlazingStoryApp` component in your `App.razor` file.

The `AvailableColorSchemes` parameter accepts `Both` (the default), `Light`, or `Dark`. With `Light` or `Dark`, the "Blazing Story" app is always shown in that color scheme.

```razor title="📄 App.razor"
<BlazingStoryApp 
    Assemblies="[typeof(App).Assembly]"  
    AvailableColorSchemes="AvailableColorSchemes.Light">
    @* This app is shown in the "light" mode only 👆*@
</BlazingStoryApp>
```
