using System;
using DevExpress.DashboardCommon;

namespace DashboardMainDemo.Dashboards {
    public partial class ProductDetails : Dashboard {
        public ProductDetails() {
            InitializeComponent();
        }

        void ProductDetails_DashboardLoading(object sender, EventArgs e) {
            BoundImageDashboardItem primaryImage = Items["primaryImage"] as BoundImageDashboardItem;
            if(primaryImage != null)
                primaryImage.UriPattern = DataLoader.GetImagesFolder() + "\\{0}.jpg";
            BoundImageDashboardItem secondaryImage = Items["secondaryImage"] as BoundImageDashboardItem;
            if(secondaryImage != null)
                secondaryImage.UriPattern = DataLoader.GetImagesFolder() + "\\{0} Secondary.jpg";
        }
    }
}
