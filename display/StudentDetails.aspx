<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentDetails.aspx.cs" Inherits="display.StudentDetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblsid" Text="Student ID:" runat="server"></asp:Label>
            <asp:TextBox ID="txtsid" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblsname" Text="Student Name:" runat="server"></asp:Label>
            <asp:TextBox ID="txtsname" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblsage" Text="Student Age:" runat="server"></asp:Label>
            <asp:TextBox ID="txtage" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblscollege" Text="Student College:" runat="server"></asp:Label>
            <asp:TextBox ID="txtcollege" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblsemail" Text="Student E-Mail:" runat="server"></asp:Label>
            <asp:TextBox ID="txtemail" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblsphonenumber" Text="Student Mobile Number:" runat="server"></asp:Label>
            <asp:TextBox ID="txtphno" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button ID="btnsubmit" Text="Submit Details" runat="server" OnClick="btnsubmit_Click" />
            <br /><br /><br />
            <asp:Label ID="lblid" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblname" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblage" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblcollege" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblemail" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblphonenumber" runat="server"></asp:Label>
            <br />


            
        </div>
    </form>
</body>
</html>
