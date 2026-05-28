Namespace WinFormsDesigner

    Partial Class DemoDetailsDialog

        ''' <summary>
        ''' Required designer variable.
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

        ''' <summary>
        ''' Clean up any resources being used.
        ''' </summary>
        ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing AndAlso (Me.components IsNot Nothing) Then
                Me.components.Dispose()
            End If

            MyBase.Dispose(disposing)
        End Sub

#Region "XtraDialogForm Designer generated code"
        ''' <summary>
        ''' Required method for Designer support - do not modify
        ''' the contents of this method with the code editor.
        ''' </summary>
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WinFormsDesigner.DemoDetailsDialog))
            Me.sbShowDataEditor = New DevExpress.XtraEditors.SimpleButton()
            Me.ceNeverShowDemoDetailsDialog = New DevExpress.XtraEditors.CheckEdit()
            Me.splashImage = New DevExpress.XtraEditors.PictureEdit()
            Me.lblInfo = New DevExpress.XtraEditors.LabelControl()
            Me.sbClose = New DevExpress.XtraEditors.SimpleButton()
            CType((Me.ceNeverShowDemoDetailsDialog.Properties), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.splashImage.Properties), System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            ' 
            ' sbShowDataEditor
            ' 
            Me.sbShowDataEditor.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right)), System.Windows.Forms.AnchorStyles)
            Me.sbShowDataEditor.DialogResult = System.Windows.Forms.DialogResult.Yes
            Me.sbShowDataEditor.Location = New System.Drawing.Point(302, 434)
            Me.sbShowDataEditor.Name = "sbShowDataEditor"
            Me.sbShowDataEditor.Size = New System.Drawing.Size(150, 30)
            Me.sbShowDataEditor.TabIndex = 2
            Me.sbShowDataEditor.Text = "Run Data Editor"
            ' 
            ' ceNeverShowDemoDetailsDialog
            ' 
            Me.ceNeverShowDemoDetailsDialog.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left)), System.Windows.Forms.AnchorStyles)
            Me.ceNeverShowDemoDetailsDialog.Location = New System.Drawing.Point(26, 439)
            Me.ceNeverShowDemoDetailsDialog.Name = "ceNeverShowDemoDetailsDialog"
            Me.ceNeverShowDemoDetailsDialog.Properties.Caption = "Never show this dialog again"
            Me.ceNeverShowDemoDetailsDialog.Size = New System.Drawing.Size(270, 19)
            Me.ceNeverShowDemoDetailsDialog.TabIndex = 4
            AddHandler Me.ceNeverShowDemoDetailsDialog.CheckedChanged, New System.EventHandler(AddressOf Me.ceShowPromptDialog_CheckedChanged)
            ' 
            ' splashImage
            ' 
            Me.splashImage.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right)), System.Windows.Forms.AnchorStyles)
            Me.splashImage.Cursor = System.Windows.Forms.Cursors.[Default]
            Me.splashImage.EditValue = Global.WinFormsDesigner.Properties.Resources.Logo
            Me.splashImage.Location = New System.Drawing.Point(0, 0)
            Me.splashImage.Name = "splashImage"
            Me.splashImage.Properties.Appearance.BackColor = System.Drawing.SystemColors.ControlLight
            Me.splashImage.Properties.Appearance.Options.UseBackColor = True
            Me.splashImage.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            Me.splashImage.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto
            Me.splashImage.Size = New System.Drawing.Size(620, 274)
            Me.splashImage.TabIndex = 6
            ' 
            ' lblInfo
            ' 
            Me.lblInfo.Appearance.Font = New System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, (CByte((204))))
            Me.lblInfo.Appearance.Options.UseFont = True
            Me.lblInfo.Appearance.Options.UseTextOptions = True
            Me.lblInfo.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
            Me.lblInfo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
            Me.lblInfo.Location = New System.Drawing.Point(26, 292)
            Me.lblInfo.Name = "lblInfo"
            Me.lblInfo.Size = New System.Drawing.Size(567, 84)
            Me.lblInfo.TabIndex = 7
            Me.lblInfo.Text = resources.GetString("lblInfo.Text")
            ' 
            ' sbClose
            ' 
            Me.sbClose.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right)), System.Windows.Forms.AnchorStyles)
            Me.sbClose.DialogResult = System.Windows.Forms.DialogResult.No
            Me.sbClose.Location = New System.Drawing.Point(458, 434)
            Me.sbClose.Name = "sbClose"
            Me.sbClose.Size = New System.Drawing.Size(150, 30)
            Me.sbClose.TabIndex = 2
            Me.sbClose.Text = "Close"
            ' 
            ' DemoDetailsDialog
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6F, 13F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(620, 490)
            Me.Controls.Add(Me.lblInfo)
            Me.Controls.Add(Me.splashImage)
            Me.Controls.Add(Me.ceNeverShowDemoDetailsDialog)
            Me.Controls.Add(Me.sbClose)
            Me.Controls.Add(Me.sbShowDataEditor)
            Me.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Glow
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
            Me.IconOptions.Icon = CType((resources.GetObject("DemoDetailsDialog.IconOptions.Icon")), System.Drawing.Icon)
            Me.Name = "DemoDetailsDialog"
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "Demo Details"
            CType((Me.ceNeverShowDemoDetailsDialog.Properties), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.splashImage.Properties), System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

#End Region
        Private sbShowDataEditor As DevExpress.XtraEditors.SimpleButton

        Private ceNeverShowDemoDetailsDialog As DevExpress.XtraEditors.CheckEdit

        Private splashImage As DevExpress.XtraEditors.PictureEdit

        Private lblInfo As DevExpress.XtraEditors.LabelControl

        Private sbClose As DevExpress.XtraEditors.SimpleButton
    End Class
End Namespace
