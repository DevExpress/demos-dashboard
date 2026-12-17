Imports System.Data
Imports System.Collections.Generic

Namespace DashboardMainDemo
    Public Class RevenueAnalysisDataGenerator
        Inherits SalesDataGenerator
        Public Class DataItem
            Private uSold As Integer
            Private rev As Decimal
            Private prod As String
            Private cat As String
            Private st As String
            Private y As Integer

            Public Property Year As Integer
                Get
                    Return y
                End Get
                Set(value As Integer)
                    y = value
                End Set
            End Property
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
            Public Property Revenue As Decimal
                Get
                    Return rev
                End Get
                Set(value As Decimal)
                    rev = value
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
        End Class

        Const YearsCount As Integer = 3

        Private ReadOnly dat As List(Of DataItem) = New List(Of DataItem)()

        Public ReadOnly Property Data As IEnumerable(Of DataItem)
            Get
                Return dat
            End Get
        End Property

        Public Sub New(dataSet As DataSet)
            MyBase.New(dataSet)
        End Sub
        Protected Overrides Sub Generate(context As Context)
            Dim startYear = Date.Today.Year - YearsCount
            For i = 0 To YearsCount - 1
                Dim year = startYear + i
                context.UnitsSoldGenerator.Next()
                Dim unitsSold = context.UnitsSoldGenerator.UnitsSold * 12
                Dim revenue = unitsSold * context.ListPrice
                dat.Add(New DataItem With {
                    .State = context.State,
                    .Category = context.CategoryName,
                    .Product = context.ProductName,
                    .Year = year,
                    .Revenue = revenue,
                    .UnitsSold = unitsSold
                })
            Next
        End Sub
    End Class
End Namespace
