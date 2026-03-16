using System;
using System.Configuration;
using System.Web.Mvc;

namespace LegacyMvcApp.Controllers
{
    /// <summary>
    /// This controller demonstrates the legacy pattern of accessing configuration
    /// directly through ConfigurationManager. This is the anti-pattern we want to
    /// highlight for modernization purposes.
    /// </summary>
    public class DataController : Controller
    {
        /// <summary>
        /// Displays configuration information (sanitized for display).
        /// This demonstrates how legacy applications access Web.config values.
        /// </summary>
        public ActionResult ConfigInfo()
        {
            var model = new ConfigurationInfoViewModel
            {
                // ⚠️ Legacy pattern: Direct access to ConfigurationManager
                Environment = ConfigurationManager.AppSettings["Environment"],
                ApplicationName = ConfigurationManager.AppSettings["ApplicationName"],

                // Azure AD Configuration
                AzureAdClientId = ConfigurationManager.AppSettings["AzureAD:ClientId"],
                AzureAdTenantId = ConfigurationManager.AppSettings["AzureAD:TenantId"],
                AzureAdDomain = ConfigurationManager.AppSettings["AzureAD:Domain"],
                HasClientSecret = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["AzureAD:ClientSecret"]),

                // SFTP Configuration
                SftpHost = ConfigurationManager.AppSettings["Sftp:Host"],
                SftpPort = ConfigurationManager.AppSettings["Sftp:Port"],
                SftpUsername = ConfigurationManager.AppSettings["Sftp:Username"],
                HasSftpPassword = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["Sftp:Password"]),

                // Network Share Configuration
                NetworkSharePath = ConfigurationManager.AppSettings["NetworkShare:Path"],
                NetworkShareDomain = ConfigurationManager.AppSettings["NetworkShare:Domain"],
                NetworkShareUsername = ConfigurationManager.AppSettings["NetworkShare:Username"],
                HasNetworkSharePassword = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["NetworkShare:Password"]),

                // External API Configuration
                ExternalLabApiUrl = ConfigurationManager.AppSettings["ExternalLab:ApiUrl"],
                HasExternalLabApiKey = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["ExternalLab:ApiKey"]),

                // Database Connection Strings
                HasMainDatabase = ConfigurationManager.ConnectionStrings["MainDatabase"] != null,
                HasArchiveDatabase = ConfigurationManager.ConnectionStrings["ArchiveDatabase"] != null,
            };

            return Json(model, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Simulates accessing a database using connection string from Web.config.
        /// ⚠️ This demonstrates the legacy anti-pattern.
        /// </summary>
        public ActionResult TestDatabaseConnection()
        {
            try
            {
                // ⚠️ Legacy pattern: Retrieving connection string from Web.config
                var connectionString = ConfigurationManager.ConnectionStrings["MainDatabase"]?.ConnectionString;

                if (string.IsNullOrEmpty(connectionString))
                {
                    return Json(new { success = false, message = "Connection string not found" }, JsonRequestBehavior.AllowGet);
                }

                // In a real app, this would attempt a database connection
                // For this demo, we just confirm the connection string exists
                var sanitizedConnectionString = SanitizeConnectionString(connectionString);

                return Json(new
                {
                    success = true,
                    message = "Connection string retrieved successfully (not actually connecting for security)",
                    connectionStringPreview = sanitizedConnectionString
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Simulates SFTP connection using credentials from Web.config.
        /// ⚠️ This demonstrates the legacy anti-pattern.
        /// </summary>
        public ActionResult TestSftpConnection()
        {
            try
            {
                // ⚠️ Legacy pattern: Retrieving SFTP credentials from Web.config
                var host = ConfigurationManager.AppSettings["Sftp:Host"];
                var port = ConfigurationManager.AppSettings["Sftp:Port"];
                var username = ConfigurationManager.AppSettings["Sftp:Username"];
                var password = ConfigurationManager.AppSettings["Sftp:Password"];

                if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    return Json(new { success = false, message = "SFTP configuration incomplete" }, JsonRequestBehavior.AllowGet);
                }

                // In a real app, this would attempt an SFTP connection
                // For this demo, we just confirm the credentials exist
                return Json(new
                {
                    success = true,
                    message = "SFTP credentials retrieved successfully (not actually connecting for security)",
                    host = host,
                    port = port,
                    username = username,
                    hasPassword = !string.IsNullOrEmpty(password)
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Helper method to sanitize connection strings for display (remove passwords).
        /// </summary>
        private string SanitizeConnectionString(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
                return connectionString;

            // Simple sanitization - replace password value with asterisks
            var parts = connectionString.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Trim().StartsWith("Password=", StringComparison.OrdinalIgnoreCase) ||
                    parts[i].Trim().StartsWith("Pwd=", StringComparison.OrdinalIgnoreCase))
                {
                    var keyValue = parts[i].Split('=');
                    if (keyValue.Length == 2)
                    {
                        parts[i] = $"{keyValue[0]}=********";
                    }
                }
            }

            return string.Join(";", parts);
        }
    }

    /// <summary>
    /// View model for displaying configuration information.
    /// </summary>
    public class ConfigurationInfoViewModel
    {
        public string Environment { get; set; }
        public string ApplicationName { get; set; }

        // Azure AD
        public string AzureAdClientId { get; set; }
        public string AzureAdTenantId { get; set; }
        public string AzureAdDomain { get; set; }
        public bool HasClientSecret { get; set; }

        // SFTP
        public string SftpHost { get; set; }
        public string SftpPort { get; set; }
        public string SftpUsername { get; set; }
        public bool HasSftpPassword { get; set; }

        // Network Share
        public string NetworkSharePath { get; set; }
        public string NetworkShareDomain { get; set; }
        public string NetworkShareUsername { get; set; }
        public bool HasNetworkSharePassword { get; set; }

        // External API
        public string ExternalLabApiUrl { get; set; }
        public bool HasExternalLabApiKey { get; set; }

        // Databases
        public bool HasMainDatabase { get; set; }
        public bool HasArchiveDatabase { get; set; }
    }
}
