Imports System
Imports System.Collections.Generic
Imports System.Data

Namespace DashboardMainDemo
    Public Class SalesPerformanceDataGenerator
        Inherits SalesDataGenerator
        Public Class TotalSalesItem
            Private uSoldYTDTarget As Integer
            Private uSoldYTD As Integer
            Private revQTDTarget As Decimal
            Private revQTD As Decimal
            Private revYTDTarget As Decimal
            Private revYTD As Decimal
            Private prod As String
            Private cat As String
            Private st As String

            Public Property State As String
                Get
                    Return st
                End Get
                Set(value As String)
                    st = value
                End Set
            End Property
            Public Property Category As String
                Get
                    Return cat
                End Get
                Set(value As String)
                    cat = value
                End Set
            End Property
            Public Property Product As String
                Get
                    Return prod
                End Get
                Set(value As String)
                    prod = value
                End Set
            End Property
            Public Property RevenueYTD As Decimal
                Get
                    Return revYTD
                End Get
                Set(value As Decimal)
                    revYTD = value
                End Set
            End Property
            Public Property RevenueYTDTarget As Decimal
                Get
                    Return revYTDTarget
                End Get
                Set(value As Decimal)
                    revYTDTarget = value
                End Set
            End Property
            Public Property RevenueQTD As Decimal
                Get
                    Return revQTD
                End Get
                Set(value As Decimal)
                    revQTD = value
                End Set
            End Property
            Public Property RevenueQTDTarget As Decimal
                Get
                    Return revQTDTarget
                End Get
                Set(value As Decimal)
                    revQTDTarget = value
                End Set
            End Property
            Public Property UnitsSoldYTD As Integer
                Get
                    Return uSoldYTD
                End Get
                Set(value As Integer)
                    uSoldYTD = value
                End Set
            End Property
            Public Property UnitsSoldYTDTarget As Integer
                Get
                    Return uSoldYTDTarget
                End Get
                Set(value As Integer)
                    uSoldYTDTarget = value
                End Set
            End Property
        End Class

        Public Class MonthlySalesItem
            Private uSoldTarget As Integer
            Private uSold As Integer
            Private revTarget As Decimal
            Private rev As Decimal
            Private curtDate As Date
            Private cat As String
            Private prod As String
            Private st As String

            Public Property State As String
                Get
                    Return st
                End Get
                Set(value As String)
                    st = value
                End Set
            End Property
            Public Property Product As String
                Get
                    Return prod
                End Get
                Set(value As String)
                    prod = value
                End Set
            End Property
            Public Property Category As String
                Get
                    Return cat
                End Get
                Set(value As String)
                    cat = value
                End Set
            End Property
            Public Property CurrentDate As Date
                Get
                    Return curtDate
                End Get
                Set(value As Date)
                    curtDate = value
                End Set
            End Property
            Public Property Revenue As Decimal
                Get
                    Return rev
                End Get
                Set(value As Decimal)
                    rev = value
                End Set
            End Property
            Public Property RevenueTarget As Decimal
                Get
                    Return revTarget
                End Get
                Set(value As Decimal)
                    revTarget = value
                End Set
            End Property
            Public Property UnitsSold As Integer
                Get
                    Return uSold
                End Get
                Set(value As Integer)
                    uSold = value
                End Set
            End Property
            Public Property UnitsSoldTarget As Integer
                Get
                    Return uSoldTarget
                End Get
                Set(value As Integer)
                    uSoldTarget = value
                End Set
            End Property
        End Class

        Public Class KeyMetricsItem
            Private marShare As Single
            Private newCustYTDTarget As Integer
            Private newCustYTD As Integer
            Private avgOrdrSizeYTDTarget As Decimal
            Private avgOrdrSizeYTD As Decimal
            Private proYTDTarget As Decimal
            Private proYTD As Decimal
            Private expYTDTarget As Decimal
            Private expYTD As Decimal
            Private revYTDTarget As Decimal
            Private revYTD As Decimal

            Public Property RevenueYTD As Decimal
                Get
                    Return revYTD
                End Get
                Set(value As Decimal)
                    revYTD = value
                End Set
            End Property
            Public Property RevenueYTDTarget As Decimal
                Get
                    Return revYTDTarget
                End Get
                Set(value As Decimal)
                    revYTDTarget = value
                End Set
            End Property
            Public Property ExpensesYTD As Decimal
                Get
                    Return expYTD
                End Get
                Set(value As Decimal)
                    expYTD = value
                End Set
            End Property
            Public Property ExpensesYTDTarget As Decimal
                Get
                    Return expYTDTarget
                End Get
                Set(value As Decimal)
                    expYTDTarget = value
                End Set
            End Property
            Public Property ProfitYTD As Decimal
                Get
                    Return proYTD
                End Get
                Set(value As Decimal)
                    proYTD = value
                End Set
            End Property
            Public Property ProfitYTDTarget As Decimal
                Get
                    Return proYTDTarget
                End Get
                Set(value As Decimal)
                    proYTDTarget = value
                End Set
            End Property
            Public Property AvgOrderSizeYTD As Decimal
                Get
                    Return avgOrdrSizeYTD
                End Get
                Set(value As Decimal)
                    avgOrdrSizeYTD = value
                End Set
            End Property
            Public Property AvgOrderSizeYTDTarget As Decimal
                Get
                    Return avgOrdrSizeYTDTarget
                End Get
                Set(value As Decimal)
                    avgOrdrSizeYTDTarget = value
                End Set
            End Property
            Public Property NewCustomersYTD As Integer
                Get
                    Return newCustYTD
                End Get
                Set(value As Integer)
                    newCustYTD = value
                End Set
            End Property
            Public Property NewCustomersYTDTarget As Integer
                Get
                    Return newCustYTDTarget
                End Get
                Set(value As Integer)
                    newCustYTDTarget = value
                End Set
            End Property
            Public Property MarketShare As Single
                Get
                    Return marShare
                End Get
                Set(value As Single)
                    marShare = value
                End Set
            End Property
        End Class

        Private ReadOnly monthlySalesField As List(Of MonthlySalesItem) = New List(Of MonthlySalesItem)()
        Private ReadOnly totalSalesField As List(Of TotalSalesItem) = New List(Of TotalSalesItem)()
        Private ReadOnly item As KeyMetricsItem = New KeyMetricsItem()

        Public ReadOnly Property MonthlySales As IEnumerable(Of MonthlySalesItem)
            Get
                Return monthlySalesField
            End Get
        End Property
        Public ReadOnly Property TotalSales As IEnumerable(Of TotalSalesItem)
            Get
                Return totalSalesField
            End Get
        End Property
        Public ReadOnly Property KeyMetrics As IEnumerable(Of KeyMetricsItem)
            Get
                Return New KeyMetricsItem() {item}
            End Get
        End Property

        Public Sub New(dataSet As DataSet)
            MyBase.New(dataSet)
        End Sub
        Protected Overrides Sub Generate(context As Context)
            Dim tsItem As TotalSalesItem = New TotalSalesItem With {
                .State = context.State,
                .Category = context.CategoryName,
                .Product = context.ProductName
            }
            Dim y = Date.Today.Year - 1
            For month As Integer = 1 To 12
                Dim dt As Date = New Date(y, month, 1)
                context.UnitsSoldGenerator.Next()
                Dim uSold = context.UnitsSoldGenerator.UnitsSold
                Dim uSoldTarget = context.UnitsSoldGenerator.UnitsSoldTarget
                Dim rev = uSold * context.ListPrice
                Dim revTarget = uSoldTarget * context.ListPrice
                monthlySalesField.Add(New MonthlySalesItem With {
                    .State = context.State,
                    .Product = context.ProductName,
                    .Category = context.CategoryName,
                    .CurrentDate = dt,
                    .UnitsSold = uSold,
                    .UnitsSoldTarget = uSoldTarget,
                    .Revenue = rev,
                    .RevenueTarget = revTarget
                })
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
            Next
            totalSalesField.Add(tsItem)
        End Sub
        Protected Overrides Sub EndGenerate()
            MyBase.EndGenerate()
            item.ExpensesYTD = item.RevenueYTDTarget * 0.2D
            item.ExpensesYTDTarget = item.RevenueYTDTarget * 0.1999D
            item.ProfitYTD = item.RevenueYTD - item.ExpensesYTD
            item.ProfitYTDTarget = item.RevenueYTDTarget - item.ExpensesYTDTarget
            item.AvgOrderSizeYTD = item.RevenueYTD * 0.006D
            item.AvgOrderSizeYTDTarget = item.RevenueYTDTarget * 0.0055D
            item.NewCustomersYTD = CInt(Math.Round(item.RevenueYTD * 0.0013D))
            item.NewCustomersYTDTarget = CInt(Math.Round(item.RevenueYTDTarget * 0.00125D))
            item.MarketShare = 0.23F
        End Sub
    End Class
End Namespace
