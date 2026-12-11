# Getting Started

## System Requirements

.NET SDK ver.8 or later

## Example Scenario

In this example scenario, you already have a Blazor WebAssembly application project, "MyBlazorWasmApp1", that includes the "Button" component.

> [!NOTE]
> Blazing Story supports Blazor Server application projects as well as Blazor WebAssembly application projects.

```
📂 (working directory)
    + 📄 MyBlazorWasmApp1.sln
    + 📂 MyBlazorWasmApp1
        + 📄 MyBlazorWasmApp1.csproj
        + ...
        + 📂 Components
            + 📄 Button.razor
            + ...
```

## Preparation

Close all Visual Studio IDE instances (if you use Visual Studio IDE), and install the "Blazing Story" project template with the following command. (You need to run this command only once on your machine.)

```shell
dotnet new install BlazingStory.ProjectTemplates
```

## Creating A Blazing Story App And Stories

### Step 1 - Create A New Blazing Story App Project

Open the solution file (.sln) with Visual Studio, and add a new **"Blazing Story (WebAssembly App)"** project from the project templates. (In this example scenario, we name it "MyBlazorWasmApp1.Stories".)

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/add-a-new-project.png)

> [!NOTE]
> If you are working on a Blazor Server application project, add a new **"Blazing Story (Server App)"** project instead of the "Blazing Story (WebAssembly App)" project.
>
> To use the [MCP server feature](./mcp-server-feature), add a new **"Blazing Story (Server App)"** project, and check the "Enable the MCP server feature" checkbox in the project creation dialog. The MCP server feature is not available in a Blazing Story app running on Blazor WebAssembly.

If you use the dotnet CLI, run the following commands in a terminal instead. These commands assume that the current directory already has the solution file (.sln) of the existing Blazor WebAssembly app project.

```shell
# Create a new Blazing Story app
dotnet new blazingstorywasm -n MyBlazorWasmApp1.Stories
# Add the Blazing Story app project to the solution
dotnet sln add ./MyBlazorWasmApp1.Stories/
```

> [!NOTE]
> If you are working on a Blazor Server application project, run the `dotnet new blazingstoryserver` command instead.
>
> To use the MCP server feature, run the `dotnet new blazingstoryserver -mcp` command.

The file layout will be the following tree.

```
📂 (working directory)
    + 📄 MyBlazorWasmApp1.sln
    + 📂 MyBlazorWasmApp1
        + ...
    + 📂 MyBlazorWasmApp1.Stories
        + 📄 MyBlazorWasmApp1.Stories.csproj✨ 👈 Add this
```

### Step 2 - Add A Project Reference Of The Blazor Wasm App To The Blazing Story Project

Next, add a project reference from the Blazing Story app project "MyBlazorWasmApp1.Stories" to the Blazor WebAssembly app project "MyBlazorWasmApp1".

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/add-a-project-reference.png)

If you use the dotnet CLI, run the following command in a terminal instead.

```shell
dotnet add ./MyBlazorWasmApp1.Stories reference ./MyBlazorWasmApp1
```

```
📂 (working directory)
    + 📄 MyBlazorWasmApp1.sln
    + 📂 MyBlazorWasmApp1 <--- refers --+
        + ...                           |
    + 📂 MyBlazorWasmApp1.Stories ------+
        + ...
```

### Step 3 - Add A "stories" File

Add a new "stories" file to the Blazing Story app project "MyBlazorWasmApp1.Stories".

> [!TIP]
> **AI-Assisted Story Creation**
>
> You can also have an AI coding assistant scaffold stories for you. Install the Blazing Story agent skills and instruct your AI agent to create a `.stories.razor` file. See [Agent Skills](./agent-skills) for details.

A "stories" file is a normal Razor component file (.razor). It has the `[Stories]` attribute, and it contains the markup of the `<Stories>` component. You can place "stories" files in any folder of the project, but we usually place them in the "Stories" subfolder.

> [!WARNING]
> The file name of a "stories" file must end with ".stories.razor". When you build the app, Blazing Story reads the markup of each story only from the files with this name, for the "Show code" feature on the "Docs" pages. If a "stories" file has another name, its stories still work, but the "Show code" view has no code to show. See [The "Show code" View](./enhancing-documentation#the-show-code-view) for details.

In this example scenario, we write stories for the `Button` component in the "MyBlazorWasmApp1" project. So we add a new "stories" file named "Button.stories.razor" to the "Stories" subfolder of the "MyBlazorWasmApp1.Stories" project.

```
📂 (working directory)
    + 📄 MyBlazorWasmApp1.sln
    + 📂 MyBlazorWasmApp1
        + ...
    + 📂 MyBlazorWasmApp1.Stories
        + 📄 MyBlazorWasmApp1.Stories.csproj
        + 📂 Stories
            + 📄 Button.stories.razor✨ 👈 Add this
```

### Step 4 - Implement The "stories"

Write the stories in the "Button.stories.razor" file, like below.

```razor
@using MyBlazorWasmApp1.Components
@attribute [Stories("Components/Button")]

<Stories TComponent="Button">

    <Story Name="Primary">
        <Template>
            <Button Label="Button" Primary="true" @attributes="context.Args" />
        </Template>
    </Story>

</Stories>
```

See [Structure Of "stories"](./structure-of-stories) for what each part of this file means.

### Step 5 - Run It!

If you use Visual Studio, right-click the "MyBlazorWasmApp1.Stories" project in the Solution Explorer, and click the "Set as Startup Project" menu item. Then press `Ctrl` + `F5`.

If you use the dotnet CLI, run the following command in a terminal instead.

```shell
dotnet run --project ./MyBlazorWasmApp1.Stories
```

Then you will see the clone of "Storybook" built on Blazor! 🎉

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/first-run-of-blazingstory.gif)
