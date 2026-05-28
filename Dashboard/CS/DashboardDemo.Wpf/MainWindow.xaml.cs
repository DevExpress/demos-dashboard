using System;
using System.IO;
using System.Windows.Threading;
using DevExpress.Internal;
using DevExpress.Security.Resources;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.DemoBase;

namespace DashboardDemo {
    public partial class MainWindow : DemoShellWindow {
        static MainWindow() {
            DemoPreloadHelper.PreloadThemeAsync(
                PreloadCategories.Core,
                PreloadCategories.LayoutControl,
                PreloadCategories.Ribbon,
                PreloadCategories.Docking,
                PreloadCategories.Accordion,
                PreloadCategories.Grid,
                PreloadCategories.Charts
            );
        }

        public static MainWindow Instance { get; private set; }
        public MainWindow() {
            string imagesDirectory = Path.GetFullPath(DataDirectoryHelper.GetDirectory("Data\\ProductDetailsImages"));
            string dataDirectory = Path.GetFullPath(Path.Combine(imagesDirectory, ".."));
            AccessSettings.DataResources.SetRules(DirectoryAccessRule.Allow(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"), dataDirectory));
            AccessSettings.StaticResources.SetRules(DirectoryAccessRule.Allow(imagesDirectory));

            Instance = this;
            AllowAnimation = false;
            InitializeComponent();
        }

        protected override void OnCurrentDemoChanged() {
            base.OnCurrentDemoChanged();
            if(CurrentDemoModule != null)
                ShowSplashScreen();
        }
        protected override void OnDemoModuleCompletelyLoaded(DemoModule demo) {
            base.OnDemoModuleCompletelyLoaded(demo);
            Dispatcher.InvokeAsync(() => HideSplashScreen(), DispatcherPriority.ContextIdle);
        }
    }
}
