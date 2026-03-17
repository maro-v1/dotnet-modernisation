/**
 * main.js — ModernizedApp JavaScript entry point
 *
 * REPLACES (LegacyMvcApp/_Layout.cshtml):
 *   @Scripts.Render("~/bundles/jquery")    → import $ from 'jquery'
 *   @Scripts.Render("~/bundles/bootstrap") → import 'bootstrap'
 *
 * webpack bundles this file (and everything it imports) into wwwroot/dist/bundle.js,
 * which is loaded in _Layout.cshtml as <script src="~/dist/bundle.js"></script>.
 *
 * LEGACY equivalent in BundleConfig.cs:
 *   bundles.Add(new ScriptBundle("~/bundles/jquery").Include("~/Scripts/jquery-{version}.js"));
 *   bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include("~/Scripts/bootstrap.js"));
 */

// Import CSS — webpack extracts this into wwwroot/dist/bundle.css via MiniCssExtractPlugin
import '../css/main.css';

// Bootstrap 5 (includes Popper.js — no separate bundle needed, unlike Bootstrap 4)
import 'bootstrap';

// jQuery — expose on window so inline scripts and legacy Razor helpers can use $
import $ from 'jquery';
window.$ = $;
window.jQuery = $;

// Initialise Bootstrap tooltips on page load
document.addEventListener('DOMContentLoaded', () => {
    const tooltipElements = document.querySelectorAll('[data-bs-toggle="tooltip"]');
    tooltipElements.forEach((el) => {
        new bootstrap.Tooltip(el);
    });
});
