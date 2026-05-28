using System;
using DevExpress.XtraEditors;

namespace WinFormsDesigner {
    public partial class DemoDetailsDialog : XtraForm {
        public DemoDetailsDialog() {
            InitializeComponent();
        }
        void ceShowPromptDialog_CheckedChanged(object sender, EventArgs e) {
            PropertiesConfigurator.NeverShowDemoDetailsDialog = ceNeverShowDemoDetailsDialog.Checked;
            PropertiesConfigurator.Save();
        }
    }
}
