Imports DevExpress.DataAccess

Namespace WinFormsDesigner

    Public Partial Class DesignerForm

        ''' <summary>
        ''' Required designer variable.
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

#Region "Windows Form Designer generated code"
        ''' <summary>
        ''' Required method for Designer support - do not modify
        ''' the contents of this method with the code editor.
        ''' </summary>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WinFormsDesigner.DesignerForm))
            Me.dashboardDesigner = New DevExpress.DashboardWin.DashboardDesigner()
            CType((Me.dashboardDesigner), System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            ' 
            ' dashboardDesigner
            ' 
            Me.dashboardDesigner.AllowInspectAggregatedData = True
            Me.dashboardDesigner.AllowInspectRawData = True
            Me.dashboardDesigner.AsyncMode = True
            Me.dashboardDesigner.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dashboardDesigner.Location = New System.Drawing.Point(0, 193)
            Me.dashboardDesigner.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
            Me.dashboardDesigner.Name = "dashboardDesigner"
            Me.dashboardDesigner.Size = New System.Drawing.Size(1369, 734)
            Me.dashboardDesigner.TabIndex = 2
            Me.dashboardDesigner.UseNeutralFilterMode = True
            ' 
            ' DesignerForm
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7F, 16F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(1369, 927)
            Me.Controls.Add(Me.dashboardDesigner)
            Me.IconOptions.Icon = CType((resources.GetObject("DesignerForm.IconOptions.Icon")), System.Drawing.Icon)
            Me.MinimumSize = New System.Drawing.Size(816, 680)
            Me.Name = "DesignerForm"
            Me.Text = "Dashboard Designer"
            Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
            AddHandler Me.Load, New System.EventHandler(AddressOf Me.DesignerForm_Load)
            CType((Me.dashboardDesigner), System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

#End Region
        Private dashboardDesigner As DevExpress.DashboardWin.DashboardDesigner
    End Class
End Namespace
