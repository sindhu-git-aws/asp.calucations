<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="asp.calucations.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
   number1  <asp:Textbox ID ="txtnum1" runat="server" />
            <br />
            <br />
   number2  <asp:TextBox ID ="txtnum2" runat="server" />
            <br />
            <br />
          <asp:Label ID ="lblresult" runat="server" />
            <br />
            <br />
           
            
            <asp:Button ID ="btnadd" runat="server" Text ="add" OnClick="btnadd_Click" />
            &nbsp&nbsp&nbsp
            <asp:Button ID ="btnsub" runat="server" Text ="sub" OnClick="btnsub_Click1"/>
            &nbsp&nbsp&nbsp
            <asp:Button ID ="btnmul" runat="server" Text ="mul" OnClick="btnmul_Click1" />
            &nbsp&nbsp&nbsp
            <asp:Button ID ="btndiv" runat="server" Text ="div" OnClick="btndiv_Click1" />
        </div>
    </form>
</body>
</html>
