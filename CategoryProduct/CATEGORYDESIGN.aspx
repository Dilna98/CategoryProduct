<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CATEGORYDESIGN.aspx.cs" Inherits="CategoryProduct.CATEGORYDESIGN" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="CATEGORY"></asp:Label>
        </div>
        </div>
        <div>
        <asp:Label ID="lblCNAME" runat="server" Text="Category NAME"></asp:Label>
        <asp:TextBox ID="txtCNAME" runat="server"></asp:TextBox></div>

        <asp:Button ID="btnSUBMIT" runat="server" Text="SUBMIT" OnClick="btnSUBMIT_Click" />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
            <Columns>
                <asp:BoundField DataField="CNAME" HeaderText="CATEGORY NAME" />
                <asp:TemplateField HeaderText="EDIT">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" CommandArgument='<%# Eval("CID") %>'>Edit</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DELETE">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton2" runat="server" OnClick="LinkButton2_Click" CommandArgument='<%# Eval("CID") %>'>Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
