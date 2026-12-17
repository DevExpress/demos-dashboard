Imports System
Imports System.Collections.Generic
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWin
Imports DevExpress.Utils

Namespace DashboardMainDemo.Modules

    Public Partial Class SalesOverview
        Inherits DashboardTutorialControl

#Region "DashboardStates"
        Private Shared Function CreateStates() As Dictionary(Of String, DashboardState)
            Dim states As Dictionary(Of String, DashboardState) = New Dictionary(Of String, DashboardState)()
            Dim westState As DashboardState = New DashboardState()
            westState.Items.Add(New DashboardItemState("gridSalesByState") With {.MasterFilterValues = New List(Of Object())() From {New Object() {"Idaho"}, New Object() {"Arizona"}, New Object() {"Wyoming"}, New Object() {"Washington"}, New Object() {"California"}, New Object() {"Colorado"}, New Object() {"Montana"}, New Object() {"Nevada"}, New Object() {"New Mexico"}, New Object() {"Oregon"}, New Object() {"Utah"}}})
            states.Add("WEST", westState)
            Dim midWestState As DashboardState = New DashboardState()
            midWestState.Items.Add(New DashboardItemState("gridSalesByState") With {.MasterFilterValues = New List(Of Object())() From {New Object() {"Illinois"}, New Object() {"Indiana"}, New Object() {"Michigan"}, New Object() {"Minnesota"}, New Object() {"Missouri"}, New Object() {"Ohio"}, New Object() {"South Dakota"}, New Object() {"Wisconsin"}}})
            states.Add("MIDWEST", midWestState)
            Dim southState As DashboardState = New DashboardState()
            southState.Items.Add(New DashboardItemState("gridSalesByState") With {.MasterFilterValues = New List(Of Object())() From {New Object() {"Texas"}, New Object() {"Georgia"}, New Object() {"Virginia"}, New Object() {"North Carolina"}, New Object() {"South Carolina"}, New Object() {"Tennessee"}, New Object() {"Kentucky"}, New Object() {"Mississippi"}, New Object() {"Alabama"}, New Object() {"Florida"}}})
            states.Add("SOUTH", southState)
            Dim northEastState As DashboardState = New DashboardState()
            northEastState.Items.Add(New DashboardItemState("gridSalesByState") With {.MasterFilterValues = New List(Of Object())() From {New Object() {"Maine"}, New Object() {"Connecticut"}, New Object() {"New Hampshire"}, New Object() {"Massachusetts"}, New Object() {"Rhode Island"}, New Object() {"New York"}}})
            states.Add("NORTHEAST", northEastState)
            Return states
        End Function

#End Region
        Private _states As Dictionary(Of String, DashboardState)

        Private _selectedState As String

        ' for VB
        Private ReadOnly Property States As Dictionary(Of String, DashboardState)
            Get
                If _states Is Nothing Then _states = CreateStates()
                Return _states
            End Get
        End Property

        Private Property SelectedState As String
            Get
                If String.IsNullOrEmpty(_selectedState) Then _selectedState = "WEST"
                Return _selectedState
            End Get

            Set(ByVal value As String)
                _selectedState = value
            End Set
        End Property

        Const RegionImageKey As String = "Region"

        Private ReadOnly regionImages As SvgImageCollection = CreateRegionImages()

        Private Shared Function CreateRegionImages() As SvgImageCollection
            Dim images As SvgImageCollection = New SvgImageCollection()
            images.Add(RegionImageKey, "windemoicons/dashboardmaindemo/dashboardmaindemo_usa")
            Return images
        End Function

        Public Sub New()
            MyBase.New()
            InitializeComponent()
            components.Add(regionImages)
        End Sub

        Protected Overrides Sub SubscribeDashboardEvents()
            AddHandler Viewer.SetInitialDashboardState, AddressOf DashboardViewer_SetInitialDashboardState
            AddHandler Viewer.CustomizeDashboardTitle, AddressOf DashboardViewer_CustomizeDashboardTitle
        End Sub

        Private Sub DashboardViewer_SetInitialDashboardState(ByVal sender As Object, ByVal e As SetInitialDashboardStateEventArgs)
            e.InitialState = States(SelectedState)
        End Sub

        Private Sub DashboardViewer_CustomizeDashboardTitle(ByVal sender As Object, ByVal e As CustomizeDashboardTitleEventArgs)
            e.Text = String.Format("{0} - {1}", e.Text, SelectedState)
            Dim statesButton As DashboardToolbarItem = New DashboardToolbarItem("Select Region") With {.SvgImage = regionImages(RegionImageKey)}
            For Each pair As KeyValuePair(Of String, DashboardState) In States
                Dim clickAction As Action(Of DashboardToolbarItemClickEventArgs) = Sub(args)
                    SelectedState = args.Item.Tag.ToString()
                    Viewer.SetDashboardState(States(SelectedState))
                End Sub
                statesButton.MenuItems.Add(New DashboardToolbarMenuItem(Equals(pair.Key, SelectedState), String.Format("{0} states", pair.Key), clickAction) With {.Tag = pair.Key})
            Next

            e.Items.Insert(0, statesButton)
        End Sub
    End Class
End Namespace
