Imports System
Imports System.Data
Imports System.Collections.Generic
Imports DevExpress.Data.Utils
Imports System.Linq

Namespace DashboardMainDemo
    Public Class HumanResourcesData
        Public Class HistoryItem
            Private retDate As Date?
            Private hirDate As Date?

            Public Property HiredDate As Date?
                Get
                    Return hirDate
                End Get
                Set(value As Date?)
                    hirDate = value
                End Set
            End Property
            Public Property RetiredDate As Date?
                Get
                    Return retDate
                End Get
                Set(value As Date?)
                    retDate = value
                End Set
            End Property

            Public Function IsEmployeed(dt As Date) As Boolean
                Return (Not HiredDate.HasValue OrElse HiredDate.Value <= dt) AndAlso (Not RetiredDate.HasValue OrElse RetiredDate.Value >= dt)
            End Function
            Public Function IsRetired(dt As Date) As Boolean
                Return RetiredDate.HasValue AndAlso RetiredDate.Value = dt
            End Function
        End Class

        Const FullYears As Integer = 9

        Private Shared Function GetEmployeeFullName(employee As DataRow) As String
            Return employee.Field(Of String)("FullName")
        End Function
        Private Shared Function GetEmployeeDepartmentID(employee As DataRow) As Integer
            Return employee.Field(Of Integer)("DepartmentID")
        End Function
        Private Shared Function GetDepartmentName(department As DataRow) As String
            Return department.Field(Of String)("DepartmentName")
        End Function
        Private Shared Function GetDepartmentBaseSalary(department As DataRow) As Decimal
            Return department.Field(Of Decimal)("BaseSalary")
        End Function

        Private ReadOnly employeesTable As DataTable
        Private ReadOnly departmentsTable As DataTable
        Private ReadOnly startDate As Date
        Private ReadOnly endDate As Date
        Private ReadOnly employeesHistory As Dictionary(Of String, HistoryItem) = New Dictionary(Of String, HistoryItem)()
        Private ReadOnly rand As NonCryptographicRandom = NonCryptographicRandom.Default
        Private ReadOnly deptData As Dictionary(Of DepartmentDataKey, DepartmentData) = New Dictionary(Of DepartmentDataKey, DepartmentData)()
        Private ReadOnly empData As List(Of EmployeeData) = New List(Of EmployeeData)()

        Private ReadOnly Property Employees As DataRowCollection
            Get
                Return employeesTable.Rows
            End Get
        End Property
        Public ReadOnly Property DepartmentData As IEnumerable(Of DepartmentData)
            Get
                Return deptData.Values
            End Get
        End Property
        Public ReadOnly Property EmployeeData As IEnumerable(Of EmployeeData)
            Get
                Return empData
            End Get
        End Property

        Public Sub New(dataSet As DataSet)
            employeesTable = dataSet.Tables("Employees")
            departmentsTable = dataSet.Tables("Departments")
            endDate = New Date(Date.Today.Year, Date.Today.Month, 1)
            endDate = endDate.AddMonths(-1)
            startDate = New Date(endDate.Year - FullYears, 1, 1)
            CreateImployeesHistory()
            Dim dt = startDate
            While dt <= endDate
                For Each employee As DataRow In Employees
                    Dim fullName = GetEmployeeFullName(employee)
                    Dim historyItem = employeesHistory(fullName)
                    If historyItem.IsEmployeed(dt) Then
                        Dim departmentID = GetEmployeeDepartmentID(employee)
                        Dim department = GetDepartmentByDepartmentID(departmentID)
                        Dim departmentName = GetDepartmentName(department)
                        Dim departmentDataKey As DepartmentDataKey = New DepartmentDataKey(dt, departmentName)
                        Dim departmentDataValue As DepartmentData = Nothing
                        If Not deptData.TryGetValue(departmentDataKey, departmentDataValue) Then
                            departmentDataValue = New DepartmentData With {
                                .CurrentDate = dt,
                                .Department = departmentName
                            }
                            deptData.Add(departmentDataKey, departmentDataValue)
                        End If
                        departmentDataValue.HeadCount += 1
                        If historyItem.IsRetired(dt) Then departmentDataValue.RetiredCount += 1

                        Dim baseSalary = GetDepartmentBaseSalary(department)
                        Dim salary = baseSalary + CDec(Random(rand, CDbl(baseSalary) / rand.Next(1, 5)))
                        Dim bonus As Decimal = Random(rand, salary, True)
                        Dim overtime As Decimal = Random(rand, CDbl(salary) / rand.Next(1, 5), True)

                        Dim vacationDays = 0
                        If rand.NextDouble() > 0.5 Then vacationDays = rand.Next(0, 10)
                        Dim sickLeaveDays = 0
                        If rand.NextDouble() > 0.5 Then sickLeaveDays = rand.Next(0, 5)

                        empData.Add(New EmployeeData With {
                            .CurrentDate = dt,
                            .Department = departmentName,
                            .Employee = fullName,
                            .Salary = salary,
                            .Bonus = bonus,
                            .Overtime = overtime,
                            .VacationDays = vacationDays,
                            .SickLeaveDays = sickLeaveDays
                        })
                    End If
                Next
                dt = dt.AddMonths(1)
            End While
            For Each data As DepartmentData In deptData.Values
                data.StaffTurnrover = If(data.HeadCount > 0, data.RetiredCount / data.HeadCount, 0)
                data.StaffTurnroverCritical = 0.01
            Next
        End Sub
        Private Sub CreateImployeesHistory()
            Dim totalMonths = FullYears * 12 + endDate.Month
            For Each employee As DataRow In Employees
                Dim hiredDate As Date? = Nothing
                Dim hiredMonth = 0
                If rand.NextDouble() > 0.2 Then
                    hiredMonth = CInt(Math.Round(Random(rand, totalMonths, True)))
                    hiredDate = startDate.AddMonths(hiredMonth)
                End If
                Dim retiredDate As Date? = Nothing
                If rand.NextDouble() > 0.3 Then
                    Dim retiredMonth As Integer = Math.Round(Random(rand, totalMonths, True))
                    If retiredMonth > hiredMonth Then retiredDate = startDate.AddMonths(retiredMonth)
                End If
                employeesHistory.Add(GetEmployeeFullName(employee), New HistoryItem With {
                    .HiredDate = hiredDate,
                    .RetiredDate = retiredDate
                })
            Next
        End Sub
        Private Function GetDepartmentByDepartmentID(departmentID As Integer) As DataRow
            Return departmentsTable.AsEnumerable().FirstOrDefault(Function(row) row.Field(Of Integer)("DepartmentID") = departmentID)
        End Function
    End Class

    Public Class DepartmentData
        Private staffTurnCritical As Double
        Private staffTurn As Double
        Private retCount As Integer
        Private hCount As Integer
        Private dept As String
        Private curtDate As Date

        Public Property CurrentDate As Date
            Get
                Return curtDate
            End Get
            Set(value As Date)
                curtDate = value
            End Set
        End Property
        Public Property Department As String
            Get
                Return dept
            End Get
            Set(value As String)
                dept = value
            End Set
        End Property
        Public Property HeadCount As Integer
            Get
                Return hCount
            End Get
            Set(value As Integer)
                hCount = value
            End Set
        End Property
        Public Property RetiredCount As Integer
            Get
                Return retCount
            End Get
            Set(value As Integer)
                retCount = value
            End Set
        End Property
        Public Property StaffTurnrover As Double
            Get
                Return staffTurn
            End Get
            Set(value As Double)
                staffTurn = value
            End Set
        End Property
        Public Property StaffTurnroverCritical As Double
            Get
                Return staffTurnCritical
            End Get
            Set(value As Double)
                staffTurnCritical = value
            End Set
        End Property
    End Class

    Public Class DepartmentDataKey
        Private ReadOnly dt As Date
        Private ReadOnly dept As String

        Public Sub New(dt As Date, dept As String)
            Me.dt = dt
            Me.dept = dept
        End Sub
        Public Overrides Function Equals(obj As Object) As Boolean
            Dim key = CType(obj, DepartmentDataKey)
            Return key.dt = dt AndAlso Equals(key.dept, dept)
        End Function
        Public Overrides Function GetHashCode() As Integer
            Return dt.GetHashCode() Xor dept.GetHashCode()
        End Function
    End Class

    Public Class EmployeeData
        Private sickLDays As Integer
        Private overt As Decimal
        Private vacDays As Integer
        Private bon As Decimal
        Private sal As Decimal
        Private emp As String
        Private dept As String
        Private curtDate As Date

        Public Property CurrentDate As Date
            Get
                Return curtDate
            End Get
            Set(value As Date)
                curtDate = value
            End Set
        End Property
        Public Property Department As String
            Get
                Return dept
            End Get
            Set(value As String)
                dept = value
            End Set
        End Property
        Public Property Employee As String
            Get
                Return emp
            End Get
            Set(value As String)
                emp = value
            End Set
        End Property
        Public Property Salary As Decimal
            Get
                Return sal
            End Get
            Set(value As Decimal)
                sal = value
            End Set
        End Property
        Public Property Bonus As Decimal
            Get
                Return bon
            End Get
            Set(value As Decimal)
                bon = value
            End Set
        End Property
        Public Property Overtime As Decimal
            Get
                Return overt
            End Get
            Set(value As Decimal)
                overt = value
            End Set
        End Property
        Public Property VacationDays As Integer
            Get
                Return vacDays
            End Get
            Set(value As Integer)
                vacDays = value
            End Set
        End Property
        Public Property SickLeaveDays As Integer
            Get
                Return sickLDays
            End Get
            Set(value As Integer)
                sickLDays = value
            End Set
        End Property
    End Class
End Namespace
