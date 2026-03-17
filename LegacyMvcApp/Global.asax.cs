using System;
using System.Configuration;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace LegacyMvcApp
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Typical legacy pattern: Loading and validating configuration at startup
            ValidateConfiguration();

            // Log application startup with configuration details (anti-pattern: logging sensitive info)
            LogApplicationStartup();
        }

        /// <summary>
        /// Validates that required configuration values are present.
        /// This demonstrates the legacy pattern of accessing ConfigurationManager at startup.
        /// </summary>
        private void ValidateConfiguration()
        {
            try
            {
                // Check database connection strings exist
                var mainDb = ConfigurationManager.ConnectionStrings["MainDatabase"];
                if (mainDb == null)
                    throw new ConfigurationErrorsException("MainDatabase connection string is missing");

                // Check Azure AD configuration
                var clientId = ConfigurationManager.AppSettings["AzureAD:ClientId"];
                if (string.IsNullOrEmpty(clientId))
                    throw new ConfigurationErrorsException("AzureAD:ClientId is missing");

                // Check SFTP configuration
                var sftpHost = ConfigurationManager.AppSettings["Sftp:Host"];
                if (string.IsNullOrEmpty(sftpHost))
                    throw new ConfigurationErrorsException("Sftp:Host is missing");

                // In a real legacy app, this would continue for many more settings...
            }
            catch (ConfigurationErrorsException ex)
            {
                // In legacy apps, this might just be logged and the app continues anyway
                System.Diagnostics.Trace.TraceError($"Configuration validation failed: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Logs application startup information.
        /// ⚠️ ANTI-PATTERN: Logging configuration values that may contain sensitive information
        /// </summary>
        private void LogApplicationStartup()
        {
            var environment = ConfigurationManager.AppSettings["Environment"];
            var appName = ConfigurationManager.AppSettings["ApplicationName"];

            System.Diagnostics.Trace.TraceInformation($"Application starting: {appName} ({environment})");
            System.Diagnostics.Trace.TraceInformation($"Azure AD Tenant: {ConfigurationManager.AppSettings["AzureAD:Domain"]}");
            System.Diagnostics.Trace.TraceInformation($"SFTP Host: {ConfigurationManager.AppSettings["Sftp:Host"]}");

            // ⚠️ Even worse anti-pattern: Some legacy apps log connection strings or passwords!
            // System.Diagnostics.Trace.TraceInformation($"Database: {ConfigurationManager.ConnectionStrings["MainDatabase"].ConnectionString}");
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            System.Diagnostics.Trace.TraceError($"Unhandled exception: {exception}");
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            // Legacy session initialization
            Session["SessionStartTime"] = DateTime.UtcNow;
        }
    }
}
