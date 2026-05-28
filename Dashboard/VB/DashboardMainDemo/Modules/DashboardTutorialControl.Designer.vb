Namespace DashboardMainDemo.Modules

    Partial Class DashboardTutorialControl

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
            If disposing Then Me.DisposeDashboard()
        End Sub

#Region "Component Designer generated code"
        ''' <summary> 
        ''' Required method for Designer support - do not modify 
        ''' the contents of this method with the code editor.
        ''' </summary>
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.dashboardViewer = New DevExpress.DashboardWin.DashboardViewer(Me.components)
            Me.panelFooter = New DevExpress.XtraEditors.PanelControl()
            CType((Me.dashboardViewer), System.ComponentModel.ISupportInitialize).BeginInit()
            CType((Me.panelFooter), System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            ' 
            ' dashboardViewer
            ' 
            Me.dashboardViewer.AllowInspectAggregatedData = True
            Me.dashboardViewer.AllowInspectRawData = True
            Me.dashboardViewer.AsyncMode = True
            Me.dashboardViewer.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dashboardViewer.EnableWaitForm = False
            Me.dashboardViewer.Location = New System.Drawing.Point(0, 0)
            Me.dashboardViewer.Name = "dashboardViewer"
            Me.dashboardViewer.Size = New System.Drawing.Size(724, 414)
            Me.dashboardViewer.TabIndex = 0
            Me.dashboardViewer.UseNeutralFilterMode = True
            AddHandler Me.dashboardViewer.AsyncDataLoading, New DevExpress.DashboardCommon.DataLoadingEventHandler(AddressOf Me.DashboardViewer_AsyncDataLoading)
            ' 
            ' panelFooter
            ' 
            Me.panelFooter.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
            Me.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.panelFooter.Location = New System.Drawing.Point(0, 414)
            Me.panelFooter.Name = "panelFooter"
            Me.panelFooter.Size = New System.Drawing.Size(724, 45)
            Me.panelFooter.TabIndex = 2
            Me.panelFooter.Visible = False
            ' 
            ' DashboardTutorialControl
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6F, 13F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.Controls.Add(Me.dashboardViewer)
            Me.Controls.Add(Me.panelFooter)
            Me.Name = "DashboardTutorialControl"
            Me.Size = New System.Drawing.Size(724, 459)
            CType((Me.dashboardViewer), System.ComponentModel.ISupportInitialize).EndInit()
            CType((Me.panelFooter), System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub

#End Region
        Private dashboardViewer As DevExpress.DashboardWin.DashboardViewer

        Protected panelFooter As DevExpress.XtraEditors.PanelControl
    End Class
End Namespace
