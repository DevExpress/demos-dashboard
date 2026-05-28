namespace DashboardMainDemo.Modules {
    partial class DashboardTutorialControl {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing) {
                if(components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
            if(disposing)
                DisposeDashboard();
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.dashboardViewer = new DevExpress.DashboardWin.DashboardViewer(this.components);
            this.panelFooter = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.dashboardViewer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelFooter)).BeginInit();
            this.SuspendLayout();
            // 
            // dashboardViewer
            // 
            this.dashboardViewer.AllowInspectAggregatedData = true;
            this.dashboardViewer.AllowInspectRawData = true;
            this.dashboardViewer.AsyncMode = true;
            this.dashboardViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboardViewer.EnableWaitForm = false;
            this.dashboardViewer.Location = new System.Drawing.Point(0, 0);
            this.dashboardViewer.Name = "dashboardViewer";
            this.dashboardViewer.Size = new System.Drawing.Size(724, 414);
            this.dashboardViewer.TabIndex = 0;
            this.dashboardViewer.UseNeutralFilterMode = true;
            this.dashboardViewer.AsyncDataLoading += new DevExpress.DashboardCommon.DataLoadingEventHandler(this.DashboardViewer_AsyncDataLoading);
            // 
            // panelFooter
            // 
            this.panelFooter.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 414);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(724, 45);
            this.panelFooter.TabIndex = 2;
            this.panelFooter.Visible = false;
            // 
            // DashboardTutorialControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dashboardViewer);
            this.Controls.Add(this.panelFooter);
            this.Name = "DashboardTutorialControl";
            this.Size = new System.Drawing.Size(724, 459);
            ((System.ComponentModel.ISupportInitialize)(this.dashboardViewer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelFooter)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.DashboardWin.DashboardViewer dashboardViewer;
        protected DevExpress.XtraEditors.PanelControl panelFooter;

    }
}
