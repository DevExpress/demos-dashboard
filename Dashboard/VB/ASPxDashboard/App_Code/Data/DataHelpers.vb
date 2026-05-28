Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Data
Imports DevExpress.Data.Utils

Namespace DashboardMainDemo
    Public NotInheritable Class DataHelper

        Private Sub New()
        End Sub

        Public Shared Function Random(ByVal rnd As NonCryptographicRandom, ByVal deviation As Double, ByVal positive As Boolean) As Double
            Dim rand As Integer = rnd.Next(If(positive, 0, -1000000), 1000000)
            Return CDbl(rand) / 1000000 * deviation
        End Function
        Public Shared Function Random(ByVal rnd As NonCryptographicRandom, ByVal deviation As Double) As Double
            Return Random(rnd, deviation, False)
        End Function
    End Class

    Public Class ProductClass
        Private ReadOnly productIDs As New List(Of Integer)()
        Private ReadOnly minPrice? As Decimal
        Private ReadOnly maxPrice? As Decimal

        Private privateSaleProbability As Double
        Public Property SaleProbability() As Double
            Get
                Return privateSaleProbability
            End Get
            Private Set(ByVal value As Double)
                privateSaleProbability = value
            End Set
        End Property

        Public Sub New(ByVal minPrice? As Decimal, ByVal maxPrice? As Decimal, ByVal saleProbability As Double)
            Me.minPrice = minPrice
            Me.maxPrice = maxPrice
            Me.SaleProbability = saleProbability
        End Sub
        Public Function AddProduct(ByVal productID As Integer, ByVal price As Decimal) As Boolean
            Dim satisfyMinPrice As Boolean = (Not minPrice.HasValue) OrElse price >= minPrice.Value
            Dim satisfyMaxPrice As Boolean = (Not maxPrice.HasValue) OrElse price < maxPrice.Value
            If satisfyMinPrice AndAlso satisfyMaxPrice Then
                productIDs.Add(productID)
                Return True
            End If
            Return False
        End Function
        Public Function ContainsProduct(ByVal productID As Integer) As Boolean
            Return productIDs.Contains(productID)
        End Function
    End Class

    Public Class ProductClasses
        Inherits List(Of ProductClass)

        Default Public Shadows ReadOnly Property Item(ByVal productID As Integer) As ProductClass
            Get
                For Each productClass As ProductClass In Me
                    If productClass.ContainsProduct(productID) Then
                        Return productClass
                    End If
                Next productClass
                Throw New ArgumentException("procutID")
            End Get
        End Property

        Public Sub New(ByVal products As ICollection)
            Add(New ProductClass(Nothing, 100D, 0.5))
            Add(New ProductClass(100D, 500D, 0.4))
            Add(New ProductClass(500D, 1500D, 0.3))
            Add(New ProductClass(1500D, Nothing, 0.2))
            For Each product As DataRow In products
                Dim productID As Integer = DirectCast(product("ProductID"), Integer)
                Dim listPrice As Decimal = DirectCast(product("ListPrice"), Decimal)
                For Each productClass As ProductClass In Me
                    If productClass.AddProduct(productID, listPrice) Then
                        Exit For
                    End If
                Next productClass
            Next product
        End Sub
    End Class

    Public Class RegionClasses
        Inherits Dictionary(Of Integer, Double)

        Public Sub New(ByVal regions As ICollection)
            Dim numberEmployeesMin? As Integer = Nothing
            For Each region As DataRow In regions
                Dim numberEmployees As Short = DirectCast(region("NumberEmployees"), Short)
                numberEmployeesMin = If(numberEmployeesMin.HasValue, Math.Min(numberEmployeesMin.Value, numberEmployees), numberEmployees)
            Next region
            For Each region As DataRow In regions
                Add(DirectCast(region("RegionID"), Integer), DirectCast(region("NumberEmployees"), Short) / CDbl(numberEmployeesMin.Value))
            Next region
        End Sub
    End Class

    Public Class UnitsSoldRandomGenerator
        Protected Shared MinUnitsSold As Integer = 5

        Private ReadOnly rnd As NonCryptographicRandom
        Private ReadOnly startUnitsSold As Integer
        Private prevUnitsSold? As Integer
        Private prevPrevUnitsSold? As Integer
        Private isFirst As Boolean = True

        Private privateUnitsSold As Integer
        Public Property UnitsSold() As Integer
            Get
                Return privateUnitsSold
            End Get
            Private Set(ByVal value As Integer)
                privateUnitsSold = value
            End Set
        End Property
        Private privateUnitsSoldTarget As Integer
        Public Property UnitsSoldTarget() As Integer
            Get
                Return privateUnitsSoldTarget
            End Get
            Private Set(ByVal value As Integer)
                privateUnitsSoldTarget = value
            End Set
        End Property

        Public Sub New(ByVal rand As NonCryptographicRandom, ByVal startUnitsSold As Integer)
            rnd = rand
            Me.startUnitsSold = Math.Max(startUnitsSold, MinUnitsSold)
        End Sub
        Protected Overridable Function GetUnitsSoldDeviation() As Double
            Return UnitsSold * 0.5
        End Function
        Public Sub [Next]()
            If isFirst Then
                UnitsSold = startUnitsSold
                isFirst = False
            Else
                UnitsSold = UnitsSold + CInt((Math.Round(DataHelper.Random(rnd, GetUnitsSoldDeviation()))))
                UnitsSold = Math.Max(UnitsSold, MinUnitsSold)
            End If
            Dim unitsSoldSum As Integer = UnitsSold
            Dim count As Integer = 1
            If prevUnitsSold.HasValue Then
                unitsSoldSum += prevUnitsSold.Value
                count += 1
            End If
            If prevPrevUnitsSold.HasValue Then
                unitsSoldSum += prevPrevUnitsSold.Value
                count += 1
            End If
            UnitsSoldTarget = CInt((Math.Round(CDbl(unitsSoldSum) / count)))
            UnitsSoldTarget = UnitsSoldTarget + CInt((Math.Round(DataHelper.Random(rnd, UnitsSoldTarget))))
            prevPrevUnitsSold = prevUnitsSold
            prevUnitsSold = UnitsSold
        End Sub
    End Class
End Namespace
