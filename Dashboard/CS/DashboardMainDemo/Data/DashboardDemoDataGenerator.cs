namespace DashboardMainDemo {
    public static class DashboardDemoDataGenerator {
        static SalesOverviewDataGenerator _salesOverviewDataGenerator = null;
        static SalesDetailsDataGenerator _salesDetailsDataGenerator = null;
        static RevenueAnalysisDataGenerator _revenueAnalysisDataGenerator = null;
        static SalesPerformanceDataGenerator _salesPerformanceDataGenerator = null;
        static MonthlySalesDataGenerator _monthlySalesDataGenerator = null;

        static SalesOverviewDataGenerator SalesOverviewDataGenerator {
            get {
                if(_salesOverviewDataGenerator == null) {
                    _salesOverviewDataGenerator = new SalesOverviewDataGenerator(DataLoader.LoadSales());
                    _salesOverviewDataGenerator.Generate();
                }
                return _salesOverviewDataGenerator;
            }
        }
        static SalesDetailsDataGenerator SalesDetailsDataGenerator {
            get {
                if(_salesDetailsDataGenerator == null) {
                    _salesDetailsDataGenerator = new SalesDetailsDataGenerator(DataLoader.LoadSales());
                    _salesDetailsDataGenerator.Generate();
                }
                return _salesDetailsDataGenerator;
            }
        }
        static RevenueAnalysisDataGenerator RevenueAnalysisDataGenerator {
            get {
                if(_revenueAnalysisDataGenerator == null) {
                    _revenueAnalysisDataGenerator = new RevenueAnalysisDataGenerator(DataLoader.LoadSales());
                    _revenueAnalysisDataGenerator.Generate();
                }
                return _revenueAnalysisDataGenerator;
            }
        }
        static SalesPerformanceDataGenerator SalesPerformanceDataGenerator {
            get {
                if(_salesPerformanceDataGenerator == null) {
                    _salesPerformanceDataGenerator = new SalesPerformanceDataGenerator(DataLoader.LoadSales());
                    _salesPerformanceDataGenerator.Generate();
                }
                return _salesPerformanceDataGenerator;
            }
        }

        static MonthlySalesDataGenerator MonthlySalesDataGenerator {
            get {
                if(_monthlySalesDataGenerator == null) {
                    _monthlySalesDataGenerator = new MonthlySalesDataGenerator(DataLoader.LoadSales());
                    _monthlySalesDataGenerator.Generate();
                }
                return _monthlySalesDataGenerator;
            }
        }

        public static object GetData(string dataSourceName) {
            switch(dataSourceName) {
                case "dsSales":
                    return SalesOverviewDataGenerator.Data;
                case "dsSalesDetails":
                    return SalesDetailsDataGenerator.Data;
                case "dsRevenue":
                    return RevenueAnalysisDataGenerator.Data;
                case "dsMonthlySales":
                    return SalesPerformanceDataGenerator.MonthlySales;
                case "dsTotalSales":
                    return SalesPerformanceDataGenerator.TotalSales;
                case "dsKeyMetrics":
                    return SalesPerformanceDataGenerator.KeyMetrics;
                case "dsCountries":
                    return EnergyStaticticsDataHelper.Generate(DataLoader.LoadEuroEnergyStatistics());
                case "dsWindowCalulationsMonthlySales":
                    return MonthlySalesDataGenerator.DailySales;
                case "dsDepartments":
                    return new HumanResourcesData(DataLoader.LoadEmployees()).DepartmentData;
                case "dsEmployees":
                    return new HumanResourcesData(DataLoader.LoadEmployees()).EmployeeData;
                case "dsStatistics":
                    return RevenueByIndustryDataHelper.Generate(DataLoader.LoadRevenueByIndustry());
                case "dsConsumptionTotal":
                    return EnergyConsumptionDataHelper.GenerateTotal(DataLoader.LoadEnergyConsumptionTotal());
                case "dsConsumptionBySector":
                    return EnergyConsumptionDataHelper.GenerateBySector(DataLoader.LoadEnergyConsumptionBySector());
                case "siteVisitosDataSource":
                    return new WebsiteStatisticsDataGenerator().WebsiteStatistics;
                case "dsCustomerSupport":
                    return new CustomerSupportData(DataLoader.LoadCustomerSupport(), DataLoader.LoadEmployees()).CustomerSupport;
                case "dsContinent":
                    return CustomItemModulesData.GetContinentData();
                case "dsExport":
                    return CustomItemModulesData.GetExportData();
                default:
                    return null;
            }
        }
    }
}
