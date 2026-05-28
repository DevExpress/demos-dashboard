namespace DashboardMainDemo {
    partial class DashboardDesignerForm {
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
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.dashboardDesigner = new DevExpress.DashboardWin.DashboardDesigner();
            ((System.ComponentModel.ISupportInitialize)(this.dashboardDesigner)).BeginInit();
            this.SuspendLayout();
            // 
            // dashboardDesigner
            // 
            this.dashboardDesigner.ActionOnClose = DevExpress.DashboardWin.DashboardActionOnClose.Discard;
            this.dashboardDesigner.AllowInspectAggregatedData = true;
            this.dashboardDesigner.AllowInspectRawData = true;
            this.dashboardDesigner.AsyncMode = true;
            this.dashboardDesigner.DataSourceOptions.ObjectDataSourceLoadingBehavior = DevExpress.DataAccess.DocumentLoadingBehavior.LoadSafely;
            this.dashboardDesigner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboardDesigner.Location = new System.Drawing.Point(0, 193);
            this.dashboardDesigner.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.dashboardDesigner.Name = "dashboardDesigner";
            this.dashboardDesigner.Size = new System.Drawing.Size(835, 295);
            this.dashboardDesigner.TabIndex = 0;
            this.dashboardDesigner.UseNeutralFilterMode = true;
            this.dashboardDesigner.AsyncDataLoading += new DevExpress.DashboardCommon.DataLoadingEventHandler(this.DashboardDesigner_AsyncDataLoading);
            // 
            // DashboardDesignerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(835, 488);
            this.Controls.Add(this.dashboardDesigner);
            this.Name = "DashboardDesignerForm";
            this.Text = "Dashboard Designer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DashboardDesignerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dashboardDesigner)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.DashboardWin.DashboardDesigner dashboardDesigner;
    }
}
