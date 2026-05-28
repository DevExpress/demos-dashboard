Namespace DashboardMainDemo

    Partial Class DashboardDesignerForm

        ''' <summary>
        ''' Required designer variable.
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

        ''' <summary>
        ''' Clean up any resources being used.
        ''' </summary>
        ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing Then
                If Me.components IsNot Nothing Then Me.components.Dispose()
            End If

            MyBase.Dispose(disposing)
        End Sub

#Region "Windows Form Designer generated code"
        ''' <summary>
        ''' Required method for Designer support - do not modify
        ''' the contents of this method with the code editor.
        ''' </summary>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.dashboardDesigner = New DevExpress.DashboardWin.DashboardDesigner()
            CType((Me.dashboardDesigner), System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            ' 
            ' dashboardDesigner
            ' 
            Me.dashboardDesigner.ActionOnClose = DevExpress.DashboardWin.DashboardActionOnClose.Discard
            Me.dashboardDesigner.AllowInspectAggregatedData = True
            Me.dashboardDesigner.AllowInspectRawData = True
            Me.dashboardDesigner.AsyncMode = True
            Me.dashboardDesigner.DataSourceOptions.ObjectDataSourceLoadingBehavior = DevExpress.DataAccess.DocumentLoadingBehavior.LoadSafely
            Me.dashboardDesigner.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dashboardDesigner.Location = New System.Drawing.Point(0, 193)
            Me.dashboardDesigner.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
            Me.dashboardDesigner.Name = "dashboardDesigner"
            Me.dashboardDesigner.Size = New System.Drawing.Size(835, 295)
            Me.dashboardDesigner.TabIndex = 0
            Me.dashboardDesigner.UseNeutralFilterMode = True
            AddHandler Me.dashboardDesigner.AsyncDataLoading, New DevExpress.DashboardCommon.DataLoadingEventHandler(AddressOf Me.DashboardDesigner_AsyncDataLoading)
            ' 
            ' DashboardDesignerForm
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(7F, 16F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(835, 488)
            Me.Controls.Add(Me.dashboardDesigner)
            Me.Name = "DashboardDesignerForm"
            Me.Text = "Dashboard Designer"
            Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
            AddHandler Me.Load, New System.EventHandler(AddressOf Me.DashboardDesignerForm_Load)
            CType((Me.dashboardDesigner), System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

#End Region
        Private dashboardDesigner As DevExpress.DashboardWin.DashboardDesigner
    End Class
End Namespace
