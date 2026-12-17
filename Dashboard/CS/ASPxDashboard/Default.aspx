<%@ Page MasterPageFile="~/DemoLayout.master" Language="C#" AutoEventWireup="true" Inherits="ASPxDashboardDemo._Default" Codebehind="Default.aspx.cs" %>
<%@ Register Assembly="DevExpress.Dashboard.v26.2.Web.WebForms, Version=26.2.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.DashboardWeb" TagPrefix="dx" %>
<asp:Content ContentPlaceHolderID="DemoLayoutContentPlaceHolder" runat="server">
    <script>
        function getDashboardControl() {
            return ASPxDashboard.getDashboardControl();
        }
    </script>
    <dx:ASPxDashboard ID="ASPxWebDashboard1" runat="server"
        ClientInstanceName="ASPxDashboard"
        Height="100%"
        WorkingMode="Viewer"
        IncludeDashboardIdToUrl="True"
        IncludeDashboardStateToUrl="True"
        AllowInspectAggregatedData = "True"
        AllowInspectRawData ="True"
        OnDashboardLoading="OnDashboardLoading"
        OnDataLoading="OnDataLoading"
        EnableTextBoxItemEditor="true"
        AllowCreateNewJsonConnection="true"
        OnCustomExport="OnCustomExport"
        >
        <ClientSideEvents BeforeRender="function (s) { onBeforeRender(s.getDashboardControl()); }" />
    </dx:ASPxDashboard>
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
    <script src="Content/save-as-extension.js?v=2"></script>
    <!--                                          -->
</asp:Content>
