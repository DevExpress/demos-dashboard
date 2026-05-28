Imports System.ComponentModel
Imports DevExpress.DashboardCommon

Namespace DashboardMainDemo

    <DisplayName("Sunburst"), DevExpress.DashboardCommon.CustomItemDescriptionAttribute("Create a Sunburst dashboard item and insert it into the dashboard." & Microsoft.VisualBasic.Constants.vbLf & Microsoft.VisualBasic.Constants.vbLf & "The Sunburst combines a TreeMap and a Pie chart to visualize hierarchical data in a circular layout."), CustomItemImage("DashboardMainDemo.Images.SunburstCustomItem.svg")>
    Public Class SunburstItemMetadata
        Inherits CustomItemMetadata

        Private ReadOnly argumentsField As DimensionCollection = New DimensionCollection()

        <DisplayName("Value"), EmptyDataItemPlaceholder("Value")>
        Public Property Value As Measure
            Get
                Return GetPropertyValue(Of Measure)()
            End Get

            Set(ByVal value As Measure)
                SetPropertyValue(value)
            End Set
        End Property

        <DisplayName("Arguments"), EmptyDataItemPlaceholder("Argument"), SupportColoring(DefaultColoringMode.None), SupportInteractivity>
        Public ReadOnly Property Arguments As DimensionCollection
            Get
                Return argumentsField
            End Get
        End Property
    End Class
End Namespace
