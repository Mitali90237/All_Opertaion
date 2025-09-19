<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Loginaspx.aspx.cs" Inherits="All_Opertaion.Loginaspx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <table>
                    <tr>
                        <td></td>
                        <td> Login page </td>
                        <td></td>
                    </tr>
                    <tr> 
                        <td>Username:</td>
                        <td>
                            <asp:TextBox ID="txtnum" runat="server"></asp:TextBox> </td>
                    </tr>
                    <tr> 
                        <td>Password:</td>
                        <td>
                            <asp:TextBox ID="txtpwd" runat="server"></asp:TextBox> </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" /> </td>
                    </tr>

                </table>
            </center>
           
        </div>
    </form>
</body>
</html>
