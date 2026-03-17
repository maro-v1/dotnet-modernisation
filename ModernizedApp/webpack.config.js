/**
 * webpack.config.js — ModernizedApp frontend build pipeline
 *
 * REPLACES: LegacyMvcApp/App_Start/BundleConfig.cs (System.Web.Optimization)
 *
 * Comparison:
 *   LEGACY (BundleConfig.cs)                 MODERN (webpack.config.js)
 *   ─────────────────────────                ──────────────────────────
 *   NuGet packages (packages.config)         npm packages (package.json)
 *   Scripts/ and Content/ directories        src/js/ and src/css/ directories
 *   @Scripts.Render("~/bundles/jquery")      <script src="~/dist/bundle.js">
 *   @Styles.Render("~/Content/css")          <link href="~/dist/bundle.css">
 *   System.Web.Optimization minification     webpack --mode production minification
 *   Bundle registration in C# startup code   Configuration in this JS file
 */

const path = require('path');
const MiniCssExtractPlugin = require('mini-css-extract-plugin');

module.exports = {
    // Entry point: equivalent to the first file listed in a ScriptBundle
    // All JS and CSS imports are resolved from here
    entry: './src/js/main.js',

    output: {
        // Output to wwwroot/dist/ so ASP.NET Core's UseStaticFiles() can serve it
        // clean: true removes stale artefacts (equivalent to re-running BundleConfig on each build)
        path: path.resolve(__dirname, 'wwwroot/dist'),
        filename: 'bundle.js',
        clean: true,
    },

    module: {
        rules: [
            {
                // Transpile modern JS to ES5 for broader browser support
                test: /\.js$/,
                exclude: /node_modules/,
                use: {
                    loader: 'babel-loader',
                    options: {
                        presets: ['@babel/preset-env'],
                    },
                },
            },
            {
                // Extract CSS into a separate bundle.css file
                // LEGACY equivalent: StyleBundle("~/Content/css") in BundleConfig.cs
                test: /\.css$/,
                use: [MiniCssExtractPlugin.loader, 'css-loader'],
            },
        ],
    },

    plugins: [
        // Extracts all imported CSS into wwwroot/dist/bundle.css
        // Referenced in _Layout.cshtml as <link href="~/dist/bundle.css">
        new MiniCssExtractPlugin({
            filename: 'bundle.css',
        }),
    ],
};
