<%@ Page Language="C#" AutoEventWireup="true" Inherits="ASPxDashboardDemo.MobileDashboard" MasterPageFile="~/Layout.master" Codebehind="MobileDashboard.aspx.cs" %>
<%@ Register Assembly="DevExpress.Dashboard.v26.2.Web.WebForms, Version=26.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.DashboardWeb" TagPrefix="dx" %>
<asp:Content ContentPlaceHolderID="LayoutContentPlaceHolder" runat="server">
     <script>
        function getDashboardControl() {
            return ASPxDashboard.getDashboardControl();
        }
    </script>
    <div class="demo-content" style="top: 0;">
        <form id="form1" runat="server" style="height: 100%;">
            <dx:ASPxDashboard ID="ASPxWebDashboard1" runat="server"
                ClientInstanceName="ASPxDashboard"
                Height="100%"
                WorkingMode="ViewerOnly"
                IncludeDashboardIdToUrl="True"
                IncludeDashboardStateToUrl="True"
                OnDashboardLoading="OnDashboardLoading"
                OnDataLoading="OnDataLoading"
                OnCustomExport="OnCustomExport"
                >
                <ClientSideEvents BeforeRender="function (s) { onBeforeRender(s.getDashboardControl()); }" />
            </dx:ASPxDashboard>
        </form>
    </div>
    <script>
        if(window.parent !== window && !DevExpress.devices.current().phone) {
            DevExpress.devices.current("genericPhone");
        }
    </script>
    <!--         Custom Properties    -->    
    <script src="Content/chart-line-options-extension.js?v=2013"></script>
    <!--         Custom Item Extensions          -->
    <script src="Content/d3-funnel/d3.min.js?v=7"></script>
    <script src="Content/d3-funnel/d3-funnel.min.js?v=2"></script>
    <script src="Content/d3-funnel/funnel-d3-item.js?v=1"></script>
    <script src="Content/ol.js?v=1"></script>
    <script src="Content/online-map-item.js?v=1"></script>
    <script src="Content/webpage-item.js?v=1"></script>
    <!--         Custom API                      -->
    <script src="Content/save-as-extension.js?v=1"></script>
    <!--                                          -->
</asp:Content>
