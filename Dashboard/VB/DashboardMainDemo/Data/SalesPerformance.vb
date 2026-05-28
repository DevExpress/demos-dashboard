Imports System
Imports System.Collections.Generic
Imports System.Data

Namespace DashboardMainDemo

    Public Class SalesPerformanceDataGenerator
        Inherits DashboardMainDemo.SalesDataGenerator

        Public Class TotalSalesItem

            Public Property State As String

            Public Property Category As String

            Public Property Product As String

            Public Property RevenueYTD As Decimal

            Public Property RevenueYTDTarget As Decimal

            Public Property RevenueQTD As Decimal

            Public Property RevenueQTDTarget As Decimal

            Public Property UnitsSoldYTD As Integer

            Public Property UnitsSoldYTDTarget As Integer
        End Class

        Public Class MonthlySalesItem

            Public Property State As String

            Public Property Product As String

            Public Property Category As String

            Public Property CurrentDate As DateTime

            Public Property Revenue As Decimal

            Public Property RevenueTarget As Decimal

            Public Property UnitsSold As Integer

            Public Property UnitsSoldTarget As Integer
        End Class

        Public Class KeyMetricsItem

            Public Property RevenueYTD As Decimal

            Public Property RevenueYTDTarget As Decimal

            Public Property ExpensesYTD As Decimal

            Public Property ExpensesYTDTarget As Decimal

            Public Property ProfitYTD As Decimal

            Public Property ProfitYTDTarget As Decimal

            Public Property AvgOrderSizeYTD As Decimal

            Public Property AvgOrderSizeYTDTarget As Decimal

            Public Property NewCustomersYTD As Integer

            Public Property NewCustomersYTDTarget As Integer

            Public Property MarketShare As Single
        End Class

        Private ReadOnly _monthlySales As System.Collections.Generic.List(Of DashboardMainDemo.SalesPerformanceDataGenerator.MonthlySalesItem) = New System.Collections.Generic.List(Of DashboardMainDemo.SalesPerformanceDataGenerator.MonthlySalesItem)()

        Private ReadOnly _totalSales As System.Collections.Generic.List(Of DashboardMainDemo.SalesPerformanceDataGenerator.TotalSalesItem) = New System.Collections.Generic.List(Of DashboardMainDemo.SalesPerformanceDataGenerator.TotalSalesItem)()

        Private ReadOnly item As DashboardMainDemo.SalesPerformanceDataGenerator.KeyMetricsItem = New DashboardMainDemo.SalesPerformanceDataGenerator.KeyMetricsItem()

        Public ReadOnly Property MonthlySales As IEnumerable(Of DashboardMainDemo.SalesPerformanceDataGenerator.MonthlySalesItem)
            Get
                Return Me._monthlySales
            End Get
        End Property

        Public ReadOnly Property TotalSales As IEnumerable(Of DashboardMainDemo.SalesPerformanceDataGenerator.TotalSalesItem)
            Get
                Return Me._totalSales
            End Get
        End Property

        Public ReadOnly Property KeyMetrics As IEnumerable(Of DashboardMainDemo.SalesPerformanceDataGenerator.KeyMetricsItem)
            Get
                Return New DashboardMainDemo.SalesPerformanceDataGenerator.KeyMetricsItem() {Me.item}
            End Get
        End Property

        Public Sub New(ByVal dataSet As System.Data.DataSet)
            MyBase.New(dataSet)
        End Sub

        Protected Overrides Sub Generate(ByVal context As DashboardMainDemo.SalesDataGenerator.Context)
            Dim tsItem As DashboardMainDemo.SalesPerformanceDataGenerator.TotalSalesItem = New DashboardMainDemo.SalesPerformanceDataGenerator.TotalSalesItem With {.State = context.State, .Category = context.CategoryName, .Product = context.ProductName}
            Dim y As Integer = System.DateTime.Today.Year - 1
            For month As Integer = 1 To 12
                Dim dt As System.DateTime = New System.DateTime(y, month, 1)
                context.UnitsSoldGenerator.[Next]()
                Dim uSold As Integer = context.UnitsSoldGenerator.UnitsSold
                Dim uSoldTarget As Integer = context.UnitsSoldGenerator.UnitsSoldTarget
                Dim rev As Decimal = uSold * context.ListPrice
                Dim revTarget As Decimal = uSoldTarget * context.ListPrice
                Me._monthlySales.Add(New DashboardMainDemo.SalesPerformanceDataGenerator.MonthlySalesItem With {.State = context.State, .Product = context.ProductName, .Category = context.CategoryName, .CurrentDate = dt, .UnitsSold = uSold, .UnitsSoldTarget = uSoldTarget, .Revenue = rev, .RevenueTarget = revTarget})
                tsItem.RevenueYTD += rev
                tsItem.RevenueYTDTarget += revTarget
                tsItem.UnitsSoldYTD += uSold
                tsItem.UnitsSoldYTDTarget += uSoldTarget
                If month >= 10 AndAlso month <= 12 Then
                    tsItem.RevenueQTD += rev
                    tsItem.RevenueQTDTarget += revTarget
                End If

                Me.item.RevenueYTD += rev
                Me.item.RevenueYTDTarget += revTarget
            Next

            Me._totalSales.Add(tsItem)
        End Sub

        Protected Overrides Sub EndGenerate()
            MyBase.EndGenerate()
            Me.item.ExpensesYTD = Me.item.RevenueYTDTarget * 0.2D
            Me.item.ExpensesYTDTarget = Me.item.RevenueYTDTarget * 0.1999D
            Me.item.ProfitYTD = Me.item.RevenueYTD - Me.item.ExpensesYTD
            Me.item.ProfitYTDTarget = Me.item.RevenueYTDTarget - Me.item.ExpensesYTDTarget
            Me.item.AvgOrderSizeYTD = Me.item.RevenueYTD * 0.006D
            Me.item.AvgOrderSizeYTDTarget = Me.item.RevenueYTDTarget * 0.0055D
            Me.item.NewCustomersYTD = CInt(System.Math.Round(Me.item.RevenueYTD * 0.0013D))
            Me.item.NewCustomersYTDTarget = CInt(System.Math.Round(Me.item.RevenueYTDTarget * 0.00125D))
            Me.item.MarketShare = 0.23F
        End Sub
    End Class
End Namespace
