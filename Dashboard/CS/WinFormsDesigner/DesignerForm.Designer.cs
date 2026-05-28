using DevExpress.DataAccess;
namespace WinFormsDesigner {
    public partial class DesignerForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DesignerForm));
            this.dashboardDesigner = new DevExpress.DashboardWin.DashboardDesigner();
            ((System.ComponentModel.ISupportInitialize)(this.dashboardDesigner)).BeginInit();
            this.SuspendLayout();
            // 
            // dashboardDesigner
            // 
            this.dashboardDesigner.AllowInspectAggregatedData = true;
            this.dashboardDesigner.AllowInspectRawData = true;
            this.dashboardDesigner.AsyncMode = true;
            this.dashboardDesigner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboardDesigner.Location = new System.Drawing.Point(0, 193);
            this.dashboardDesigner.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.dashboardDesigner.Name = "dashboardDesigner";
            this.dashboardDesigner.Size = new System.Drawing.Size(1369, 734);
            this.dashboardDesigner.TabIndex = 2;
            this.dashboardDesigner.UseNeutralFilterMode = true;
            // 
            // DesignerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1369, 927);
            this.Controls.Add(this.dashboardDesigner);
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("DesignerForm.IconOptions.Icon")));
            this.MinimumSize = new System.Drawing.Size(816, 680);
            this.Name = "DesignerForm";
            this.Text = "Dashboard Designer";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.DesignerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dashboardDesigner)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.DashboardWin.DashboardDesigner dashboardDesigner;
    }
}

