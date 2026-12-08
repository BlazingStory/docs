# Include Custom CSS Or JavaScript Files For Your Stories

Blazing Story renders your stories inside a preview frame (an `<iframe>`), not in the page that shows the sidebar and the toolbar. So if your stories need CSS or JavaScript files, add the `<link>` or `<script>` elements to the page of the preview frame, not to the main page.

| Hosting model | Add the elements to | Not to |
|---|---|---|
| Blazor WebAssembly | `wwwroot/iframe.html` | `wwwroot/index.html` |
| Blazor Server | `Components/Pages/IFramePage.razor` | `Components/Pages/IndexPage.razor` |

The files created from the project templates have comments that show where to add these elements.

```html title="📄 wwwroot/iframe.html"
<head>
    ...
    <!--
    If you need to add <link> or <script> elements to include CSS
    or JavaScript files for canvas views of your Stories, 
    YOU SHOULD PLACE THEM HERE, not in the "index.html" file.
    -->
    <link rel="stylesheet" href="css/blazor-ui.css" />
    ...
</head>
```
