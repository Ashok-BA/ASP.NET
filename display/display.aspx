<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="display.aspx.cs" Inherits="display.display" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:label ID="lbldisplay" Text="Display" runat="server"></asp:label>
            <asp:TextBox ID="txtdisplay" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtname1" runat="server" AutoPostBack="True" OnTextChanged="txtname1_TextChanged"></asp:TextBox>
            <input type="text" id="txtname2" runat="server"/>
            <asp:Button ID="btnsubmit" Text="submit" runat="server" OnClick="btnsubmit_Click" />
        </div>
    </form>
</body>
</html>
