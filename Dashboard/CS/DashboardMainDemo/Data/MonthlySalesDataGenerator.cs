using System;
using System.Collections.Generic;
using System.Data;
using DevExpress.Data.Utils;

namespace DashboardMainDemo {
    public class MonthlySalesItem {
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public DateTime ShippedDate { get; set; }
        public decimal ProductSales { get; set; }
    }

    class MonthlyUnitSoldRandomGenerator : UnitsSoldRandomGenerator {
        public MonthlyUnitSoldRandomGenerator(NonCryptographicRandom rand, int startUnitsSold) : base(rand, startUnitsSold) { MinUnitsSold = 0; }
        protected override double GetUnitsSoldDeviation() {
            return base.UnitsSold;
        }
    }

    public class MonthlySalesDataGenerator : SalesDataGenerator {

        readonly List<MonthlySalesItem> _dailySales = new List<MonthlySalesItem>();
        public MonthlySalesDataGenerator(DataSet ds) : base(ds) { }
        public IEnumerable<MonthlySalesItem> DailySales { get { return _dailySales; } }
        protected override UnitsSoldRandomGenerator CreateUnitsSoldGenerator(double regionWeight, ProductClass productClass) {
            return new MonthlyUnitSoldRandomGenerator(Random, (int)Math.Ceiling(productClass.SaleProbability * regionWeight));
        }
        protected override void Generate(Context context) {
            DateTime startDate = new DateTime(DateTime.Today.Year - 3, DateTime.Today.Month, 1);
            for(int i = 0; i < 24; i++) {
                context.UnitsSoldGenerator.Next();
                _dailySales.Add(new MonthlySalesItem() {
                    ProductName = context.ProductName,
                    CategoryName = context.CategoryName,
                    ShippedDate = startDate.AddMonths(i),
                    ProductSales = context.UnitsSoldGenerator.UnitsSold * context.ListPrice
                });
            }
        }
    }
}
