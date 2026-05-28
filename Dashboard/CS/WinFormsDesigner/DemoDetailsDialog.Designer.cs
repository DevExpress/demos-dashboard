namespace WinFormsDesigner {
    partial class DemoDetailsDialog {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region XtraDialogForm Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DemoDetailsDialog));
            this.sbShowDataEditor = new DevExpress.XtraEditors.SimpleButton();
            this.ceNeverShowDemoDetailsDialog = new DevExpress.XtraEditors.CheckEdit();
            this.splashImage = new DevExpress.XtraEditors.PictureEdit();
            this.lblInfo = new DevExpress.XtraEditors.LabelControl();
            this.sbClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.ceNeverShowDemoDetailsDialog.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splashImage.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // sbShowDataEditor
            // 
            this.sbShowDataEditor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.sbShowDataEditor.DialogResult = System.Windows.Forms.DialogResult.Yes;
            this.sbShowDataEditor.Location = new System.Drawing.Point(302, 434);
            this.sbShowDataEditor.Name = "sbShowDataEditor";
            this.sbShowDataEditor.Size = new System.Drawing.Size(150, 30);
            this.sbShowDataEditor.TabIndex = 2;
            this.sbShowDataEditor.Text = "Run Data Editor";
            // 
            // ceNeverShowDemoDetailsDialog
            // 
            this.ceNeverShowDemoDetailsDialog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ceNeverShowDemoDetailsDialog.Location = new System.Drawing.Point(26, 439);
            this.ceNeverShowDemoDetailsDialog.Name = "ceNeverShowDemoDetailsDialog";
            this.ceNeverShowDemoDetailsDialog.Properties.Caption = "Never show this dialog again";
            this.ceNeverShowDemoDetailsDialog.Size = new System.Drawing.Size(270, 19);
            this.ceNeverShowDemoDetailsDialog.TabIndex = 4;
            this.ceNeverShowDemoDetailsDialog.CheckedChanged += new System.EventHandler(this.ceShowPromptDialog_CheckedChanged);
            // 
            // splashImage
            // 
            this.splashImage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splashImage.Cursor = System.Windows.Forms.Cursors.Default;
            this.splashImage.EditValue = global::WinFormsDesigner.Properties.Resources.Logo;
            this.splashImage.Location = new System.Drawing.Point(0, 0);
            this.splashImage.Name = "splashImage";
            this.splashImage.Properties.Appearance.BackColor = System.Drawing.SystemColors.ControlLight;
            this.splashImage.Properties.Appearance.Options.UseBackColor = true;
            this.splashImage.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.splashImage.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.splashImage.Size = new System.Drawing.Size(620, 274);
            this.splashImage.TabIndex = 6;
            // 
            // lblInfo
            // 
            this.lblInfo.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblInfo.Appearance.Options.UseFont = true;
            this.lblInfo.Appearance.Options.UseTextOptions = true;
            this.lblInfo.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblInfo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblInfo.Location = new System.Drawing.Point(26, 292);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(567, 84);
            this.lblInfo.TabIndex = 7;
            this.lblInfo.Text = resources.GetString("lblInfo.Text");
            // 
            // sbClose
            // 
            this.sbClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.sbClose.DialogResult = System.Windows.Forms.DialogResult.No;
            this.sbClose.Location = new System.Drawing.Point(458, 434);
            this.sbClose.Name = "sbClose";
            this.sbClose.Size = new System.Drawing.Size(150, 30);
            this.sbClose.TabIndex = 2;
            this.sbClose.Text = "Close";
            // 
            // DemoDetailsDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 490);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.splashImage);
            this.Controls.Add(this.ceNeverShowDemoDetailsDialog);
            this.Controls.Add(this.sbClose);
            this.Controls.Add(this.sbShowDataEditor);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Glow;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("DemoDetailsDialog.IconOptions.Icon")));
            this.Name = "DemoDetailsDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Demo Details";
            ((System.ComponentModel.ISupportInitialize)(this.ceNeverShowDemoDetailsDialog.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splashImage.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton sbShowDataEditor;
        private DevExpress.XtraEditors.CheckEdit ceNeverShowDemoDetailsDialog;
        private DevExpress.XtraEditors.PictureEdit splashImage;
        private DevExpress.XtraEditors.LabelControl lblInfo;
        private DevExpress.XtraEditors.SimpleButton sbClose;
    }
}
