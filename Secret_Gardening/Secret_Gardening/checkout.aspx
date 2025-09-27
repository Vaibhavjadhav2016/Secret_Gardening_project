<%@ Page Title="" Language="C#" MasterPageFile="~/Secret Gardening.master" AutoEventWireup="true" CodeFile="checkout.aspx.cs" Inherits="checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
   <link href="https://stackpath.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <h2>Checkout</h2>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Repeater ID="rptCart" runat="server">
                        <HeaderTemplate>
                            <div class="row">
                                <div class="col-md-6"><strong>Product Name</strong></div>
                                <div class="col-md-3"><strong>Quantity</strong></div>
                                <div class="col-md-3"><strong>Price</strong></div>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="row">
                                <div class="col-md-6"><%# Eval("ProductName") %></div>
                                <div class="col-md-3"><%# Eval("Quantity") %></div>
                                <div class="col-md-3"><%# Eval("Total") %></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
            <div class="row mt-3">
                <div class="col-md-6">
                    <strong>Total Price:</strong>
                </div>
                <div class="col-md-6 text-right">
                    <asp:Label ID="lblTotalPrice" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-md-6">
                    <strong>Offer Price:</strong>
                </div>
                <div class="col-md-6 text-right">
                    <asp:Label ID="lblOfferPrice" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-md-6">
                    <strong>Total + 5% GST:</strong>
                </div>
                <div class="col-md-6 text-right">
                    <asp:Label ID="lblTotalGST" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-md-6">
                    <strong>Grand Total:</strong>
                </div>
                <div class="col-md-6 text-right">
                    <asp:Label ID="lblGrandTotal" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="row mt-3">
                <div class="col-md-12 text-right">
                    <asp:Button ID="btnPlaceOrder" runat="server" CssClass="btn btn-primary" Text="Place Order" OnClick="btnPlaceOrder_Click" />
                    <p><a class="btn hvr-hover" href="invoice.aspx">Invoice</a></p>
                </div>
            </div>
        </div>
</asp:Content>

