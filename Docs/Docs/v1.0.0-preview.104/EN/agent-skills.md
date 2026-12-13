# Agent Skills

Blazing Story publishes **agent skills** that help AI coding assistants write Blazing Story code for you, such as a `.stories.razor` file or a custom addon.

> [!IMPORTANT]
> The skills are maintained in a dedicated repository. **For the current list of skills and the most up-to-date instructions, refer to the source of truth:**
>
> ➡️ **https://github.com/BlazingStory/agent-skills**

<video controls width="100%">
  <source src="https://github.com/user-attachments/assets/aeea68f9-5ff0-4edf-aa57-6d6725ea88a9" type="video/mp4" />
  Your browser does not support the video tag.
</video>

## Available Skills

| Skill | What it does |
|---|---|
| `blazing-story-story` | Generates or updates a `.stories.razor` file for a Blazor UI component, including its controls, layouts, and [tags](./story-tags-and-badges) |
| `blazing-story-addon` | Generates and registers a custom addon (toolbar item, panel tab, preview decorator, or item label in the sidebar) |

Each skill is written for the latest Blazing Story at the time of its release. When your project uses an older Blazing Story, the skills avoid the features that your version does not have.

## Installation

Skills are installed through the `gh skill` subcommand of the [GitHub CLI](https://cli.github.com/). It needs GitHub CLI v2.90.0 or later.

```shell
gh skill install BlazingStory/agent-skills blazing-story-story
gh skill install BlazingStory/agent-skills blazing-story-addon

# Or install both skills at once
gh skill install BlazingStory/agent-skills --all
```

By default, `gh skill install` puts the skills into the current repository. To name your AI coding assistant, or to install the skills for all your projects, use the `--agent` and `--scope` options.

```shell
gh skill install BlazingStory/agent-skills --all --agent claude-code --scope user
```

The skills are updated for new versions of Blazing Story. To get the latest skills, run the following command.

```shell
gh skill update --all
```

See the [agent-skills repository](https://github.com/BlazingStory/agent-skills) for any other prerequisites.

## Usage

Once the skills are installed, your AI assistant uses the matching skill automatically when you ask for something like the following.

- *"Create a story for the Button component"* → triggers `blazing-story-story`
- *"Add a dark mode toggle addon"* → triggers `blazing-story-addon`

## See Also

- [MCP Server Feature](./mcp-server-feature). It gives AI agents the information about the stories and components of your app while the app is running. It works together with the agent skills, which give the general knowledge of Blazing Story.
