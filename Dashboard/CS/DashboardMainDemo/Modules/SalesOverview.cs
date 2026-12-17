using System;
using System.Collections.Generic;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWin;
using DevExpress.Utils;

namespace DashboardMainDemo.Modules {
    public partial class SalesOverview : DashboardTutorialControl {
        #region DashboardStates
        static Dictionary<string, DashboardState> CreateStates() {
            Dictionary<string, DashboardState> states = new Dictionary<string, DashboardState>();

            DashboardState westState = new DashboardState();
            westState.Items.Add(new DashboardItemState("gridSalesByState") {
                MasterFilterValues = new List<object[]>() {
                new object[]{ "Idaho" },
                new object[]{ "Arizona" },
                new object[]{ "Wyoming" },
                new object[]{ "Washington" },
                new object[]{ "California" },
                new object[]{ "Colorado" },
                new object[]{ "Montana" },
                new object[]{ "Nevada" },
                new object[]{ "New Mexico" },
                new object[]{ "Oregon" },
                new object[]{ "Utah" }
            }
            });
            states.Add("WEST", westState);

            DashboardState midWestState = new DashboardState();
            midWestState.Items.Add(new DashboardItemState("gridSalesByState") {
                MasterFilterValues = new List<object[]>() {
                new object[]{ "Illinois" },
                new object[]{ "Indiana" },
                new object[]{ "Michigan" },
                new object[]{ "Minnesota" },
                new object[]{ "Missouri" },
                new object[]{ "Ohio" },
                new object[]{ "South Dakota" },
                new object[]{ "Wisconsin" }
            }
            });
            states.Add("MIDWEST", midWestState);

            DashboardState southState = new DashboardState();
            southState.Items.Add(new DashboardItemState("gridSalesByState") {
                MasterFilterValues = new List<object[]>() {
                new object[]{ "Texas" },
                new object[]{ "Georgia" },
                new object[]{ "Virginia" },
                new object[]{ "North Carolina" },
                new object[]{ "South Carolina" },
                new object[]{ "Tennessee" },
                new object[]{ "Kentucky" },
                new object[]{ "Mississippi" },
                new object[]{ "Alabama" },
                new object[]{ "Florida" }
            }
            });
            states.Add("SOUTH", southState);

            DashboardState northEastState = new DashboardState();
            northEastState.Items.Add(new DashboardItemState("gridSalesByState") {
                MasterFilterValues = new List<object[]>() {
                new object[]{ "Maine" },
                new object[]{ "Connecticut" },
                new object[]{ "New Hampshire" },
                new object[]{ "Massachusetts" },
                new object[]{ "Rhode Island" },
                new object[]{ "New York" }
            }
            });
            states.Add("NORTHEAST", northEastState);
            return states;
        }
        #endregion

        Dictionary<string, DashboardState> _states;
        string _selectedState;

        // for VB
        Dictionary<string, DashboardState> States {
            get {
                if(_states == null)
                    _states = CreateStates();
                return _states;
            }
        }
        string SelectedState {
            get {
                if(String.IsNullOrEmpty(_selectedState))
                    _selectedState = "WEST";
                return _selectedState;
            }
            set {
                _selectedState = value;
            }
        }

        const string RegionImageKey = "Region";
        readonly SvgImageCollection regionImages = CreateRegionImages();

        static SvgImageCollection CreateRegionImages() {
            SvgImageCollection images = new SvgImageCollection();
            images.Add(RegionImageKey, "windemoicons/dashboardmaindemo/dashboardmaindemo_usa");
            return images;
        }

        public SalesOverview()
            : base() {
            InitializeComponent();
            components.Add(regionImages);
        }
        protected override void SubscribeDashboardEvents() {
            Viewer.SetInitialDashboardState += DashboardViewer_SetInitialDashboardState;
            Viewer.CustomizeDashboardTitle += DashboardViewer_CustomizeDashboardTitle;
        }
        void DashboardViewer_SetInitialDashboardState(object sender, SetInitialDashboardStateEventArgs e) {
            e.InitialState = States[SelectedState];
        }
        void DashboardViewer_CustomizeDashboardTitle(object sender, CustomizeDashboardTitleEventArgs e) {
            e.Text = string.Format("{0} - {1}", e.Text, SelectedState);

            DashboardToolbarItem statesButton = new DashboardToolbarItem("Select Region") {
                SvgImage = regionImages[RegionImageKey]
            };

            foreach(KeyValuePair<string, DashboardState> pair in States) {
                Action<DashboardToolbarItemClickEventArgs> clickAction = (args) => {
                    SelectedState = args.Item.Tag.ToString();
                    Viewer.SetDashboardState(States[SelectedState]);
                };
                statesButton.MenuItems.Add(new DashboardToolbarMenuItem(pair.Key == SelectedState, string.Format("{0} states", pair.Key), clickAction) { Tag = pair.Key });
            }
            e.Items.Insert(0, statesButton);
        }
    }
}
