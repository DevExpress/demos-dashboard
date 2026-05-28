using System;
using System.Data;
using System.Linq;
using DevExpress.DashboardCommon;
using DevExpress.Internal;
using DevExpress.Mvvm.Native;
using DevExpress.Xpf.DemoBase;

namespace DashboardDemo {
    public class DashboardDemoModule : DemoModule {
    }

    public static class DemoUtils {
        public static void PatchDataSourceConnectionParameters(ExcelDataSourceConnectionParameters parameters) {
            parameters.Do(x => x.FileName = DataDirectoryHelper.GetFile(x.FileName.Replace("|DataDirectory|", string.Empty), DataDirectoryHelper.DataFolderName));
        }
        public static void PatchDataSourceConnectionParameters(ExtractDataSourceConnectionParameters parameters) {
            parameters.Do(x => x.FileName = DataDirectoryHelper.GetFile(x.FileName, DataDirectoryHelper.DataFolderName));
        }
        public static DataSet LoadData(string fileName) {
#pragma warning disable DX0025 // We don't have user input thus the filename is secure.
            string path = DataDirectoryHelper.GetFile($"{fileName}.xml", DataDirectoryHelper.DataFolderName);
#pragma warning restore DX0025
            DataSet ds = new DataSet();
            ds.ReadXml(path, XmlReadMode.ReadSchema);
            return ds;
        }
    }
}
