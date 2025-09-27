<%@ Page Title="" Language="C#" MasterPageFile="~/Secret Gardening.master" AutoEventWireup="true" CodeFile="product_detail.aspx.cs" Inherits="product_detail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link href="css/style.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Start Top Search -->
    <div class="top-search">
        <div class="container">
            <div class="input-group">
                <span class="input-group-addon"><i class="fa fa-search"></i></span>
                <input type="text" class="form-control" placeholder="Search">
                <span class="input-group-addon close-search"><i class="fa fa-times"></i></span>
            </div>
        </div>
    </div>
    <!-- End Top Search -->

    <!-- Start All Title Box -->
    <div class="all-title-box">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <h2>Shop</h2>
                    <ul class="breadcrumb">
                        <li class="breadcrumb-item"><a href="index.aspx">Home</a></li>
                        <li class="breadcrumb-item active">Product Details</li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
    <!-- End All Title Box -->

    <!-- Start Shop Page  -->
    <div class="shop-box-inner">
        <div class="container">
            <div class="row">
                <div class="col-xl-9 col-lg-9 col-sm-12 col-xs-12 shop-content-right">
                    <div class="right-product-box">

                        <div class="product-categorie-box">
                            <div class="tab-content">
                                <div role="tabpanel" class="tab-pane fade show active" id="grid-view">
                                    <div class="col-md-12">
                                        <div class="col-md-4">
                                            <asp:Image ID="imgProduct" runat="server" Width="300px" Height="300px" />
                                        </div>
                                        <div class="col-md-6">
                                            <b>
                                                <asp:Label ID="lblProductName" runat="server" Text="-"></asp:Label></b>
                                            <br />
                                            <label>Category :</label>
                                            <asp:Label ID="lblCategoryName" runat="server" Text="-"></asp:Label>
                                            <br />
                                            <label>Price :</label>
                                            <asp:Label ID="lblPrice" runat="server" Text="0"></asp:Label>
                                            <br />
                                            <label>Qty :</label>
                                            <div class="quantity-container">
                                                <asp:Button ID="btnMinus" runat="server" Text="-" CssClass="quantity-btn minus-btn" OnClientClick="changeQuantity(-1); return false;" />
                                                <asp:TextBox ID="txtQty" runat="server" CssClass="quantity-input" Text="1" ReadOnly="true"></asp:TextBox>
                                                <asp:Button ID="btnPlus" runat="server" Text="+" CssClass="quantity-btn plus-btn" OnClientClick="changeQuantity(1); return false;" />
                                            </div>
                                            <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" CssClass="btn btn-primary mt-3" OnClick="btnAddToCart_Click" />

                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!-- End Shop Page -->
        <script src="script.js">
        </script>
        <script>
            function changeQuantity(change) {
                var quantityInput = document.getElementById('<%= txtQty.ClientID %>');
            var currentQuantity = parseInt(quantityInput.value);
            currentQuantity += change;

            if (currentQuantity < 1) {
                currentQuantity = 1;
            }

            quantityInput.value = currentQuantity;
        }

        </script>
</asp:Content>

