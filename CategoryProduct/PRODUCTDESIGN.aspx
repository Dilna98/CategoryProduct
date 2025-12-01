<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PRODUCTDESIGN.aspx.cs" Inherits="CategoryProduct.PRODUCTDESIGN" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="PRODUCT"></asp:Label>
        </div>
        </div>
        <div>
        <asp:Label ID="lblNAME" runat="server" Text="Product NAME"></asp:Label>
            <asp:TextBox ID="txtPNAME" runat="server" ValidateRequestMode="Disabled"></asp:TextBox>
            <br />
            <asp:Label ID="lblCID2" runat="server" Text="Category ID"></asp:Label>
            <asp:DropDownList ID="DropDownList1" runat="server">
                <asp:ListItem></asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnPSUBMIT" runat="server" Text="SUBMIT" OnClick="btnPSUBMIT_Click"/>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
            <Columns>
                <asp:BoundField DataField="PID" HeaderText="PID" />
                <asp:BoundField DataField="PNAME" HeaderText="PNAME" />
                <asp:BoundField DataField="CNAME" HeaderText="CNAME" />
                <asp:TemplateField HeaderText="EDIT">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" CommandArgument='<%# Eval("PID") %>'>Edit</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DELETE">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click" CommandArgument='<%# Eval("PID") %>'>Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form></body>
</html>
