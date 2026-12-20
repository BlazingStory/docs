# Components That Depend On The App

Some components work only with help from the app around them. For example, they inject a service, they read the sign-in state, or they need a form. This page shows how to write stories for them.

## Components That Inject Services

A story runs inside your Blazing Story app, not inside the app that the component comes from. So register every service that the component injects in `Program.cs` of the Blazing Story app. Without it, the story fails with the error "There is no registered service of type ...".

You can register a substitute that returns sample data. For example, this component injects `IProductService`.

```razor title="📄 ProductList.razor"
@inject IProductService ProductService

<ul>
    @foreach (var name in _names)
    {
        <li>@name</li>
    }
</ul>

@code {
    private IReadOnlyList<string> _names = [];

    protected override async Task OnInitializedAsync() => _names = await ProductService.GetProductNamesAsync();
}
```

Write a class that implements the interface with sample data, and register it before the app is built.

```csharp title="📄 SampleProductService.cs"
public class SampleProductService : IProductService
{
    public Task<IReadOnlyList<string>> GetProductNamesAsync() =>
        Task.FromResult<IReadOnlyList<string>>(["Apple", "Banana", "Cherry"]);
}
```

```csharp title="📄 Program.cs"
builder.Services.AddScoped<IProductService, SampleProductService>();
```

If a data service is built on EF Core, another easy way is to keep the service and give its `DbContext` an in-memory database with sample data.

## Components That Use The Sign-In State

A component that uses `AuthorizeView`, or a cascading `Task<AuthenticationState>` value, needs the authorization services. For example, this component shows a different content for each user.

```razor title="📄 UserMenu.razor"
<AuthorizeView>
    <Authorized>Hello, @context.User.Identity?.Name!</Authorized>
    <NotAuthorized>Please sign in.</NotAuthorized>
</AuthorizeView>
<AuthorizeView Policy="AdminOnly">
    <button>Manage users</button>
</AuthorizeView>
```

First, add the `Microsoft.AspNetCore.Components.Authorization` package to the Blazing Story app, if the app doesn't have it yet. Next, create an `AuthenticationStateProvider` that returns a signed-out user.

```csharp title="📄 AnonymousAuthenticationStateProvider.cs"
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

public class AnonymousAuthenticationStateProvider : AuthenticationStateProvider
{
    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
}
```

Then register it, together with every policy that your components name.

```csharp title="📄 Program.cs"
builder.Services.AddAuthorizationCore(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
});
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, AnonymousAuthenticationStateProvider>();
```

Now all stories show the signed-out state. To show a signed-in state in one story, wrap the component in a `CascadingValue` of a sample `Task<AuthenticationState>`.

```razor title="📄 UserMenu.stories.razor"
@using System.Security.Claims
@using Microsoft.AspNetCore.Components.Authorization
@attribute [Stories("Examples/UserMenu")]

<Stories TComponent="UserMenu">
    <Story Name="Signed Out">
        <Template>
            <UserMenu @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="Signed In">
        <Template>
            <CascadingValue Value="_signedIn">
                <UserMenu @attributes="context.Args" />
            </CascadingValue>
        </Template>
    </Story>
</Stories>

@code {
    private readonly Task<AuthenticationState> _signedIn = Task.FromResult(new AuthenticationState(
        new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "Alice"), new Claim(ClaimTypes.Role, "admin")],
            authenticationType: "Sample"))));
}
```

The `UserMenu.razor` file also needs `@using Microsoft.AspNetCore.Components.Authorization`, either in itself or in `_Imports.razor`.

## Input Components And Forms

A component that derives from `InputText`, or from another `InputBase<T>` class, needs the `ValueExpression` parameter. The "Controls" panel cannot set an expression. So `<TextField @attributes="context.Args" />` alone fails.

Use `@bind-Value` to a field of the stories file instead, inside an `EditForm`.

```razor title="📄 TextField.stories.razor"
@using System.ComponentModel.DataAnnotations
@attribute [Stories("Examples/TextField")]

<Stories TComponent="TextField">
    <ArgType For="_ => _.Value" Hidden="true" />
    <ArgType For="_ => _.ValueChanged" Hidden="true" />
    <ArgType For="_ => _.ValueExpression" Hidden="true" />

    <Story Name="Default">
        <Template>
            <EditForm Model="_model" Context="editContext">
                <DataAnnotationsValidator />
                <TextField @bind-Value="_model.Title" @attributes="context.Args" />
            </EditForm>
        </Template>
    </Story>
</Stories>

@code {
    private readonly Entry _model = new();

    private class Entry
    {
        [Required]
        public string? Title { get; set; }
    }
}
```

- `@bind-Value` sets `Value`, `ValueChanged`, and `ValueExpression`, so hide them from the "Controls" panel.
- Add `DataAnnotationsValidator` when the story should show validation messages.
- `EditForm` has its own `context` value. Inside `<Template>`, give it another name such as `Context="editContext"`. Without it, the build fails with the RZ9999 error about the `context` name.

> [!NOTE]
> A value that you type in the component goes to the field of the stories file. It does not go back to the "Controls" panel. See [this discussion](https://github.com/jsakamoto/BlazingStory/issues/38) for the details.

## Components That Cannot Run In The Browser

In a Blazing Story app on Blazor WebAssembly, some components of a server-side app cannot be loaded in the browser. See [Referencing Blazor App Projects](./getting-started#referencing-blazor-app-projects) for these limits and how to avoid them.
