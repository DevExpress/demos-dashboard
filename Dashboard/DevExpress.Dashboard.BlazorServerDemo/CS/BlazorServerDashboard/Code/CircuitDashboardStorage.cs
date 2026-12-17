using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
using DevExpress.Utils;
using Microsoft.AspNetCore.Components;

namespace DashboardMainDemo {
    public class CircuitDashboardStorage : DashboardStorageBase {
        readonly ConcurrentDictionary<string, string> storage;
        readonly string productImagesBaseUri;

        public CircuitDashboardStorage(NavigationManager navigation) {
            storage = new ConcurrentDictionary<string, string>(Initialize());

            var appBasePath = new Uri(navigation.BaseUri).AbsolutePath.TrimEnd('/');

            productImagesBaseUri = $"{appBasePath}/Content/ProductDetailsImages/";
        }

        protected override IEnumerable<string> GetAvailableDashboardsID() {
            return storage.Keys;
        }

        protected override XDocument LoadDashboard(string dashboardID) {
            XDocument document = SafeXml.CreateXDocument(storage[dashboardID]);
            if(dashboardID != "ProductDetails")
                return document;

            using(var dashboard = new Dashboard()) {
                dashboard.LoadFromXDocument(document);

                if(dashboard.Items["primaryImage"] is BoundImageDashboardItem primaryImage)
                    primaryImage.UriPattern = productImagesBaseUri + "{0}.jpg";

                if(dashboard.Items["secondaryImage"] is BoundImageDashboardItem secondaryImage)
                    secondaryImage.UriPattern = productImagesBaseUri + "{0} Secondary.jpg";

                return dashboard.SaveToXDocument();
            }
        }

        protected override void SaveDashboard(string dashboardID, XDocument dashboard, bool createNew) {
            string xml = dashboard.ToString();

            if(createNew)
                storage.TryAdd(dashboardID, xml);
            else if(storage.ContainsKey(dashboardID))
                storage[dashboardID] = xml;
        }

        private Dictionary<string, string> Initialize() {
            Dictionary<string, string> storage = new Dictionary<string, string>();

            InitializeCore("SalesOverview", storage);
            InitializeCore("CustomerSupport", storage);
            InitializeCore("SalesPerformance", storage);
            InitializeCore("SalesDetails", storage);
            InitializeCore("Financial", storage);
            InitializeCore("EnergyStatistics", storage);
            InitializeCore("HumanResources", storage);
            InitializeCore("ChampionsLeagueStatistics", storage);
            InitializeCore("RevenueAnalysis", storage);
            InitializeCore("RevenueByIndustry", storage);
            InitializeCore("EnergyConsumption", storage);
            InitializeCore("WebsiteStatistics", storage);
            InitializeCore("EUTradeOverview", storage);
            InitializeCore("YTDPerformance", storage);
            InitializeCore("DateFilter", storage);
            InitializeCore("DataFederation", storage);
            InitializeCore("ProductDetails", storage);
            InitializeCore("CustomItemExtensions", storage);

            return storage;
        }

        private void InitializeCore(string dashboardID, Dictionary<string, string> storage) {
            string dataDirectoryPath = (string)AppDomain.CurrentDomain.GetData("DataDirectory");
            string filePath = Path.Combine(dataDirectoryPath, "Dashboards", $"{dashboardID}.xml");

            if(!storage.ContainsKey(dashboardID) && File.Exists(filePath)) {
                using(StreamReader reader = new StreamReader(filePath)) {
                    storage.Add(dashboardID, reader.ReadToEnd());
                }
            }
        }
    }
}
