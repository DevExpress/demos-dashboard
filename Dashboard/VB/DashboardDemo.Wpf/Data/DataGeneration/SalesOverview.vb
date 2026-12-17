Imports System
Imports System.Collections.Generic
Imports System.Data

Namespace DashboardMainDemo
    Public Class SalesOverviewDataGenerator
        Inherits SalesDataGenerator
        Public Class DataItem
            Private sTarget As Decimal
            Private sal As Decimal
            Private curtDate As Date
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
            Public Property CurrentDate As Date
                Get
                    Return curtDate
                End Get
                Set(value As Date)
                    curtDate = value
                End Set
            End Property
            Public Property Sales As Decimal
                Get
                    Return sal
                End Get
                Set(value As Decimal)
                    sal = value
                End Set
            End Property
            Public Property SalesTarget As Decimal
                Get
                    Return sTarget
                End Get
                Set(value As Decimal)
                    sTarget = value
                End Set
            End Property
        End Class

        Public Class DataKey
            Private ReadOnly state As String
            Private ReadOnly category As String
            Private ReadOnly dt As Date

            Public Sub New(state As String, category As String, dt As Date)
                Me.state = state
                Me.category = category
                Me.dt = dt
            End Sub
            Public Overrides Function Equals(obj As Object) As Boolean
                Dim key = CType(obj, DataKey)
                Return Equals(key.state, state) AndAlso Equals(key.category, category) AndAlso key.dt = dt
            End Function
            Public Overrides Function GetHashCode() As Integer
                Return state.GetHashCode() Xor category.GetHashCode() Xor dt.GetHashCode()
            End Function
        End Class

        Private ReadOnly dat As Dictionary(Of DataKey, DataItem) = New Dictionary(Of DataKey, DataItem)()
        Private ReadOnly startDate As Date
        Private ReadOnly endDate As Date

        Public ReadOnly Property Data As IEnumerable(Of DataItem)
            Get
                Return dat.Values
            End Get
        End Property

        Public Sub New(dataSet As DataSet)
            MyBase.New(dataSet)
            endDate = Date.Today
            startDate = New Date(endDate.Year - 2, 1, 1)
        End Sub
        Protected Overrides Sub Generate(context As Context)
            Dim dt = startDate
            While dt < endDate
                If dt.DayOfWeek = DayOfWeek.Monday Then
                    context.UnitsSoldGenerator.Next()
                    Dim sales = context.UnitsSoldGenerator.UnitsSold * context.ListPrice
                    Dim salesTarget = context.UnitsSoldGenerator.UnitsSoldTarget * context.ListPrice
                    Dim datKey As DataKey = New DataKey(context.State, context.CategoryName, dt)
                    Dim datItem As DataItem = Nothing
                    If Not dat.TryGetValue(datKey, datItem) Then
                        datItem = New DataItem With {
                            .CurrentDate = dt,
                            .Category = context.CategoryName,
                            .State = context.State
                        }
                        dat.Add(datKey, datItem)
                    End If
                    datItem.Sales += sales
                    datItem.SalesTarget += salesTarget
                End If
                dt = dt.AddDays(1)
            End While
        End Sub
    End Class
End Namespace
