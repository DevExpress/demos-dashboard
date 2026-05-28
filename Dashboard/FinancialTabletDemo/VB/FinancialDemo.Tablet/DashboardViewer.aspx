<%@ Page Language="VB" AutoEventWireup="true" CodeBehind="DashboardViewer.aspx.vb" Inherits="DashboardViewer" %>
<%@ Register Assembly="DevExpress.Dashboard.v26.1.Web.WebForms, Version=26.1.2.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.DashboardWeb" TagPrefix="dx" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Web Dashboard - Dashboard Financial Demo | DevExpress</title>
    <link rel="icon" type="image/png" href="Content/favicon.ico" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
</head>
<body>
    <form id="form1" runat="server">
    <span  id = "Content" runat="server"  style="position: absolute;
        left: 0;
        top: 0;
        bottom: 0;
        right: 0;">            
    <dx:ASPxDashboard ID="ASPxDashboard1" runat="server" 
        WorkingMode="ViewerOnly"
        ColorScheme ="dark.compact"
        Width="100%"
        Height="100%">
    </dx:ASPxDashboard>
    </span>
    </form>
</body>
</html>
