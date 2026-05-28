Imports System
Imports System.Collections.Generic
Imports System.Data

Namespace DashboardMainDemo
    Public Class SalesPerformanceDataGenerator
        Inherits SalesDataGenerator

        Public Class TotalSalesItem
            Public Property State() As String
            Public Property Category() As String
            Public Property Product() As String
            Public Property RevenueYTD() As Decimal
            Public Property RevenueYTDTarget() As Decimal
            Public Property RevenueQTD() As Decimal
            Public Property RevenueQTDTarget() As Decimal
            Public Property UnitsSoldYTD() As Integer
            Public Property UnitsSoldYTDTarget() As Integer
        End Class

        Public Class MonthlySalesItem
            Public Property State() As String
            Public Property Product() As String
            Public Property Category() As String
            Public Property CurrentDate() As Date
            Public Property Revenue() As Decimal
            Public Property RevenueTarget() As Decimal
            Public Property UnitsSold() As Integer
            Public Property UnitsSoldTarget() As Integer
        End Class

        Public Class KeyMetricsItem
            Public Property RevenueYTD() As Decimal
            Public Property RevenueYTDTarget() As Decimal
            Public Property ExpensesYTD() As Decimal
            Public Property ExpensesYTDTarget() As Decimal
            Public Property ProfitYTD() As Decimal
            Public Property ProfitYTDTarget() As Decimal
            Public Property AvgOrderSizeYTD() As Decimal
            Public Property AvgOrderSizeYTDTarget() As Decimal
            Public Property NewCustomersYTD() As Integer
            Public Property NewCustomersYTDTarget() As Integer
            Public Property MarketShare() As Single
        End Class

        Private ReadOnly _monthlySales As New List(Of MonthlySalesItem)()
        Private ReadOnly _totalSales As New List(Of TotalSalesItem)()
        Private ReadOnly item As New KeyMetricsItem()

        Public ReadOnly Property MonthlySales() As IEnumerable(Of MonthlySalesItem)
            Get
                Return _monthlySales
            End Get
        End Property
        Public ReadOnly Property TotalSales() As IEnumerable(Of TotalSalesItem)
            Get
                Return _totalSales
            End Get
        End Property
        Public ReadOnly Property KeyMetrics() As IEnumerable(Of KeyMetricsItem)
            Get
                Return New KeyMetricsItem() { item }
            End Get
        End Property

        Public Sub New(ByVal dataSet As DataSet)
            MyBase.New(dataSet)
        End Sub
        Protected Overrides Sub Generate(ByVal context As Context)
            Dim tsItem As TotalSalesItem = New TotalSalesItem With {.State = context.State, .Category = context.CategoryName, .Product = context.ProductName}
            Dim y As Integer = Date.Today.Year - 1
            For month As Integer = 1 To 12
                Dim dt As New Date(y, month, 1)
                context.UnitsSoldGenerator.Next()
                Dim uSold As Integer = context.UnitsSoldGenerator.UnitsSold
                Dim uSoldTarget As Integer = context.UnitsSoldGenerator.UnitsSoldTarget
                Dim rev As Decimal = uSold * context.ListPrice
                Dim revTarget As Decimal = uSoldTarget * context.ListPrice
                _monthlySales.Add(New MonthlySalesItem With {.State = context.State, .Product = context.ProductName, .Category = context.CategoryName, .CurrentDate = dt, .UnitsSold = uSold, .UnitsSoldTarget = uSoldTarget, .Revenue = rev, .RevenueTarget = revTarget})
                tsItem.RevenueYTD += rev
                tsItem.RevenueYTDTarget += revTarget
                tsItem.UnitsSoldYTD += uSold
                tsItem.UnitsSoldYTDTarget += uSoldTarget
                If month >= 10 AndAlso month <= 12 Then
                    tsItem.RevenueQTD += rev
                    tsItem.RevenueQTDTarget += revTarget
                End If
                item.RevenueYTD += rev
                item.RevenueYTDTarget += revTarget
            Next month
            _totalSales.Add(tsItem)
        End Sub
        Protected Overrides Sub EndGenerate()
            MyBase.EndGenerate()
            item.ExpensesYTD = item.RevenueYTDTarget * 0.2D
            item.ExpensesYTDTarget = item.RevenueYTDTarget * 0.1999D
            item.ProfitYTD = item.RevenueYTD - item.ExpensesYTD
            item.ProfitYTDTarget = item.RevenueYTDTarget - item.ExpensesYTDTarget
            item.AvgOrderSizeYTD = item.RevenueYTD * 0.006D
            item.AvgOrderSizeYTDTarget = item.RevenueYTDTarget * 0.0055D
            item.NewCustomersYTD = CInt((Math.Round(item.RevenueYTD * 0.0013D)))
            item.NewCustomersYTDTarget = CInt((Math.Round(item.RevenueYTDTarget * 0.00125D)))
            item.MarketShare = 0.23F
        End Sub
    End Class
End Namespace
