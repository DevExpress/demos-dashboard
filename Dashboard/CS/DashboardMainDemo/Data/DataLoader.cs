using System.Data;
using System.IO;
using System.Windows.Forms;
using DevExpress.Data.Utils;
using DevExpress.Internal;

namespace DashboardMainDemo {
    public static class DataLoader {
        static string GetRelativePath(string name) {
            return DevAVDataDirectoryHelper.GetFile(name);
        }
        static string GetDirectoryRelativePath(string directoryName) {
            string startUpDir = Path.GetFullPath(Application.StartupPath);
            string currentDir = Path.GetFullPath(SafeEnvironment.CurrentDirectory);
            return FindDataDir(startUpDir, directoryName) ?? FindDataDir(currentDir, directoryName) ?? string.Empty;
        }
        static string FindDataDir(string root, string directoryName) {
            for(int i = 0; i <= 10; i++) {
                try {
                    string relativePath = Path.GetFullPath(Path.Combine(root, "Data", directoryName));
                    if(Directory.Exists(relativePath))
                        return relativePath;
                }
                catch { }
                root += @"\..";
            }
            return null;
        }
        static DataSet LoadData(string fileName) {
            string path = GetRelativePath(string.Format("{0}.xml", fileName));
            DataSet ds = new DataSet();
            ds.ReadXml(path, XmlReadMode.ReadSchema);
            return ds;
        }
        public static DataSet LoadSales() {
            return LoadData("DashboardSales");
        }
        public static DataSet LoadEmployees() {
            return LoadData("DashboardEmployeesAndDepartments");
        }
        public static DataSet LoadCustomerSupport() {
            return LoadData("DashboardCustomerSupport");
        }
        public static DataSet LoadRevenueByIndustry() {
            return LoadData("DashboardRevenueByIndustry");
        }
        public static DataSet LoadEuroEnergyStatistics() {
            return LoadData("DashboardEnergyStatictics");
        }
        public static DataSet LoadEnergyConsumptionTotal() {
            return LoadData("DashboardEnergyConsumptionTotal");
        }
        public static DataSet LoadEnergyConsumptionBySector() {
            return LoadData("DashboardEnergyConsumptionBySector");
        }
        public static string GetImagesFolder() {
            return GetDirectoryRelativePath("ProductDetailsImages");
        }
    }
}
