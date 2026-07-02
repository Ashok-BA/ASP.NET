<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EmployeeDetails.aspx.cs" Inherits="display.EmployeeDetails" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="EmployeeDetails.css" />
</head>
    
<body style="background-color:antiquewhite">
    <form id="form1" runat="server">
        <div align="center" style="background-color:aquamarine; color:blue;height:fit-content;width:fit-content; align-content:center">
            <h1 style="background-color:aqua; color:brown">EMPLOYEE DETAILS</h1>
            <asp:Label ID="lbleid" Text="Employee ID:" runat="server" ></asp:Label>
            <asp:TextBox ID="txtid" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblename" Text="Employee Name:" runat="server" ></asp:Label>
            <asp:TextBox ID="txtname" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="Gender" runat="server" Text="Gender:"></asp:Label>
            <asp:RadioButton ID="rbtmale" Checked="false" Text="Male" GroupName="Gender" runat="server" OnCheckedChanged="rbtmale_CheckedChanged" AutoPostBack="True" />
            <asp:RadioButton ID="rbtfemale" Text="Female" GroupName="Gender" runat="server" AutoPostBack="True" OnCheckedChanged="rbtfemale_CheckedChanged" />
            <br /><br />
            <asp:Label ID="lbleemail" Text="Employee E-Mail ID:" runat="server" ></asp:Label>
            <asp:TextBox ID="txtemai" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblephno" Text="Employee Mobile number:" runat="server" ></asp:Label>
            <asp:TextBox ID="txtphno" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lblecountry" Text="Employee Address:" runat="server"></asp:Label>
            <asp:RadioButton ID="rbtindia" Text="India" GroupName="lblecountry"  runat="server" OnCheckedChanged="rbtindia_CheckedChanged" AutoPostBack="True" />
            <asp:RadioButton ID="rbtaustralia" Text="Australia" GroupName="lblecountry" runat="server" AutoPostBack="True" OnCheckedChanged="rbtaustralia_CheckedChanged" />
            <asp:RadioButton ID="rbtnewzealand" Text="New Zewland" GroupName="lblecountry" runat="server" AutoPostBack="True" OnCheckedChanged="rbtnewzealand_CheckedChanged" />
            <br /><br />
            <asp:Label ID="lbledepartment" Text="Employee Department:" runat="server" ></asp:Label>
            <asp:TextBox ID="txtdepartment" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Label ID="lbledesignation" Text="Employee Designation:" runat="server" ></asp:Label>
            <asp:TextBox ID="txtdesignation" runat="server"></asp:TextBox>
            <br /><br />
            
            <asp:Label ID="lblesalary" Text="Employee Salary:" runat="server" ></asp:Label>
            <asp:TextBox ID="txtsalary" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button ID="btnsubmit" Text="Submit details" runat="server" OnClick="btnsubmit_Click" />
            <br /><br /><br />
            <table style="background-color:chocolate">
                <asp:Label ID="lblid" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lblname" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lblradiobutton" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lblmail" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lblphno" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lbleecountry" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lbldepartment" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lbldesignation" runat="server"></asp:Label>
                <br />
                <asp:Label ID="lblsalary" runat="server"></asp:Label>
                <br />
            </table>
        </div>
    </form>
</body>
</html>
