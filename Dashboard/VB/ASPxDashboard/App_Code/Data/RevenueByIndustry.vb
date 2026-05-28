Imports System.Collections.Generic
Imports System.Data

Namespace DashboardMainDemo
    Public NotInheritable Class RevenueByIndustryDataHelper

        Private Sub New()
        End Sub

        Public Shared Function Generate(ByVal dataSet As DataSet) As IList(Of RevenueByIndustryDataRow)
            Dim res As IList(Of RevenueByIndustryDataRow) = New List(Of RevenueByIndustryDataRow)()
            Dim data As DataRowCollection = dataSet.Tables("Statistics").Rows
            For Each row As DataRow In data
                res.Add(New RevenueByIndustryDataRow With {.City = DirectCast(row("City"), String), .Industry = DirectCast(row("Industry"), String), .State = DirectCast(row("State"), String), .Latitude = DirectCast(row("Latitude"), Double), .Longitude = DirectCast(row("Longitude"), Double), .Revenue = DirectCast(row("Revenue"), Decimal)})
            Next row
            Return res
        End Function
    End Class

    Public Class RevenueByIndustryDataRow
        Public Property City() As String
        Public Property Industry() As String
        Public Property State() As String
        Public Property Latitude() As Double
        Public Property Longitude() As Double
        Public Property Revenue() As Decimal
    End Class
End Namespace
