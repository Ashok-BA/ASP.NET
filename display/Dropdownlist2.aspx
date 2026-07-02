<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dropdownlist2.aspx.cs" Inherits="display.Dropdownlist2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DropDownList ID="ddlcountry" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlcountry_SelectedIndexChanged"></asp:DropDownList>
            <asp:DropDownList ID="ddlstates" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlstates_SelectedIndexChanged"></asp:DropDownList>
            <asp:DropDownList ID="ddlcities" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlcities_SelectedIndexChanged"></asp:DropDownList>
        </div>
    </form>
</body>
</html>
