<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="All_Opertaion.AddProduct" %>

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
                    <td>Add Product
                    </td>
                </tr>
                <tr>
                    <td>Category Name:</td>
                    <td>
                        <asp:DropDownList ID="drpcat"  runat="server" OnSelectedIndexChanged="drpcat_SelectedIndexChanged"></asp:DropDownList>

<%--                        <asp:DropDownList id="drpcat" runat="server" AutoPostBack="True" OnSelectedIndexChanged="Unnamed1_SelectedIndexChanged"></asp:DropDownList>--%>
                    </td>
                </tr>
                <tr>
                    <td>Product Name :</td>
                    <td>
                        <asp:TextBox ID="txtpronm" runat="server"></asp:TextBox>

<%--                        <asp:TextBox runat="server" ID="txtpronm"></asp:TextBox>--%>
                    </td>
                </tr>

                <tr>
                        <td>Product Code::</td>
                <td>
                                        <asp:TextBox ID="txtprodcode" runat="server"></asp:TextBox>

<%--                    <asp:TextBox runat="server" ID="txtprodcode"></asp:TextBox>--%>
                </td> 

                </tr>
                <tr>
                    <td> Image:</td>
                    <td>
                        <%--                        <asp:FileUpload ID="flpimg" runat="server" />--%>

                        <asp:FileUpload runat="server" ID="flimg"></asp:FileUpload>

                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td> 
                        <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="btnsave_Click" />
                        <%--                        <asp:Button runat="server" Text="Save" />--%>
                    </td>
                </tr>


            </table>
        </center>
    </div>
</form>
</body>
</html>
