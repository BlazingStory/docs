# Configure Path Base

## Blazing Story WebAssembly App

When you host your Blazing Story WebAssembly App under a subpath, such as `https://example.com/foo/`, change the `href` attribute of the `<base />` element in both the `wwwroot/index.html` and `wwwroot/iframe.html` files. This attribute determines the base URL of your application.

```html
<base href="/foo/" />
```

In this example, the path base is set to `/foo/`. All relative URLs in your application are resolved against this base URL. Note that the value must end with a slash.

## Blazing Story Server App

### Deploying To Subdirectories In IIS As A Virtual Application

If you deploy your Blazing Story Server App as a virtual application in IIS, **you don't need to do anything special** to configure the path base. IIS and the ASP.NET Core Module handle the path base of a virtual application automatically, so your application works in any subdirectory without additional configuration. Just make sure that your application is configured to run as a virtual application in IIS.

!["/foo" virtual app subdirectory in IIS](assets/configure-pathbase-001-IIS.png)

!["/inetpub/wwwroot/foo" directory on the file system](assets/configure-pathbase-002-folders.png)

![The Blazor Server app running on the subpath URL, "/foo"](assets/configure-pathbase-003-app.png)

### Deploying Behind A Reverse Proxy (nginx, etc.)

If you want to deploy your Blazing Story Server App behind a reverse proxy (such as nginx, Apache, or others) under a subpath, you need to configure both the reverse proxy and the Blazing Story Server App.

#### Configure The Reverse Proxy

Configure your reverse proxy to forward requests from the target subpath to the Blazing Story Server App. **The key point is to not rewrite the URL** when forwarding the request.

Here's an example nginx configuration (`nginx.conf`):

```nginx
...
http {
    ...
    upstream blazor_backend {
        # Specify the Blazing Story Server app running in the same host.
        server 127.0.0.1:5000;
    }

    server {
        listen 80;
        server_name localhost;

        # Mount Blazor app under /foo path, without URL rewriting.
        location /foo {
            proxy_pass http://blazor_backend;
            ...
        }
    }
}
```

#### Configure The Blazing Story Server App

On the Blazing Story Server App side, add the `UsePathBase` middleware in the `Program.cs` file, so that the app handles the requests to the target subpath.

```cs
...
app.UseHttpsRedirection();

app.UsePathBase("/foo"); // Add this line

app.MapBlazingStoryMcp();
app.MapStaticAssets();
app.UseRouting();
app.UseAntiforgery();
app.MapRazorComponents<BlazingStoryServerComponent<IndexPage, IFramePage>>()
    .AddInteractiveServerRenderMode();

app.Run();
```

With this reverse proxy configuration and the `UsePathBase` middleware, your Blazing Story Server App works under the specified subpath.

You can find a complete working example that uses nginx as a reverse proxy in the following GitHub repository.

- https://github.com/BlazingStory/samples/tree/main/pathbase/nginx

### Changing The Path Base Of The Blazing Story App Component

You can also map only the Blazing Story app component to a subpath, and keep the other parts of your application at the root URL or at other paths. To do this, use the `IApplicationBuilder.Map(string pathMatch, Action<IApplicationBuilder> configuration)` method in the `Program.cs` file of your Blazing Story Server App, like below.

```cs
app.Map("/stories", appBuilder =>
{
    appBuilder.UseStaticFiles();
    appBuilder.UseRouting();
    appBuilder.UseAntiforgery();
    appBuilder.UseEndpoints(endpoints =>
    {
        endpoints.MapRazorComponents<BlazingStoryServerComponent<IndexPage, IFramePage>>()
            .AddInteractiveServerRenderMode();
    });
});
```

In this example, the Blazing Story app component is mapped to the `/stories` path. So the Blazing Story app is available at `http://<your-domain>/stories`. If you add the following code after the code above, a Blazor Server app based on the `DefaultApp.razor` application component works under the root URL.

```cs
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();
#pragma warning disable ASP0014
app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorComponents<DefaultApp>()
        .AddInteractiveServerRenderMode();
});
#pragma warning restore ASP0014
```

The result is a single server app that hosts the Blazing Story app and another Blazor Server app, each under a different path base. The following GIF shows an example of such an application.

![](assets/configure-pathbase-004-multi-apps.gif)

You can get the complete source code of the sample above from the following URL.

- https://github.com/BlazingStory/samples/tree/main/pathbase/multi-branches
