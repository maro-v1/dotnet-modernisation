# Playbook 16: Frontend Asset Modernization

## Objective

Replace `System.Web.Optimization` (BundleConfig.cs + NuGet-installed Bootstrap/jQuery) with a modern frontend build pipeline using **npm + Webpack 5 + Bootstrap 5 + jQuery 3**.

After completing this playbook:
- Bootstrap and jQuery are managed by npm, not NuGet
- Webpack bundles and minifies all frontend assets into `wwwroot/dist/`
- `dotnet build` automatically runs webpack (incremental, only when sources change)
- No inline `<style>` blocks or `@Scripts.Render` / `@Styles.Render` calls in views
- `node_modules/` and `wwwroot/dist/bundle.*` are excluded from source control

---

## Prerequisites

- ✅ Playbook 12 complete (views updated)
- ✅ Node.js 18+ installed — `node --version`
- ✅ npm 9+ installed — `npm --version`
- ✅ .NET 8 SDK installed — `dotnet --version`

---

## Estimated Time: 2–3 hours

---

## Why This Matters

Frontend tooling changed completely between .NET Framework and .NET 8:

| Concern | Legacy (.NET Framework 4.8) | Modern (.NET 8) |
|---|---|---|
| Package manager | NuGet (packages.config) | npm (package.json) |
| Bundle definition | `BundleConfig.cs` (C# code) | `webpack.config.js` (JavaScript) |
| CSS rendering | `@Styles.Render("~/Content/css")` | `<link href="~/dist/bundle.css">` |
| JS rendering | `@Scripts.Render("~/bundles/jquery")` | `<script src="~/dist/bundle.js">` |
| Minification trigger | `BundleTable.EnableOptimizations` flag | `webpack --mode production` |
| Output location | `Scripts/`, `Content/` (in-tree, committed) | `wwwroot/dist/` (gitignored build artefact) |
| Build integration | None — DLL loaded at runtime | MSBuild `<Target>` before `dotnet build` |
| Responsive layout | Custom CSS | Bootstrap 5 Flexbox grid + navbar components |

---

## Steps

### Step 1 — Audit legacy frontend assets

Identify everything that needs replacing in the legacy app:

```bash
# See which NuGet packages provide frontend assets
cat LegacyMvcApp/packages.config | grep -E "Bootstrap|jQuery|Optimization"

# See how bundles are defined
cat LegacyMvcApp/App_Start/BundleConfig.cs

# See how bundles are consumed in views
grep -r "Styles.Render\|Scripts.Render" LegacyMvcApp/Views/
```

You should see:
- `Microsoft.AspNet.Web.Optimization` — the bundling library
- `bootstrap` and `jQuery` NuGet packages
- `@Styles.Render("~/Content/css")` and `@Scripts.Render("~/bundles/...")` calls in `_Layout.cshtml`

---

### Step 2 — Initialise npm project

```bash
cd ModernizedApp
npm init -y
```

This creates `package.json`. The `-y` flag accepts all defaults; you can update the name/description afterwards.

---

### Step 3 — Install dependencies

```bash
# Production dependencies: Bootstrap 5 and jQuery 3
npm install bootstrap@^5.3.3 jquery@^3.7.1

# Development dependencies: Webpack 5 + loaders + Babel
npm install --save-dev \
  webpack@^5.98.0 \
  webpack-cli@^5.1.4 \
  css-loader@^7.1.2 \
  mini-css-extract-plugin@^2.9.2 \
  babel-loader@^9.2.1 \
  @babel/core@^7.26.10 \
  @babel/preset-env@^7.26.9
```

After this you should have a `node_modules/` directory and an updated `package.json`.

> **Note:** `devDependencies` are only used at build time. They are **not** deployed to Azure App Service — webpack's output (`wwwroot/dist/`) is what gets deployed.

---

### Step 4 — Create webpack.config.js

Create `ModernizedApp/webpack.config.js`:

```js
const path = require('path');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');

module.exports = {
    entry: './src/js/main.js',
    output: {
        path: path.resolve(__dirname, 'wwwroot/dist'),
        filename: 'bundle.js',
        clean: true,
    },
    module: {
        rules: [
            {
                test: /\.js$/,
                exclude: /node_modules/,
                use: {
                    loader: 'babel-loader',
                    options: { presets: ['@babel/preset-env'] },
                },
            },
            {
                test: /\.css$/,
                use: [MiniCssExtractPlugin.loader, 'css-loader'],
            },
        ],
    },
    plugins: [
        new MiniCssExtractPlugin({ filename: 'bundle.css' }),
    ],
};
```

This is the complete replacement for `BundleConfig.cs`. One entry point, one JS bundle, one CSS bundle.

---

### Step 5 — Create src/js/main.js and src/css/main.css

Create the source directories:

```bash
mkdir -p ModernizedApp/src/js ModernizedApp/src/css
```

**`ModernizedApp/src/js/main.js`** — replaces `@Scripts.Render(...)`:

```js
import '../css/main.css';      // webpack extracts to bundle.css
import 'bootstrap';            // Bootstrap 5 JS (includes Popper)
import $ from 'jquery';
window.$ = $;
window.jQuery = $;

document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('[data-bs-toggle="tooltip"]')
        .forEach(el => new bootstrap.Tooltip(el));
});
```

**`ModernizedApp/src/css/main.css`** — replaces `@Styles.Render(...)`:

```css
/* Bootstrap 5 replaces NuGet bootstrap.css */
@import 'bootstrap/dist/css/bootstrap.min.css';

:root {
    --ukhsa-blue: #0066cc;
    --ukhsa-green: #00aa00;
}

.navbar-ukhsa {
    background-color: var(--ukhsa-blue);
}
.navbar-ukhsa .navbar-brand,
.navbar-ukhsa .nav-link { color: #fff; }
```

---

### Step 6 — Update ModernizedApp/_Layout.cshtml

Remove the inline `<style>` block and replace bundle renders with static asset links:

**In `<head>`** — replace the `<style>...</style>` block with:
```html
<link rel="stylesheet" href="~/dist/bundle.css" />
```

**Replace the `<header>` + `<nav>` block** with a Bootstrap 5 responsive navbar:
```html
<nav class="navbar navbar-expand-lg navbar-ukhsa">
    <div class="container-fluid">
        <a class="navbar-brand fw-bold" href="#">
            UKHSA .NET Modernization Demo
            <span class="badge bg-success ms-2">.NET 8</span>
        </a>
        <button class="navbar-toggler border-light" type="button"
                data-bs-toggle="collapse" data-bs-target="#navbarNav"
                aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="navbarNav">
            <ul class="navbar-nav ms-auto">
                <li class="nav-item">
                    <a class="nav-link" asp-controller="Home" asp-action="Index">Home</a>
                </li>
                <li class="nav-item">
                    <a class="nav-link" asp-controller="Home" asp-action="About">About</a>
                </li>
                <li class="nav-item">
                    <a class="nav-link" asp-controller="Data" asp-action="Index">Configuration</a>
                </li>
            </ul>
        </div>
    </div>
</nav>
```

**Before `</body>`** — replace `@Scripts.Render(...)` calls with:
```html
<script src="~/dist/bundle.js"></script>
@await RenderSectionAsync("Scripts", required: false)
```

---

### Step 7 — Verify UseStaticFiles() in Program.cs

Check that `Program.cs` already calls `UseStaticFiles()`:

```bash
grep "UseStaticFiles" ModernizedApp/Program.cs
```

This middleware serves everything in `wwwroot/` (including `wwwroot/dist/`). No change needed — it was configured in Playbook 03.

---

### Step 8 — Integrate webpack into dotnet build

Add MSBuild targets to `ModernizedApp/ModernizedApp.csproj` before `</Project>`:

```xml
<Target Name="NpmInstall" BeforeTargets="Build"
        Condition="!Exists('$(MSBuildProjectDirectory)/node_modules')">
  <Message Text="Running npm install..." Importance="high" />
  <Exec Command="npm install" WorkingDirectory="$(MSBuildProjectDirectory)" />
</Target>

<Target Name="NpmBuild" BeforeTargets="Build" AfterTargets="NpmInstall"
        Inputs="src/js/main.js;src/css/main.css;webpack.config.js"
        Outputs="wwwroot/dist/bundle.js;wwwroot/dist/bundle.css">
  <Message Text="Running webpack build..." Importance="high" />
  <Exec Command="npm run build" WorkingDirectory="$(MSBuildProjectDirectory)" />
</Target>
```

The `Inputs`/`Outputs` pair enables **incremental builds**: if no source file has changed since the last build, the webpack step is skipped entirely.

---

### Step 9 — Create .gitignore

Create `.gitignore` at the repository root:

```gitignore
**/bin/
**/obj/
*.user
node_modules/
ModernizedApp/wwwroot/dist/*
!ModernizedApp/wwwroot/dist/.gitkeep
.vs/
*.suo
.DS_Store
```

Create the dist directory placeholder so the directory exists in Git before the first build:

```bash
touch ModernizedApp/wwwroot/dist/.gitkeep
```

---

### Step 10 — Test the complete build

```bash
# 1. Webpack only
cd ModernizedApp
npm run build
ls wwwroot/dist/
# Expected: bundle.css  bundle.js  .gitkeep

# 2. Integrated dotnet build (webpack runs automatically)
cd ..
dotnet build ModernizedApp/ModernizedApp.sln
# Expected output includes: "Running webpack build..."

# 3. Run the app
dotnet run --project ModernizedApp
# Navigate to https://localhost:5001

# 4. Verify git hygiene
git status
# node_modules/ and wwwroot/dist/bundle.* must NOT appear in untracked files
```

---

## Verification Checklist

- ✅ `ModernizedApp/package.json` exists with bootstrap, jquery, webpack dependencies
- ✅ `ModernizedApp/webpack.config.js` exists
- ✅ `ModernizedApp/src/js/main.js` imports Bootstrap and jQuery
- ✅ `ModernizedApp/src/css/main.css` imports `bootstrap/dist/css/bootstrap.min.css`
- ✅ `npm run build` completes without errors
- ✅ `wwwroot/dist/bundle.css` and `wwwroot/dist/bundle.js` exist after build
- ✅ `dotnet build` shows "Running webpack build..." in output
- ✅ App loads at https://localhost:5001 with Bootstrap 5 navbar visible
- ✅ View Source shows no inline `<style>` block in `_Layout.cshtml` output
- ✅ Network tab in DevTools shows no 404s for CSS or JS assets

---

## Common Issues

### webpack: command not found

```
Error: webpack: command not found
```

**Cause:** npm install not run, or PATH doesn't include `node_modules/.bin`.

**Fix:**
```bash
cd ModernizedApp
npm install
# Then retry: npm run build (package.json scripts use local ./node_modules/.bin/webpack)
```

### npm: command not found

```
Error: npm: command not found
```

**Cause:** Node.js not installed or not on PATH.

**Fix:** Install Node.js 18+ from https://nodejs.org (LTS recommended). Verify: `node --version && npm --version`.

### CSS not applying / page looks unstyled

**Cause:** The `<link href="~/dist/bundle.css">` tag references a file that doesn't exist yet.

**Fix:** Run `npm run build` from the `ModernizedApp/` directory. Then refresh the browser.

If the file exists but styles still aren't applying, check `UseStaticFiles()` is called in `Program.cs` before `UseRouting()`.

### Bootstrap JS not working (dropdowns, navbar toggle broken)

**Cause 1:** `bundle.js` not loaded, or loaded before the DOM is ready.

**Fix:** Ensure `<script src="~/dist/bundle.js"></script>` is just before `</body>`, not in `<head>`.

**Cause 2:** `bootstrap` import missing from `src/js/main.js`.

**Fix:** Confirm `import 'bootstrap';` is present in `main.js`, then rebuild.

### Webpack build is slow on every dotnet build

**Cause:** MSBuild `Inputs`/`Outputs` incremental build not triggering correctly (e.g., output files deleted).

**Fix:** Ensure `wwwroot/dist/bundle.js` and `wwwroot/dist/bundle.css` exist after the first build. If you've added a new source file, add it to the `Inputs` list in the `NpmBuild` target.

For development, use `npm run watch` instead of relying on `dotnet build` for every frontend change.

---

## Next Steps

- **Deploy to Azure** → See [Playbook 14: Deploy to Azure](14-Deploy-To-Azure.md)
  - Verify that `npm install` and `npm run build` run correctly in your CI/CD pipeline **before** `dotnet publish`
  - Add `node_modules/` to your CI cache for faster builds

### Optional Enhancements

| Enhancement | How |
|---|---|
| Content hashing for cache-busting | Add `[contenthash]` to webpack `output.filename` and use ASP.NET's asset manifest |
| SCSS support | `npm install --save-dev sass sass-loader` + rename `main.css` → `main.scss` |
| ESLint | `npm install --save-dev eslint` + add lint step to `package.json` scripts |
| Development sourcemaps | Add `devtool: 'source-map'` to `webpack.config.js` for `development` mode |
| Separate vendor bundle | Use webpack `optimization.splitChunks` to split Bootstrap/jQuery from app code |
