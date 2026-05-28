Imports System.ComponentModel
Imports DevExpress.DashboardCommon

Namespace DashboardMainDemo

    <DisplayName("Sankey"), DevExpress.DashboardCommon.CustomItemDescriptionAttribute("Create a Sankey diagram dashboard item and insert it into the dashboard." & Microsoft.VisualBasic.Constants.vbLf & Microsoft.VisualBasic.Constants.vbLf & "The Sankey diagram visualizes data as weighted flows or relationships between nodes."), CustomItemImage("DashboardMainDemo.Images.SankeyCustomItem.svg")>
    Public Class SankeyItemMetadata
        Inherits CustomItemMetadata

        <DisplayName("Weight"), EmptyDataItemPlaceholder("Weight")>
        Public Property Weight As Measure
            Get
                Return GetPropertyValue(Of Measure)()
            End Get

            Set(ByVal value As Measure)
                SetPropertyValue(value)
            End Set
        End Property

        <DisplayName("Target"), EmptyDataItemPlaceholder("Target"), SupportColoring(DefaultColoringMode.None), SupportInteractivity>
        Public Property Target As Dimension
            Get
                Return GetPropertyValue(Of Dimension)()
            End Get

            Set(ByVal value As Dimension)
                SetPropertyValue(value)
            End Set
        End Property

        <DisplayName("Source"), EmptyDataItemPlaceholder("Source"), SupportColoring(DefaultColoringMode.Hue), SupportInteractivity>
        Public Property Source As Dimension
            Get
                Return GetPropertyValue(Of Dimension)()
            End Get

            Set(ByVal value As Dimension)
                SetPropertyValue(value)
            End Set
        End Property
    End Class
End Namespace
