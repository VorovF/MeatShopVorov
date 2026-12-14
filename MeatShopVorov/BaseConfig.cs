using System;
using System.IO;
using System.Xml;

namespace MeatShopVorov
{
    public static class BaseConfig
    {
        private const string DefaultConnectionString =
            @"host=10.207.106.12;uid=user03;pwd=hy48;database=db03;CharacterSet=utf8mb4;";

        private static string _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                    _connectionString = LoadConnectionString();
                return _connectionString;
            }
            set
            {
                _connectionString = value;
                SaveConnectionString(value);
            }
        }

        public static int UserID { get; set; }
        public static int UserRole { get; set; }
        public static string UserRoleName { get; set; } = "";
        public static string UserFIO { get; set; } = "";
        public static string UserLogin { get; set; } = "";
        public static bool IsGuest { get; set; } = false;
        public static int IdleTimeoutSeconds { get; set; } = 30;

        public static void Reset()
        {
            UserID = 0;
            UserRole = 0;
            UserRoleName = "";
            UserFIO = "";
            UserLogin = "";
            IsGuest = false;
        }

        private static string SettingsPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.config");

        private static string LoadConnectionString()
        {
            try
            {
                if (!File.Exists(SettingsPath)) return DefaultConnectionString;
                var doc = new XmlDocument();
                doc.Load(SettingsPath);
                var node = doc.SelectSingleNode("/configuration/connectionString");
                return node?.Attributes?["value"]?.Value ?? DefaultConnectionString;
            }
            catch { return DefaultConnectionString; }
        }

        private static void SaveConnectionString(string value)
        {
            try
            {
                var doc = new XmlDocument();
                XmlElement root;
                if (File.Exists(SettingsPath))
                {
                    doc.Load(SettingsPath);
                    root = doc.DocumentElement ?? doc.CreateElement("configuration");
                }
                else
                {
                    root = doc.CreateElement("configuration");
                    doc.AppendChild(root);
                }
                var node = root.SelectSingleNode("connectionString") as XmlElement;
                if (node == null)
                {
                    node = doc.CreateElement("connectionString");
                    root.AppendChild(node);
                }
                node.SetAttribute("value", value);
                doc.Save(SettingsPath);
            }
            catch { }
        }
    }
}