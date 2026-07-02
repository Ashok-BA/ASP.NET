<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dropdownlist3.aspx.cs" Inherits="display.Dropdownlist3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DropDownList ID="ddldate" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddldate_SelectedIndexChanged"></asp:DropDownList>
            <asp:DropDownList ID="ddlmonth" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlmonth_SelectedIndexChanged"></asp:DropDownList>
            <asp:DropDownList ID="ddlyear" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlyear_SelectedIndexChanged"></asp:DropDownList>

        </div>
    </form>
</body>
</html>
