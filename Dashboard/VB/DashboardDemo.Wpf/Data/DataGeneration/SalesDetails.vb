Imports System
Imports System.Data
Imports System.Collections.Generic

Namespace DashboardMainDemo
    Public Class SalesDetailsDataGenerator
        Inherits SalesDataGenerator
        Public Class DataItem
            Private retTarget As Integer
            Private ret As Integer
            Private uSoldTarget As Integer
            Private uSold As Integer
            Private uReceived As Integer
            Private revTarget As Decimal
            Private rev As Decimal
            Private curtDate As Date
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
            Public Property Returns As Integer
                Get
                    Return ret
                End Get
                Set(value As Integer)
                    ret = value
                End Set
            End Property
            Public Property ReturnsTarget As Integer
                Get
                    Return retTarget
                End Get
                Set(value As Integer)
                    retTarget = value
                End Set
            End Property
            Public Property UnitsReceived As Integer
                Get
                    Return uReceived
                End Get
                Set(value As Integer)
                    uReceived = value
                End Set
            End Property
        End Class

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
            Dim rand = Random
            Dim year = Date.Today.Year - 1
            For month As Integer = 1 To 12
                Dim _date As Date = New Date(year, month, 1)
                context.UnitsSoldGenerator.Next()
                Dim uSold = context.UnitsSoldGenerator.UnitsSold
                Dim uSoldTarget = context.UnitsSoldGenerator.UnitsSoldTarget
                Dim ret As Integer = CInt(Math.Round(uSold * rand.NextDouble() * 0.5))
                Dim retTarget As Integer = Math.Round(uSoldTarget * 0.25)
                Dim uReceived = uSold + rand.Next(-2, 3)
                Dim rev = (uSold - ret) * context.ListPrice
                Dim revTarget = (uSoldTarget - retTarget) * context.ListPrice
                dat.Add(New DataItem With {
                    .State = context.State,
                    .Category = context.CategoryName,
                    .Product = context.ProductName,
                    .CurrentDate = _date,
                    .UnitsSold = uSold,
                    .UnitsSoldTarget = uSoldTarget,
                    .Returns = ret,
                    .ReturnsTarget = retTarget,
                    .Revenue = rev,
                    .RevenueTarget = revTarget,
                    .UnitsReceived = uReceived
                })
            Next
        End Sub
    End Class
End Namespace
