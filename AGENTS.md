# Blazing Story Docs (Blazor)

Documentation site for [Blazing Story](https://github.com/jsakamoto/BlazingStory) (a Storybook clone for Blazor). A .NET 11 Blazor WebAssembly single-page app that fetches versioned Markdown from `wwwroot` at runtime and renders it client-side.

## Project layout

- `Docs/` — the Blazor WASM app (`BlazingStory.Docs.csproj`).
  - `Pages/DocPage.razor` — the route of every documentation page (`/` and `/{*Path}`) that resolves `{version}/{slug}` from the URL, loads the sidebar and Markdown, and renders the page.
  - `Pages/VersionsPage.razor` — the page at `/versions` that lists every entry of `versions.json`. The router picks it over the catch-all route of `DocPage`. Each entry links to the landing page of its version, which is the `defaultSlug` of that version's `sidebar.json`, because a bare version folder URL such as `v1.0.0-preview.103/` has no prerendered file to serve on GitHub Pages.
  - `Pages/PrivacyPage.razor` — the page at `/privacy` that says what data the site collects and lets the visitor change the choice about Microsoft Clarity (see Analytics below).
  - `Layout/` — chrome components: `Sidebar`, `TableOfContents`, `NavBar`, `SearchBox`, `Breadcrumbs`, `DocPagination`, `VersionSelector`, `ThemeToggle`, `SiteFooter`, `ConsentBanner`, `ConsentButtons`, `MainLayout`.
  - `Services/`
    - `DocsCatalogService` — fetches and caches `Docs/versions.json` and each version's `sidebar.json`.
    - `MarkdownService` — fetches a `.md` file, strips YAML front matter, runs it through the Markdig pipeline, and caches the rendered `DocContent`.
    - `DocumentPreloadService` — run once from `Program.cs` right after `builder.Build()` and before `RunAsync()`. It resolves the requested URL and warms `DocsCatalogService`/`MarkdownService`'s caches for that page, using the same scoped instances `DocPage` reads from, so the first WASM render already has the document instead of flashing blank over the prerendered HTML (see Prerendering below).
    - `SearchIndexService`, `EmbeddingService` — the vector search (see below).
    - `DocRoutes` — the single source of truth for every URL/path shape (version catalog, sidebar file, markdown file, content/asset file, doc link) and for parsing a raw URL path into `(version, slug)` via `ResolveDocPath`, used by both `DocPage` and `DocumentPreloadService`. Route logic changes belong here. Every URL it builds for a real file also carries a `?v={commit}` cache buster, read once from this assembly's `AssemblyInformationalVersion`, where the .NET SDK writes the Git commit of the build on its own. That is what keeps a published build from reading an older build's `.md`, `.json`, or `.vec` out of the browser cache. Append it inside `DocRoutes` and nowhere else, because `DocPage`'s `<link rel="preload">` hints and the `HttpClient` fetches have to end up with the very same URL, or every file is downloaded twice.
    - `DocsUiState`, `ThemeService` — sidebar open/close and light/dark theme state.
    - `AnalyticsConsentService` — the choice of the visitor about Microsoft Clarity, and the project ID of it (see Analytics below).
  - `Models/` — POCOs deserialized from `versions.json` / `sidebar.json`, plus `DocContent`/`TocEntry`.
  - `MarkdownRendering/`
    - `DocumentPostProcessor` rewrites relative Markdown links/images into app routes, extracts the H1 title, and builds the H2/H3 table of contents.
    - `CodeBlockTitleExtension` is the Markdig extension for Docusaurus-style code fence titles. Its renderer also highlights every code block with Prismizor (the `Toolbelt.Blazor.Prismizor` package, a C# port of Prism.js). The prerendered HTML therefore already has the colors, and no JavaScript runs for them.
    - The language names that code fences may use are registered in the Prismizor language registry (`IPrismizorLanguageRegistry`) by `AddPrismizorLanguageRegistry` in the `ConfigureServices` method of `Program.cs`. `MarkdownService` hands that registry to `CodeBlockTitleExtension`, whose renderer finds the grammar of a fence with `TryGet`. A fence with no language or an unknown one gets the plain text grammar (`PrismizorLanguages.Plain`). Register a language there when a fence uses one that is not listed yet. Every registered grammar survives trimming, so keep the list to the languages the documents really use. Keep the call inside `ConfigureServices`, because the prerenderer runs that method and not the rest of `Program.cs`.
  - `ts/` — TypeScript sources (`js/site.ts`, `js/theme-initializer.ts`, `js/search-embeddings.ts`, `js/clarity-consent.ts`, plus ambient `.d.ts` files under `lib/` and `types/`), compiled by `tsc` (`Docs/tsconfig.json`, `rootDir: ./ts` → `outDir: ./wwwroot`) into `wwwroot/js/*.js`. Those `.js` files are not committed; the `CompileTypeScript` target of `BlazingStory.Docs.csproj` runs `tsc` for you, `npm ci` included, whenever a `.ts` is newer than the `.js` beside it. Editing a `.ts` is the whole job, and running `npm run build` in `Docs/` by hand is only ever a shortcut.
  - `Docs/` (that is, `Docs/Docs/` from the repository root) — the actual content, **not** the razor app. It sits beside `wwwroot/` rather than inside it, and an item group in `BlazingStory.Docs.csproj` turns it into Static Web Assets served at `/Docs`, so the URLs are the same as if it were `wwwroot/Docs/` and `dotnet publish` copies it there:
    - `versions.json` — `{ defaultVersion, versions: [{ version, displayText }] }`.
    - `v{version}/sidebar.json` — `{ defaultSlug, sections: [{ displayText, items: [{ slug, displayText }] }] }` per version.
    - `v{version}/EN/*.md` (+ `addons/*.md`, `assets/*`) — the Markdown content and images for that version. Only `EN` exists today (see `DocRoutes.Language`).
    - `v{version}/search-index.json` + `search-index.vec` — the vector search index of that version. Generated at build time and **not committed** (see below).
- `Docs.IndexGenerator/` — the console app that builds those index files (`BlazingStory.Docs.IndexGenerator.csproj`).
  - `MarkdownChunker` — splits a Markdown file into the chunks that get indexed.
  - `MiniLmEmbedder` — turns a chunk into a 384 dimension vector with the all-MiniLM-L6-v2 ONNX model.
  - `EmbeddingModel` — downloads the model files into the cache folder and loads them.
  - `.model-cache/` — the downloaded model files, ignored by Git.
- `Docs.Test/` — the NUnit test project (`BlazingStory.Docs.Test.csproj`). See Tests below.
- `jsmodules/transformers/` — a standalone esbuild + `dts-bundle-generator` project (own `package.json`, not under `Docs/`) that bundles `@huggingface/transformers` into the browser-ready `Docs/wwwroot/lib/transformers/transformers.min.js` and its `Docs/ts/lib/transformers/transformers.min.d.ts`, consumed by `Docs/ts/js/search-embeddings.ts`. It also supplies `Docs/wwwroot/lib/transformers/ort-wasm-simd-threaded.wasm`, the ONNX runtime the bundle loads. None of those three files is committed, nor are `dist/` and `node_modules/`: `TransformersBundle.targets` beside that `package.json` is imported by `BlazingStory.Docs.csproj` and builds them, `npm ci` included, whenever they are missing or older than the npm project. That is why the build needs Node.js on the PATH and why the first build after a clone takes a couple of minutes.
- `.github/workflows/gh-pages.yml` — builds and publishes the site to GitHub Pages once `test.yml` has passed on a push to `main` (see Prerendering below).
- `THIRD-PARTY-NOTICES.txt` (repo root) — linked from `Docs/Layout/SiteFooter.razor` and `README.md`.

## How content resolves

`DocPage.razor` parses the URL path as `{version}/{slug}`; if the first segment isn't a known version it falls back to `versions.json`'s `defaultVersion` and treats the whole path as the slug. The default version's docs are served at the bare slug (no version prefix) — see `DocRoutes.Doc`. Every relative link/image in a Markdown file is rewritten at render time by `DocumentPostProcessor.RewriteLinks`, so authors write plain relative Markdown links/paths and never hand-craft app routes.

## Adding or editing a documentation page

1. Add/edit the `.md` file under `Docs/Docs/v{version}/EN/`. Images go in that version's `assets/` folder; link to them with a relative path.
2. Add the page to the matching `sidebar.json` (`slug` = filename without `.md`, relative to the `EN` folder — e.g. `addons/overview`). A page not listed in `sidebar.json` cannot be reached from the sidebar and its prev/next pagination won't include it, even if the file exists.
3. Only touch `versions.json` / create a new `v{version}` folder when cutting a new documentation version, not for routine content edits — existing published versions are treated as frozen snapshots (each has its own copy of every file). See "When to cut a new documentation version" below for when a release needs one.
4. Admonitions use GFM alert syntax (`> [!NOTE]`, `> [!TIP]`, `> [!IMPORTANT]`, `> [!WARNING]`, `> [!CAUTION]`), not Docusaurus `:::` fences — `UseAlertBlocks()` in `MarkdownService` is what renders these.
5. Code fences use a language name registered with `AddPrismizorLanguageRegistry` in `Program.cs` (`csharp`, `bash`, `cshtml`, `markup`, and so on, or aliases such as `cs`, `sh`, `razor`, and `html`). Any other name is rendered as plain text.
6. Nothing has to be done about the search index. The next build regenerates the index of any version whose `.md` files or `sidebar.json` changed.

## When to cut a new documentation version

Blazing Story ships new releases often, and every documentation version adds one more entry to the version selector and one more search index to the build. So a release gets its own documentation version only when the text of the current version would mislead its readers.

- Cut a new version when the release changes or removes something that the current version documents. For example, an API is renamed or removed, a default value changes, or the steps to do something are different now.
- Do not cut one when the release only adds something. Write the new feature into the current version and name the release it came with, for example "Available since 1.0.0-preview.105". Readers on an older release can then see that they do not have it yet.

### Keeping the version selector short

`Layout/VersionSelector.razor` lists only the five newest entries of `versions.json` (`RecentVersionCount`). When the reader is on an older version, that version is listed too, so the menu can mark it as active. The last entry, "Older versions", opens `Pages/VersionsPage.razor`, which lists every version.

A later option is an `archived` flag on an entry of `versions.json`. An archived version would not appear in the version selector but only in `Pages/VersionsPage.razor`, and `Docs.IndexGenerator` and `SearchBox` would skip it, so it would have no search index. Its pages would still open at their URLs, so links from outside keep working. Take this step when the list of versions or the build time grows too large. As a reference point, in December 2026 the index generator took about 6.5 seconds on GitHub Actions for 10 versions with 1,058 chunks. Every build there runs on a fresh checkout, so the timestamp check of the generator never skips a version, and that time grows with every version.

## Vector search

The search box in the navbar finds documentation by meaning rather than by keyword, with no server involved. It works in two halves that have to agree with each other.

- **At build time**, `Docs.IndexGenerator` reads `versions.json`, then each version's `sidebar.json` for the list of pages, and splits every page into chunks at its H2 headings. Each chunk becomes a 384 dimension vector, written to `search-index.vec` (raw little endian float32, no header, one chunk after another), while `search-index.json` holds the matching metadata in the same order. An MSBuild target in `BlazingStory.Docs.csproj` runs this before `Restore` and `Build`, and the generator skips any version that is already up to date.
- **At runtime**, `SearchBox` warms the model and the index up in the background a second after its first render, and again after every version switch, never as part of the startup itself, because the model is a 23 MB download. Focusing the search box cuts that wait short, and the search popup says it is still loading until the warm-up of the current version finishes. `EmbeddingService` turns the typed text into a vector through transformers.js, and `SearchIndexService` scores it against the current version's chunks with a dot product, which is the cosine similarity because every vector is L2 normalized.

Four things have to stay in step, and getting any of them wrong produces no error at all, only meaningless search results:

1. **The model is pinned on both sides.** `Docs/ts/js/search-embeddings.ts` (compiled to `wwwroot/js/search-embeddings.js`) asks transformers.js for the `q8` model on the `wasm` device, which is `model_quantized.onnx`, the file the generator downloads. Changing either side alone breaks every result without any error. WebGPU is left out on purpose. A search embeds one short text, which takes a few milliseconds on the CPU, while WebGPU needs a larger runtime and defaults to the 90 MB fp32 model. That is why `jsmodules/transformers/package.json` replaces `onnxruntime-web/webgpu` with `onnxruntime-web/wasm` when it bundles. It also lists `onnxruntime-web` as a direct dependency, which has to stay the exact version that `@huggingface/transformers` depends on.
2. **Symbols are stripped on both sides.** `Microsoft.ML.Tokenizers` drops every Unicode symbol character (`<`, `>`, `=`, `→`, …) while the tokenizer of transformers.js keeps each as its own token, so both sides remove them first: `MarkdownChunker.NormalizeForEmbedding` and the `[\p{S}\p{Pc}]` replacement in `search-embeddings.ts`. Connector punctuation (`\p{Pc}`, mostly `_`) goes too, since `Microsoft.ML.Tokenizers` keeps it inside a word (`my_component` → `my` `##_` `##com` …) while transformers.js splits the word at it (`my` `_` `component`). The same normalization also collapses line feeds, which the two tokenizers likewise disagree about. Accents are removed by the tokenizers themselves, not by that normalization. transformers.js always does it, and `Microsoft.ML.Tokenizers` does it because `MiniLmEmbedder` sets `RemoveNonSpacingMarks`. Remember to edit the `.ts` source, not the compiled `.js`, which the next build overwrites.
3. **Heading anchors have to match what the app renders.** The search results deep link to `#{anchor}`, so `MarkdownChunker` has to keep using `UseAutoIdentifiers(AutoIdentifierOptions.GitHub)` and has to keep stripping front matter exactly like `MarkdownService.StripFrontMatter` does. Leaving the front matter in turns it into a thematic break plus a setext heading, which shifts every heading id of the document.
4. **Fenced code blocks are left out of the vectors** on purpose, since averaging a mass of code tokens into a vector pulls every code heavy chunk toward the same spot of the embedding space. Inline code stays, because it is part of a sentence.

`Docs.Test` checks that the two sides still agree (see Tests below). To look into a single sentence by hand, embed it on each side and compare: `dotnet run --project Docs.IndexGenerator/BlazingStory.Docs.IndexGenerator.csproj -- --embed "some sentence"` normalizes the text the same way, then prints it with its token ids and its vector, and the same text can be run through the compiled `js/search-embeddings.js` in the browser console. The token ids have to be identical. The vectors agree to about 0.994 or better as a dot product, and to 0.9986 on average, not exactly, because ONNX Runtime and onnxruntime-web run the quantized model with different kernels. Mixing up the quantized and fp32 model files lowers those only to 0.973 and 0.9916, so judge by many sentences, not by one. `--dump` prints how every page was split into chunks.

## Prerendering and deployment

`Docs/BlazingStory.Docs.csproj` references `BlazorWasmPreRendering.Build` and `PublishSPAforGitHubPages.Build`, so `dotnet publish` (not `dotnet build`/`dotnet run`) renders every route to static HTML and rewrites the SPA fallback for GitHub Pages. `.github/workflows/gh-pages.yml` runs when `.github/workflows/test.yml` has succeeded for a push to `main` (it checks out the commit that the tests ran on, via `workflow_run.head_sha`): it installs the `wasm-tools` workload, runs `dotnet publish Docs/BlazingStory.Docs.csproj -o public -p GHPages=true`, and uploads `public/wwwroot` as an artifact with `actions/upload-pages-artifact`. A second job, `deploy`, hands that artifact to GitHub Pages with `actions/deploy-pages`. This needs two repository settings. The source of GitHub Pages has to be "GitHub Actions", and the `github-pages` environment has to allow the `main` branch. Because the served HTML is prerendered, `Program.cs` runs `DocumentPreloadService` right after `builder.Build()` so the WASM app's first render already has the same document the prerenderer produced, instead of flashing blank while it refetches.

The prerenderer runs the same components with the same lifecycle methods, with the notable exception of `OnAfterRender`, and it has no browser behind it. So anything that needs one belongs in `OnAfterRender`, which is where `SearchBox` starts its search warm-up and `DocPage` scrolls to an anchor, and markup that has to look different until the runtime arrives asks `OperatingSystem.IsBrowser()`, which is how `SearchBox` renders itself disabled and `DocPage` emits its preload hints. Neither of those shows up in a `dotnet build` or `dotnet run`, so a change around startup, JavaScript interop, or the first render wants a `dotnet publish` before it is believed.

## Content Security Policy

`Docs/wwwroot/index.html` carries its CSP as a `<meta http-equiv="Content-Security-Policy">` tag, not a response header, because GitHub Pages serves only static files and cannot add headers. That also means `frame-ancestors`, `report-*`, and `sandbox` are pointless there — a `<meta>` CSP silently ignores them per spec — so the policy omits them rather than implying protection it does not provide.

Blazor's import map is an inline `<script type="importmap">`, which a strict `script-src` (no `'unsafe-inline'`) blocks outright; adding a `nonce` attribute is not an option either, since the SDK refuses to generate the import map when the tag already carries one. `Toolbelt.Blazor.WebAssembly.ExtensibleGateway.ImportMapExtension` (see its [README](https://github.com/jsakamoto/Toolbelt.Blazor.WebAssembly.ExtensibleGateway.ImportMapExtension), and the background at <https://zenn.dev/j_sakamoto/articles/86150707a01533>) is what makes this work: it replaces the `Microsoft.AspNetCore.Components.WebAssembly.DevServer` package reference (via its companion `Toolbelt.Blazor.WebAssembly.ExtensibleGateway` package), and at both dev-server and publish time it rewrites the literal `{importmap}` token wherever it appears in `index.html` with the actual SHA-256 digest of the generated import map, so `script-src` can pin `'sha256-{importmap}'` instead of weakening to `'unsafe-inline'`. Because the replacement is a plain string search, keep any other mention of that token (in comments included) out of the file, or it gets rewritten too.

The rest of the policy is shaped by what the app actually loads at runtime, not by copying a generic strict template:

- `connect-src` allows `huggingface.co`, `*.huggingface.co`, and `*.hf.co` because `EmbeddingService`/`search-embeddings.ts` downloads the ~23 MB ONNX model from the Hugging Face Hub the first time the search box warms up (see Vector search above) — there is no way to avoid this without self-hosting the model.
- `connect-src` has no CDN host, because `search-embeddings.ts` points `wasmPaths` at the ONNX runtime `.wasm` on this site. Without that setting, transformers.js loads it from jsDelivr, which this policy blocks.
- `script-src` allows `www.clarity.ms` and `scripts.clarity.ms`, and `connect-src` allows `*.clarity.ms`, because `ts/js/clarity-consent.ts` loads Microsoft Clarity from there once the visitor allows it. The Clarity documentation also asks for `c.bing.com` and `'unsafe-inline'`. Neither is needed here (see Analytics below).
- `script-src` allows `'wasm-unsafe-eval'`, which both the Blazor WASM runtime and onnxruntime-web need to instantiate WebAssembly modules.
- `img-src` allows `raw.githubusercontent.com` and `img.shields.io` because Markdown content (unlike this app's own UI) is not passed through `DocumentPostProcessor.RewriteLinks` when its image/link URL is already absolute (`http(s)://`, `//`, `mailto:`, `tel:`, `data:`, or a root-relative `/`) — see `DocumentPostProcessor._AbsoluteUrlPrefixes` — so authors do sometimes hot-link images straight from the main `BlazingStory` repository or a shields.io badge, and the CSP has to allow the hosts already in use across every published version's Markdown rather than just the current one, since old versions are frozen and cannot be edited to move their images local.
- `media-src` allows `github.com` and `github-production-user-asset-6210df.s3.amazonaws.com` because a few pages embed a demo `<video><source src="https://github.com/user-attachments/assets/...">`. Markdig does not strip raw HTML by default, so this tag reaches the browser as written. The `github.com` URL redirects to that S3 host, and the redirected request has to pass `media-src` again, so both hosts are needed. Write the tag as plain HTML. A Docusaurus-era JSX attribute such as `style={{...}}` keeps Markdig from treating the line as HTML at all, and an inline `style` attribute is blocked by `style-src 'self'`, so the size of a video comes from the `.markdown video` rule in `css/markdown.css`.

Adding a documentation page that hot-links an image, video, or badge from a new external host means adding that host to the matching directive here, not loosening `default-src`.

## Analytics

The site uses Microsoft Clarity, but only for visitors who allow it. `Layout/ConsentBanner.razor` asks once, `Pages/PrivacyPage.razor` lets the visitor change the answer, and `ts/js/clarity-consent.ts` keeps the answer in `localStorage` and loads Clarity. `AnalyticsConsentService` connects them.

- **The `CLARITY_PROJECT_ID` environment variable of the build turns the feature on.** `BlazingStory.Docs.csproj` writes it into the assembly as an `AssemblyMetadata` attribute, and `AnalyticsConsentService.ProjectId` reads it from there. `gh-pages.yml` passes the repository variable `CLARITY_PROJECT_ID` (a variable, not a secret, because the ID is public) to the publish step. Without an ID, there is no banner and no Privacy link, `/privacy` shows the not found page, and Clarity is never loaded. A build on a developer machine is off too, unless that machine sets the same variable. After you change the variable, build again, because the value is baked into the assembly.
- **Nothing of Clarity loads before the visitor allows it.** Clarity has a mode without cookies for visitors who gave no consent, but it still sends data to Microsoft, so this site does not use it.
- **Taking back the permission reloads the page.** `clarity('consent', false)` removes the cookies, but Clarity then starts again in that mode without cookies. Only a reload stops it.
- **`ad_Storage` stays `denied`.** With `granted`, the Clarity loader also syncs third-party cookies through `c.clarity.ms` and `c.bing.com`, which the Content Security Policy blocks.
- **Keep the Privacy page true.** When the site starts to load something else from another host, or the Clarity settings change (the masking mode, for example), update `PrivacyPage.razor` as well.

Clarity finds in-app navigation by itself, because it watches `history.pushState`.

## Running / building

- Run locally: `dotnet run --project "Docs/BlazingStory.Docs.csproj"` (dev server at `http://localhost:5030`, per `Properties/launchSettings.json`).
- Build: `dotnet build "Docs/BlazingStory.Docs.csproj"`. Needs Node.js on the PATH, since the build bundles transformers.js out of `jsmodules/`. The first build after a fresh clone also installs that npm project, builds the bundle, downloads about 23 MB of model files into `Docs.IndexGenerator/.model-cache/`, and builds the search index, which together take a couple of minutes; later builds skip all of it. See the next section before changing any of that.
- Test: `dotnet test` in the `Docs.Test` folder. Needs Node.js on the PATH and an internet connection.

## Tests

`Docs.Test` uses NUnit with ChainingAssertion and runs on Microsoft.Testing.Platform, which `global.json` turns on for `dotnet test`. `.github/workflows/test.yml` runs it on every pull request and every push to `main`, and `gh-pages.yml` starts only after that run succeeded, so a failing test stops the deployment.

- `TokenizerParityTest` checks that the index generator and the browser side split the same text into the same token ids. It compares a list of hand-picked texts and every chunk of the default documentation version. Run it after updating `Microsoft.ML.Tokenizers` or `@huggingface/transformers`, or after changing the normalization on either side.
- The browser side of `TokenizerParityTest` is `Docs.Test/js/tokenize.mjs`, which runs the real `wwwroot/js/search-embeddings.js` and the real transformers.js bundle on Node.js. The `BuildSiteScripts` target of the test project builds those two files through the `CompileTypeScript` target of `BlazingStory.Docs.csproj`, without building the whole app.
- `EmbeddingParityTest` checks that both sides compute nearly the same vector for those same texts. Run it after updating `Microsoft.ML.OnnxRuntime` or `@huggingface/transformers`. It runs the real `wwwroot/js/search-embeddings.js` in headless Chromium through Playwright, and downloads the browser on the first run. Playwright answers the requests with the files in `wwwroot`, so no server is needed. The page carries the Content Security Policy of `index.html`, so a policy that blocks the model or its runtime also fails the test.

## What the build generates

Most of what the browser loads is build output rather than repository content: the transformers.js bundle built from `jsmodules/transformers/` with its `.d.ts` and its ONNX runtime `.wasm`, `Docs/wwwroot/js/*.js`, and each version's `search-index.json` and `search-index.vec`. One target of `BlazingStory.Docs.csproj` writes each of them, and four things about how they are wired are worth knowing before touching them.

- **They all hook `Restore` as well as `Build`.** The globs that become the Static Web Assets manifest, `wwwroot/**` and the `Docs/**` item group, are fixed when the project is evaluated. Both `dotnet build` and `dotnet publish` evaluate the project twice, once for the implicit restore and once for the build, so a file written during the restore pass is on disk in time for the glob of the build pass to find it. Anything written later than that is missing from the manifest, which the dev server answers with a 404 and nothing to explain it. It also means `dotnet build --no-restore` is not enough on a fresh clone.
- **`CompileTypeScript` depends on the bundle target.** `ts/js/search-embeddings.ts` imports the transformers.js bundle, and the declarations that import resolves against are what `TransformersBundle.targets` writes, so `tsc` running first fails with `TS2307: Cannot find module`. `DependsOnTargets` settles the order whichever of them the build reaches first.
- **Each target skips itself** by comparing what it reads against the files it writes, so a build that changes nothing costs about a second. The `.d.ts` files under `ts/` are inputs of `CompileTypeScript` and never outputs, since `tsc` reads them but emits nothing for them.
- **`Docs/Docs` reaches `/Docs` through two pieces of item metadata.** `TargetPath` is the path the SDK matches against its own `wwwroot/**` pattern, which is what gives each file its URL and what makes `dotnet publish` copy it into `wwwroot/Docs`, while `ContentRoot` is what tells the dev server where the file really is. Dropping the folder with `Content Remove` before including it is what avoids NETSDK1022, since the SDK claims the `.json` files of any folder as `Content` on its own and a duplicate `Content` item is a build error.

## Conventions

- Target framework is `net11.0` with nullable reference types and implicit usings enabled — keep new C# consistent with that.
- Async I/O uses `async`/`await` throughout (`ValueTask` for the cached service methods); follow the same pattern for new async code.
- Styles of a new component go in a `*.razor.css` beside it (`index.html` already links the bundle `BlazingStory.Docs.styles.css`). The rules in `wwwroot/css/app.css` came over from the Docusaurus version of the site, which had no scoped CSS.
- This is a content-heavy repo: most changes are Markdown edits under `Docs/Docs/`, not C# changes. Treat past published version folders as read-only history unless explicitly asked to backport a fix.
