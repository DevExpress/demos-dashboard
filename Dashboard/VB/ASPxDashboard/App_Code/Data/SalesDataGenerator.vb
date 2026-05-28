Imports System
Imports System.Data
Imports System.Linq
Imports DevExpress.Data.Utils

Namespace DashboardMainDemo
    Public MustInherit Class SalesDataGenerator
        Public Class Context
            Private privateState As String
            Public Property State() As String
                Get
                    Return privateState
                End Get
                Private Set(ByVal value As String)
                    privateState = value
                End Set
            End Property
            Private privateProductName As String
            Public Property ProductName() As String
                Get
                    Return privateProductName
                End Get
                Private Set(ByVal value As String)
                    privateProductName = value
                End Set
            End Property
            Private privateCategoryName As String
            Public Property CategoryName() As String
                Get
                    Return privateCategoryName
                End Get
                Private Set(ByVal value As String)
                    privateCategoryName = value
                End Set
            End Property
            Private privateListPrice As Decimal
            Public Property ListPrice() As Decimal
                Get
                    Return privateListPrice
                End Get
                Private Set(ByVal value As Decimal)
                    privateListPrice = value
                End Set
            End Property
            Private privateUnitsSoldGenerator As UnitsSoldRandomGenerator
            Public Property UnitsSoldGenerator() As UnitsSoldRandomGenerator
                Get
                    Return privateUnitsSoldGenerator
                End Get
                Private Set(ByVal value As UnitsSoldRandomGenerator)
                    privateUnitsSoldGenerator = value
                End Set
            End Property
            Public Sub New(ByVal st As String, ByVal prodName As String, ByVal catName As String, ByVal lPrice As Decimal, ByVal uSoldGenerator As UnitsSoldRandomGenerator)
                State = st
                ProductName = prodName
                CategoryName = catName
                ListPrice = lPrice
                UnitsSoldGenerator = uSoldGenerator
            End Sub
        End Class
        '
        Protected Shared Function GetState(ByVal region As DataRow) As String
            Return region.Field(Of String)("Region")
        End Function
        Protected Shared Function GetProductName(ByVal product As DataRow) As String
            Return product.Field(Of String)("Name")
        End Function
        Protected Shared Function GetListPrice(ByVal product As DataRow) As Decimal
            Return product.Field(Of Decimal)("ListPrice")
        End Function
        '
        Private ReadOnly categoriesTable As DataTable
        Private ReadOnly productsTable As DataTable
        Private ReadOnly regionsTable As DataTable
        Private ReadOnly rand As New NonCryptographicRandom(1)
        Private ReadOnly _prodClasses As ProductClasses
        Private ReadOnly _regClasses As RegionClasses

        Protected ReadOnly Property Regions() As DataRowCollection
            Get
                Return regionsTable.Rows
            End Get
        End Property
        Protected ReadOnly Property Products() As DataRowCollection
            Get
                Return productsTable.Rows
            End Get
        End Property
        Protected ReadOnly Property ProdClasses() As ProductClasses
            Get
                Return _prodClasses
            End Get
        End Property
        Protected ReadOnly Property RegClasses() As RegionClasses
            Get
                Return _regClasses
            End Get
        End Property
        Protected ReadOnly Property Random() As NonCryptographicRandom
            Get
                Return rand
            End Get
        End Property

        Protected Sub New(ByVal ds As DataSet)
            categoriesTable = ds.Tables("Categories")
            productsTable = ds.Tables("Products")
            regionsTable = ds.Tables("Regions")
            _prodClasses = New ProductClasses(productsTable.Rows)
            _regClasses = New RegionClasses(regionsTable.Rows)
        End Sub
        Protected Function GetRegionWeight(ByVal region As DataRow) As Double
            Return _regClasses(DirectCast(region("RegionID"), Integer))
        End Function
        Protected Function GetProductClass(ByVal product As DataRow) As ProductClass
            Return _prodClasses(DirectCast(product("ProductID"), Integer))
        End Function
        Protected Function GetCategoryName(ByVal product As DataRow) As String
            Dim categoryId As Integer = product.Field(Of Integer)("CategoryID")
            Dim categoryRow As DataRow = categoriesTable.AsEnumerable().FirstOrDefault(Function(row) row.Field(Of Integer)("CategoryID") = categoryId)
            Return categoryRow.Field(Of String)("CategoryName")
        End Function
        Protected Overridable Function CreateUnitsSoldGenerator(ByVal regionWeight As Double, ByVal productClass As ProductClass) As UnitsSoldRandomGenerator
            Return New UnitsSoldRandomGenerator(rand, CInt((Math.Ceiling(productClass.SaleProbability * regionWeight))))
        End Function
        Protected MustOverride Sub Generate(ByVal context As Context)
        Protected Overridable Sub EndGenerate()
        End Sub
        '
        Public Sub Generate()
            For Each region As DataRow In Regions
                Dim state As String = GetState(region)
                Dim regionWeight As Double = GetRegionWeight(region)
                For Each product As DataRow In Products
                    Dim unitsSoldgenerator As UnitsSoldRandomGenerator = CreateUnitsSoldGenerator(regionWeight, GetProductClass(product))
                    Generate(New Context(state, GetProductName(product), GetCategoryName(product), GetListPrice(product), unitsSoldgenerator))
                Next product
            Next region
            EndGenerate()
        End Sub
    End Class
End Namespace
