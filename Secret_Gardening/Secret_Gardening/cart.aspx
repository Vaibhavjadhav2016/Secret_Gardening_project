<%@ Page Title="" Language="C#" MasterPageFile="~/Secret Gardening.master" AutoEventWireup="true" CodeFile="cart.aspx.cs" Inherits="cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.3.1/css/bootstrap.min.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%--    <form id="form1" runat="server">--%>
    <div class="container mt-5">
        <h2>Shopping Cart</h2>
        <asp:GridView ID="gvCart" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" OnRowCommand="gvCart_RowCommand">
            <Columns>
                <asp:BoundField DataField="ProductID" HeaderText="Product ID" Visible="false" />
                <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
                <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" />
                 <asp:BoundField DataField="Price" HeaderText="Offer Price" DataFormatString="{0:C}" />
                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <asp:Button ID="btnDecrease" runat="server" CommandName="DecreaseQuantity" CommandArgument='<%# Eval("ProductID") %>' Text="-" CssClass="btn btn-danger" />
                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("Quantity") %>' CssClass="form-control d-inline" />
                        <asp:Button ID="btnIncrease" runat="server" CommandName="IncreaseQuantity" CommandArgument='<%# Eval("ProductID") %>' Text="+" CssClass="btn btn-success" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total">
                    <ItemTemplate>
                        <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("Total") %>' CssClass="form-control" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnRemove" runat="server" Text="Remove" CommandArgument='<%# Eval("ProductID") %>' OnClick="btnRemove_Click" CssClass="btn btn-danger" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <div class="text-right cart ">
            <h4>Grand Total:
                <asp:Label ID="lblGrandTotal" runat="server" Text="" /></h4>
            <asp:Button ID="btnCheckout" runat="server" CssClass="btn btn-primary" Text="Checkout" OnClick="btnCheckout_Click" />
        </div>
    </div>
    <%--    </form>--%>
</asp:Content>

