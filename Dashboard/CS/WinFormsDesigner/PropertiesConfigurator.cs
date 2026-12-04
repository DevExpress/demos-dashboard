using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using DevExpress.Data.Utils;
using DevExpress.Utils;

namespace WinFormsDesigner {
    public static class PropertiesConfigurator {
        const string name = "DashboardDesignerDemo";
        const string companyName = "DevExpress";
        const string folderName = companyName + "\\" + name;
        const string propertyName = "NeverShowDemoDetailsDialog";
        const string fileName = name + ".config";
        static string filePath;
        static bool neverShowDemoDetailsDialog;

        public static bool NeverShowDemoDetailsDialog {
            get { return neverShowDemoDetailsDialog; }
            set { neverShowDemoDetailsDialog = value; }
        }

        static PropertiesConfigurator() {
            try {
                filePath = Path.Combine(SafeEnvironment.LocalApplicationData, folderName, fileName);
            } catch {
                filePath = null;
            }
        }
        public static void Save() {
            if(string.IsNullOrEmpty(filePath))
                return;
            string directoryPath = Path.GetDirectoryName(filePath);
            if(!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);
            using(Stream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write)) {
                XElement rootElement = new XElement(name);
                rootElement.Add(new XAttribute(propertyName, NeverShowDemoDetailsDialog));
                XDocument document = new XDocument(rootElement);
                document.Save(stream);
            }
        }
        public static void Load() {
            if(!File.Exists(filePath))
                return;
            using(Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read)) {
                XElement rootElement = SafeXml.CreateXDocument(stream).Root;
                XAttribute attribute = rootElement.Attribute(propertyName);
                string propertyAttr = attribute == null ? null : attribute.Value;
                NeverShowDemoDetailsDialog = string.IsNullOrEmpty(propertyAttr) ? true : FromString<bool>(propertyAttr);
            }
        }
        static T FromString<T>(string str) {
            TypeConverter converter = TypeDescriptor.GetConverter(typeof(T));
            try {
                return (T)converter.ConvertFrom(null, CultureInfo.InvariantCulture, str);
            } catch {
                return default(T);
            }
        }
    }
}
