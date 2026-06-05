<%@ Page Title="" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind = "Default.aspx.cs" Inherits="_Default" %>
<asp:Content ID="TitleText" ContentPlaceHolderID="TitleTextPlaceHolder" Runat="Server">
DevExpress ASP.NET Control - Touch Demo - Mobile browsers support
</asp:Content>
<asp:Content ID="Header2Text" ContentPlaceHolderID="Header2TextPlaceHolder" Runat="Server">
   Dashboards, Your Way.
</asp:Content>
<asp:Content ID="Header3Text" ContentPlaceHolderID="Header3TextPlaceHolder" Runat="Server">
    FROM DESKTOPS AND BROWSERS TO TABLETS
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="ContentPlaceHolder" Runat="Server">
    <div id="tabletViewer" class="horizontal">
        <iframe name="tbIframe" id="tbIframe" scrolling="no" frameborder="0" src='<%= DemoUrl %>'></iframe>
        <div class="QRCode">
            <a href='<%= DemoUrl %>' target="_blank"><img src='<%= Page.ResolveClientUrl("~/Content/QRCode.png") %>' alt="QRCode" /></a>
            <div>View on a Tablet</div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Links" ContentPlaceHolderID="LinksPlaceHolder" Runat="Server">
    <a class="L1" href="https://go.devexpress.com/DevExpressDownload_UniversalTrial.aspx">
        <span class="Head">DOWNLOAD THE FREE TRIAL</span>
        <span class="Body">The DevExpress Universal Trial includes 30 days of free technical support. The DevExpress team is here to help you hit the ground running so you can master our award-winning product in the shortest possible time.</span>
    </a>
    <a class="L2" href="https://www.youtube.com/watch?v=1xdrxzSZhM4">
        <span class="Head">WATCH THE VIDEO</span>
        <span class="Body">See how you can quickly create professional dashboards that target multiple devices and web browsers quickly, without hassles.</span>
    </a>
    <a class="L3">
        <span class="Head">BUILD YOUR OWN</span>
        <span class="Body">Reproduce the capabilities in this demo and create dashboards that address the needs of your customers.</span>
    </a>
</asp:Content>
