<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="checkBox.aspx.cs" Inherits="display.checkBox" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="checkbox.css" />"
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table align="center" style="background-color:brown; color:cadetblue;" >
                <tr>
                    <td>
                        <asp:Label ID="lblcourse" Text="Courses:" runat="server"></asp:Label>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkc" Text="C" runat="server" />
                        
                        <asp:CheckBox ID="chkcpp" Text="CPP" runat="server" />
                       
                        <asp:CheckBox ID="chkjava" Text="JAVA" runat="server" />
                        
                        <asp:CheckBox ID="chkdotnet" Text="Dot Net" runat="server" />
                        

                    </td>
                    <tr>
                        <td style="background-color:green; color:palevioletred;">
                            <asp:Button ID="btnsubmit" Text="SUBMIT" runat="server" OnClick="btnsubmit_Click" />
                        </td>
                        <td>
                            <asp:Label ID="lblcourses" runat="server" Text=""></asp:Label>
                            <asp:TextBox ID="txtresult" runat="server" Height="46px" Width="327px"></asp:TextBox>
                        </td>
                    </tr>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
