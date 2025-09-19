<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddCompany.aspx.cs" Inherits="All_Opertaion.AddCompany" %>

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
                        <td>  </td>
                        <td> Add Company </td>
                    </tr>
                    <tr>
                        <td> CategoryName:</td>
                        <td>
                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox> </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="Button1" runat="server" Text="Save" OnClick="Button1_Click" /> </td>
                    </tr>
                </table>
            </center>
        </div>
    </form>
</body>
</html>
