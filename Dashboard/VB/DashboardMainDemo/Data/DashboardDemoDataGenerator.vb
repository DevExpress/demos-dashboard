Namespace DashboardMainDemo

    Public Module DashboardDemoDataGenerator

        Private _salesOverviewDataGenerator As SalesOverviewDataGenerator = Nothing

        Private _salesDetailsDataGenerator As SalesDetailsDataGenerator = Nothing

        Private _revenueAnalysisDataGenerator As RevenueAnalysisDataGenerator = Nothing

        Private _salesPerformanceDataGenerator As SalesPerformanceDataGenerator = Nothing

        Private _monthlySalesDataGenerator As MonthlySalesDataGenerator = Nothing

        Private ReadOnly Property SalesOverviewDataGenerator As SalesOverviewDataGenerator
            Get
                If _salesOverviewDataGenerator Is Nothing Then
                    _salesOverviewDataGenerator = New SalesOverviewDataGenerator(DataLoader.LoadSales())
                    Call _salesOverviewDataGenerator.Generate()
                End If

                Return _salesOverviewDataGenerator
            End Get
        End Property

        Private ReadOnly Property SalesDetailsDataGenerator As SalesDetailsDataGenerator
            Get
                If _salesDetailsDataGenerator Is Nothing Then
                    _salesDetailsDataGenerator = New SalesDetailsDataGenerator(DataLoader.LoadSales())
                    Call _salesDetailsDataGenerator.Generate()
                End If

                Return _salesDetailsDataGenerator
            End Get
        End Property

        Private ReadOnly Property RevenueAnalysisDataGenerator As RevenueAnalysisDataGenerator
            Get
                If _revenueAnalysisDataGenerator Is Nothing Then
                    _revenueAnalysisDataGenerator = New RevenueAnalysisDataGenerator(DataLoader.LoadSales())
                    Call _revenueAnalysisDataGenerator.Generate()
                End If

                Return _revenueAnalysisDataGenerator
            End Get
        End Property

        Private ReadOnly Property SalesPerformanceDataGenerator As SalesPerformanceDataGenerator
            Get
                If _salesPerformanceDataGenerator Is Nothing Then
                    _salesPerformanceDataGenerator = New SalesPerformanceDataGenerator(DataLoader.LoadSales())
                    Call _salesPerformanceDataGenerator.Generate()
                End If

                Return _salesPerformanceDataGenerator
            End Get
        End Property

        Private ReadOnly Property MonthlySalesDataGenerator As MonthlySalesDataGenerator
            Get
                If _monthlySalesDataGenerator Is Nothing Then
                    _monthlySalesDataGenerator = New MonthlySalesDataGenerator(DataLoader.LoadSales())
                    Call _monthlySalesDataGenerator.Generate()
                End If

                Return _monthlySalesDataGenerator
            End Get
        End Property

        Public Function GetData(ByVal dataSourceName As String) As Object
            Select Case dataSourceName
                Case "dsSales"
                    Return SalesOverviewDataGenerator.Data
                Case "dsSalesDetails"
                    Return SalesDetailsDataGenerator.Data
                Case "dsRevenue"
                    Return RevenueAnalysisDataGenerator.Data
                Case "dsMonthlySales"
                    Return SalesPerformanceDataGenerator.MonthlySales
                Case "dsTotalSales"
                    Return SalesPerformanceDataGenerator.TotalSales
                Case "dsKeyMetrics"
                    Return SalesPerformanceDataGenerator.KeyMetrics
                Case "dsCountries"
                    Return EnergyStaticticsDataHelper.Generate(DataLoader.LoadEuroEnergyStatistics())
                Case "dsWindowCalulationsMonthlySales"
                    Return MonthlySalesDataGenerator.DailySales
                Case "dsDepartments"
                    Return New HumanResourcesData(DataLoader.LoadEmployees()).DepartmentData
                Case "dsEmployees"
                    Return New HumanResourcesData(DataLoader.LoadEmployees()).EmployeeData
                Case "dsStatistics"
                    Return RevenueByIndustryDataHelper.Generate(DataLoader.LoadRevenueByIndustry())
                Case "dsConsumptionTotal"
                    Return EnergyConsumptionDataHelper.GenerateTotal(DataLoader.LoadEnergyConsumptionTotal())
                Case "dsConsumptionBySector"
                    Return EnergyConsumptionDataHelper.GenerateBySector(DataLoader.LoadEnergyConsumptionBySector())
                Case "siteVisitosDataSource"
                    Return New WebsiteStatisticsDataGenerator().WebsiteStatistics
                Case "dsCustomerSupport"
                    Return New CustomerSupportData(DataLoader.LoadCustomerSupport(), DataLoader.LoadEmployees()).CustomerSupport
                Case "dsContinent"
                    Return CustomItemModulesData.GetContinentData()
                Case "dsExport"
                    Return CustomItemModulesData.GetExportData()
                Case Else
                    Return Nothing
            End Select
        End Function
    End Module
End Namespace
