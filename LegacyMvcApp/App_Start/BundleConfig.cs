using System.Web.Optimization;

namespace LegacyMvcApp
{
    /// <summary>
    /// Legacy bundle configuration using System.Web.Optimization.
    ///
    /// LEGACY PATTERN: Bundles are defined in C# code and registered at startup via
    /// BundleConfig.RegisterBundles(BundleTable.Bundles) in Global.asax.cs.
    /// Bootstrap and jQuery are installed as NuGet packages (see packages.config),
    /// which places the files directly into Scripts/ and Content/ directories.
    ///
    /// MODERN APPROACH: See ModernizedApp/webpack.config.js
    ///   - NuGet packages → npm packages (package.json)
    ///   - BundleConfig.cs → webpack.config.js
    ///   - @Styles.Render / @Scripts.Render → <link href="~/dist/bundle.css"> / <script src="~/dist/bundle.js">
    ///   - Output: wwwroot/dist/bundle.css + bundle.js (webpack build artefacts)
    /// </summary>
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            // jQuery bundle
            // LEGACY: jQuery installed via NuGet, version wildcard {version} matches any patch release.
            // MODERN:  npm install jquery@^3.7.1 → import $ from 'jquery' in src/js/main.js
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                "~/Scripts/jquery-{version}.js"));

            // Bootstrap JS bundle
            // LEGACY: Bootstrap JS installed via NuGet into Scripts/bootstrap.js
            // MODERN:  npm install bootstrap@^5.3.3 → import 'bootstrap' in src/js/main.js
            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                "~/Scripts/bootstrap.js"));

            // CSS bundle - rendered in <head> via @Styles.Render("~/Content/css")
            // LEGACY: Bootstrap CSS from NuGet + Site.css in same bundle
            // MODERN:  webpack merges bootstrap CSS + src/css/main.css → wwwroot/dist/bundle.css
            bundles.Add(new StyleBundle("~/Content/css").Include(
                "~/Content/bootstrap.css",
                "~/Content/Site.css"));
        }
    }
}
