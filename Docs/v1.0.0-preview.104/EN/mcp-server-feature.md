# MCP Server Feature

## Summary

Blazing Story provides an **MCP server** feature. It gives AI agents the information about the components, stories, and documentation pages of your Blazing Story app, so that the agents can generate accurate code and find the right documentation.

To see what the MCP server feature can do, watch the following introduction video.

<video controls width="100%">
  <source src="https://github.com/user-attachments/assets/1e4ced81-8d06-4714-ad89-4b0987d958c9" type="video/mp4" />
  Your browser does not support the video tag.
</video>

Currently, the MCP server feature is available only in a Blazing Story app running on Blazor Server. It is not available in a Blazing Story app running on Blazor WebAssembly.

## Available Tools

Once an AI agent is connected to the Blazing Story MCP server, the agent can use the following tools. They fall into two groups, the tools for **components and their stories**, and the tools for **custom documentation pages**.

### Component And Story Tools

These tools let an AI agent find out which components your catalog offers and how to use them. So the agent can generate code that matches the real APIs of your components, instead of guessing.

| Tool | What it does |
| --- | --- |
| `getComponents` | Lists every component in the catalog with its name, type, a short summary, its tags, and whether it is obsolete. *Gives the agent a map of what is available before it writes any code.* |
| `getComponentParameters` | Returns all parameters of a given component, with their names, types, summaries, allowed values (such as enum choices), and whether they are obsolete. *Prevents the agent from inventing non-existent parameters or passing invalid values.* |
| `getComponentStories` | Returns all stories defined for a given component, each with a ready-to-use code snippet and its tags. *Lets the agent follow your established usage patterns by learning from working examples.* |

#### Tags And Obsolete Information

Starting from v1.0.0-preview.104, these tools also return the following information. It helps the agent avoid a component or a parameter that should not be used in new code.

| Tool | Field | Description |
| --- | --- | --- |
| `getComponents` | `tags` | The tags of each component, such as `beta` (see [Story Tags And Badges](./story-tags-and-badges)). |
| `getComponents` | `obsolete` | Whether each component has the `[Obsolete]` attribute, and its message. |
| `getComponentStories` | `tags` | The tags of each story, including the tags inherited from the component. |
| `getComponentParameters` | `obsolete` | Whether each parameter has the `[Obsolete]` attribute, and its message. |

`obsolete` is an object with two fields. `isObsolete` is a boolean. `message` is the message of the `[Obsolete]` attribute, or `null` when there is no attribute or the attribute has no message. `obsolete` is always present, also when the component or the parameter is not obsolete.

```json
{
  "componentName": "OldButton",
  "componentType": "MyApp.Components.OldButton",
  "summary": "A button of the old design.",
  "tags": ["deprecated"],
  "obsolete": { "isObsolete": true, "message": "Use the NewButton component instead." }
}
```

### Custom Documentation Page Tools

These tools give the agent your hand-written custom pages and Markdown pages, such as getting-started guides, setup instructions, and design notes. So the agent can read the documentation of your own project, instead of relying on general knowledge.

| Tool | What it does |
| --- | --- |
| `getCustomPages` | Lists all custom pages and Markdown pages by title. |
| `getCustomPageContent` | Returns the full rendered content of a page identified by its title. |
| `searchCustomPages` | **Performs a full-text search across all pages and returns the most relevant ones ranked by BM25 Okapi relevance scoring**, each accompanied by a contextual snippet around the matched terms. *The agent can find the right page by keyword, without knowing its exact title. This works well even for a large set of documents.* |

## Create A New Blazing Story App With The MCP Server Feature

When you create a new Blazing Story app project, you can enable the MCP server feature by checking the "Enable the MCP server feature" checkbox in the project creation dialog.

![Creating a new Blazing Story app with the MCP Server option](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/add-a-new-project-mcp-option.png)

If you use the dotnet CLI, run the `dotnet new blazingstoryserver` command with the `-mcp` option, like below.

```shell
dotnet new blazingstoryserver -mcp
```

## Migrate Your Blazing Story App To Enable The MCP Server Feature

To enable the MCP server feature in your existing Blazing Story app, follow these steps. (The MCP server feature works only in a Blazing Story app running on Blazor Server.)

1. Upgrade your Blazing Story app project to reference the latest version of the Blazing Story NuGet package.

2. Add the `BlazingStory.McpServer` package reference to your Blazing Story app project.

   If you use Visual Studio, you can do that by right-clicking the project in the Solution Explorer and selecting "Manage NuGet Packages...", then searching for the `BlazingStory.McpServer` package and installing it.

   If you use the dotnet CLI, run the following command.

   ```shell
   dotnet add package BlazingStory.McpServer
   ```

3. Add the `AddBlazingStoryMcpServer` method call to the `Program.cs` file of your Blazing Story app project to register the MCP server services in the dependency injection container.

   ```csharp title="📄 Program.cs"
   ...
   // 👇 Add the necessary using directive for the MCP server.
   using BlazingStory.McpServer;
   ...
   var builder = WebApplication.CreateBuilder(args);
   ...
   // 👇 Add services to the container.
   builder.Services.AddBlazingStoryMcpServer();
   ...
   ```

4. Add the `MapBlazingStoryMcp` method call to the `app` object in the `Program.cs` file to register the Blazing Story MCP server middleware.

   ```csharp title="📄 Program.cs"
   ...
   app.UseHttpsRedirection();

   // 👇 Register the Blazing Story MCP server middleware.
   app.MapBlazingStoryMcp();
   app.MapStaticAssets();
   app.UseRouting();
   app.UseAntiforgery();
   ...
   ```

## Usage

The MCP server of Blazing Story uses the **Streamable HTTP** transport. It doesn't support the STDIO transport for now.

Once you have enabled the MCP server feature, the MCP server is available at the `/mcp/blazingstory` endpoint of your Blazing Story app. For example, if your app runs at `http://localhost:5000`, connect your MCP client to `http://localhost:5000/mcp/blazingstory`.

## HTTP Transport Settings

### Stateless By Default

The HTTP transport of the MCP server is **stateless** by default. The server answers each request on its own and keeps no session between requests. Every tool of the MCP server only reads your catalog, so it doesn't need a session. MCP clients that follow older revisions of the MCP specification also work without a session ID.

> [!NOTE]
> Before version 1.0.0-preview.95, the HTTP transport was stateful by default, and the server issued a session ID to each client.

### Configure The HTTP Transport

The `AddBlazingStoryMcpServer` method returns an `IMcpServerBuilder` object. To change the settings of the HTTP transport, call the `WithHttpTransport` method on it in the `Program.cs` file.

For example, if your MCP client needs a session, you can turn on the hybrid session mode like below. In this mode, the server issues a session ID to clients that follow older revisions of the MCP specification, and stays stateless for the other clients.

```csharp title="📄 Program.cs"
...
// 👇 Add the necessary using directive for the HTTP transport options.
using ModelContextProtocol.AspNetCore;
...
builder.Services.AddBlazingStoryMcpServer()
    // 👇 Configure the HTTP transport of the MCP server.
    .WithHttpTransport(options =>
    {
        options.SessionMode = HttpServerSessionMode.StatefulForInitializeClients;
    });
...
```

### Enable The Legacy SSE Transport

The legacy SSE transport (the `/mcp/blazingstory/sse` endpoint) is disabled by default. If you still need it, set the `EnableLegacySse` option to `true` together with a stateful session mode. The legacy SSE transport needs a session, so enabling it in the stateless mode throws an exception when the app starts.

```csharp title="📄 Program.cs"
...
builder.Services.AddBlazingStoryMcpServer()
    .WithHttpTransport(options =>
    {
        // 👇 The legacy SSE transport needs a stateful session mode.
        options.SessionMode = HttpServerSessionMode.StatefulForInitializeClients;
#pragma warning disable MCP9004
        options.EnableLegacySse = true;
#pragma warning restore MCP9004
    });
...
```

> [!WARNING]
> The `EnableLegacySse` option is marked as obsolete, so using it causes the MCP9004 compiler warning. The MCP C# SDK recommends it only for fully trusted clients. Use the Streamable HTTP transport whenever possible.
