<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DropDownList.aspx.cs" Inherits="display.DropDownList" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                <tr>
                    <td>
                        <asp:DropDownList ID="ddlstates" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlstates_SelectedIndexChanged">
                        <asp:ListItem Text="Select a State" Value="" ></asp:ListItem>
                        <asp:ListItem Text="Andhra Pradesh" Value="AndhraPradesh"></asp:ListItem>
                        <asp:ListItem Text="Arunchal Pradesh" Value="ArunachalPradesh"></asp:ListItem>
                        <asp:ListItem Text="Assam" Value="Assam"></asp:ListItem>
                        <asp:ListItem Text="Bihar" Value="Bihar"></asp:ListItem>
                        <asp:ListItem Text="Chattisgarh" Value="Chattisgrah"></asp:ListItem>
                        </asp:DropDownList>
                        
                        <asp:Label ID="lblselectedstate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
