using DevExpress.DashboardCommon;
using DevExpress.Internal;

namespace DashboardDemo {
    public partial class ProductDetailsModule : DashboardDemoModule {
        public ProductDetailsModule() {
            InitializeComponent();
        }
        private void DashboardControl_ConfigureDataConnection(object sender, DevExpress.DataAccess.Sql.ConfigureDataConnectionEventArgs e) {
            DemoUtils.PatchDataSourceConnectionParameters((ExtractDataSourceConnectionParameters)e.ConnectionParameters);
        }
        private void DashboardControl_DashboardLoaded(object sender, DevExpress.DashboardWpf.DashboardLoadedEventArgs e) {
            string imageFolderPath = DataDirectoryHelper.GetDirectory(@"Data\ProductDetailsImages");
            BoundImageDashboardItem primaryImage = e.Dashboard.Items["primaryImage"] as BoundImageDashboardItem;
            if(primaryImage != null)
                primaryImage.UriPattern = imageFolderPath + "\\{0}.jpg";
            BoundImageDashboardItem secondaryImage = e.Dashboard.Items["secondaryImage"] as BoundImageDashboardItem;
            if(secondaryImage != null)
                secondaryImage.UriPattern = imageFolderPath + "\\{0} Secondary.jpg";
        }
    }
}
