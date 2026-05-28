Imports System
Imports System.Collections.Generic
Imports System.Data
Imports DevExpress.Data.Utils

Namespace DashboardMainDemo

    Public Class MonthlySalesItem

        Public Property ProductName As String

        Public Property CategoryName As String

        Public Property ShippedDate As DateTime

        Public Property ProductSales As Decimal
    End Class

    Friend Class MonthlyUnitSoldRandomGenerator
        Inherits DashboardMainDemo.UnitsSoldRandomGenerator

        Public Sub New(ByVal rand As DevExpress.Data.Utils.NonCryptographicRandom, ByVal startUnitsSold As Integer)
            MyBase.New(rand, startUnitsSold)
            DashboardMainDemo.UnitsSoldRandomGenerator.MinUnitsSold = 0
        End Sub

        Protected Overrides Function GetUnitsSoldDeviation() As Double
            Return Me.UnitsSold
        End Function
    End Class

    Public Class MonthlySalesDataGenerator
        Inherits DashboardMainDemo.SalesDataGenerator

        Private ReadOnly _dailySales As System.Collections.Generic.List(Of DashboardMainDemo.MonthlySalesItem) = New System.Collections.Generic.List(Of DashboardMainDemo.MonthlySalesItem)()

        Public Sub New(ByVal ds As System.Data.DataSet)
            MyBase.New(ds)
        End Sub

        Public ReadOnly Property DailySales As IEnumerable(Of DashboardMainDemo.MonthlySalesItem)
            Get
                Return Me._dailySales
            End Get
        End Property

        Protected Overrides Function CreateUnitsSoldGenerator(ByVal regionWeight As Double, ByVal productClass As DashboardMainDemo.ProductClass) As UnitsSoldRandomGenerator
            Return New DashboardMainDemo.MonthlyUnitSoldRandomGenerator(Me.Random, CInt(System.Math.Ceiling(productClass.SaleProbability * regionWeight)))
        End Function

        Protected Overrides Sub Generate(ByVal context As DashboardMainDemo.SalesDataGenerator.Context)
            Dim startDate As System.DateTime = New System.DateTime(System.DateTime.Today.Year - 3, System.DateTime.Today.Month, 1)
            For i As Integer = 0 To 24 - 1
                context.UnitsSoldGenerator.[Next]()
                Me._dailySales.Add(New DashboardMainDemo.MonthlySalesItem() With {.ProductName = context.ProductName, .CategoryName = context.CategoryName, .ShippedDate = startDate.AddMonths(i), .ProductSales = context.UnitsSoldGenerator.UnitsSold * context.ListPrice})
            Next
        End Sub
    End Class
End Namespace
