using System;
using System.IO;
using System.Xml;

namespace QuanLyBanXeMay
{
    static class DbConfig
    {
        public static string GetConnectionString(string name)
        {
            try
            {
                // Try configuration file used at runtime
                string configPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
                if (File.Exists(configPath))
                {
                    var doc = new XmlDocument();
                    doc.Load(configPath);
                    var node = doc.SelectSingleNode($"/configuration/connectionStrings/add[@name='{name}']");
                    if (node?.Attributes != null)
                    {
                        var attr = node.Attributes["connectionString"];
                        if (attr != null) return attr.Value;
                    }
                }

                // Fallback: project App.config in application base directory
                string fallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App.config");
                if (File.Exists(fallback))
                {
                    var doc = new XmlDocument();
                    doc.Load(fallback);
                    var node = doc.SelectSingleNode($"/configuration/connectionStrings/add[@name='{name}']");
                    if (node?.Attributes != null)
                    {
                        var attr = node.Attributes["connectionString"];
                        if (attr != null) return attr.Value;
                    }
                }
            }
            catch
            {
                // ignore and fallback
            }

            return null;
        }
    }
}
