<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="name&age.aspx.cs" Inherits="display.name_age" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblname" Text="Name:" runat="server"></asp:Label>
            <asp:TextBox ID="txtname" runat="server"></asp:TextBox><br /><br />
            <asp:Label ID="lblage" Text="Age:" runat="server"></asp:Label>
            <asp:TextBox ID="txtage" runat="server" AutoPostBack="True" OnTextChanged="txtage_TextChanged"></asp:TextBox><br /><br />
            <asp:Button ID="btnsubmit" Text="DISPLAY" runat="server" OnClick="btnsubmit_Click" />
        </div>
    </form>
</body>
</html>
