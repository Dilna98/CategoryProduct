<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="STOCKDESIGN.aspx.cs" Inherits="CategoryProduct.STOCKDESIGN" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        #form1 {
            height: 310px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:Label ID="Label1" runat="server" Text="STOCK DETIALS"></asp:Label>
        </div>
        <div>
        <asp:Label ID="lblSTOCK" runat="server" Text="STOCK"></asp:Label>
            <asp:TextBox ID="txtSTOCK" runat="server"></asp:TextBox>
            <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" Height="16px" Width="250px">
            </asp:DropDownList>
            </div>
        <asp:Button ID="btnSTK" runat="server" Text="SUBMIT" OnClick="btnSTK_Click" />
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
            <Columns>
                <asp:BoundField DataField="SID" HeaderText="SID" />
                <asp:BoundField DataField="PID" HeaderText="PID" />
                <asp:BoundField DataField="STOCK" HeaderText="STOCK" />
                <asp:TemplateField HeaderText="EDIT">
                    <FooterTemplate>
                        <asp:LinkButton ID="LinkButton2" runat="server">DELETE</asp:LinkButton>
                    </FooterTemplate>
                    <ItemTemplate>
                       
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click" CommandArgument='<%# Eval("SID") %>'>EDIT</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DELETE">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton3" runat="server" OnClick="LinkButton3_Click" CommandArgument='<%# Eval("SID") %>'>DELETE</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
