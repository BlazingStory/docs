---
slug: /
title: Overview
---

# ![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/icon.min.64x64.svg) Blazing Story

The clone of ["Storybook"](https://storybook.js.org/) for Blazor, a frontend workshop for building UI components and pages in isolation.

[![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/social-preview.png)](https://jsakamoto.github.io/BlazingStory/)

"Blazing Story" is built **almost 100% on Blazor** (only a few JavaScript helpers are used inside it). So you don't have to care about `npm`, `package.json`, `webpack`, or any JavaScript/TypeScript code. You can create a UI catalog application **the Blazor way!**

Blazing Story also works with AI coding assistants in two ways. The [**MCP server feature**](./mcp-server-feature) gives AI agents the information about your stories and components while the app is running. The [**agent skills**](./agent-skills) teach AI tools how to write stories and addons for Blazing Story.

Once your components are in the catalog, you can protect their appearance with [**visual regression testing**](./visual-regression-testing). A project template turns every story in your app into an automated screenshot test, so you notice an unintended visual change before you ship it.

You can try it on the live demo site, <https://jsakamoto.github.io/BlazingStory/>.
