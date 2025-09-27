<%@ Page Title="" Language="C#" MasterPageFile="~/ADMIN/AdminMasterPage.master" AutoEventWireup="true" CodeFile="Product_Master.aspx.cs" Inherits="ADMIN_Product_Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <br />
        <div class="row">
            <div class="col-md-12 text-right">
                <asp:Button ID="btnAddNewProduct" runat="server" CssClass="btn btn-primary" Text="Add New Product" OnClick="btnAddNewProduct_Click" />
            </div>
        </div>
        <div class="card">
            <div class="card-header">
                <h2>Product Management</h2>
            </div>
            <div class="card-body">
                <asp:Panel ID="pnlAddEditProduct" runat="server" Visible="false">
                    <asp:Label ID="lblProductID" runat="server" Visible="false"></asp:Label>
                    <div>
                        <asp:Label CssClass="form-label" ID="lblProductName" runat="server" Text="Product Name:"></asp:Label>
                        <asp:TextBox ID="txtProductName" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <asp:Label CssClass="form-label" ID="lblProductDescription" runat="server" Text="Description:"></asp:Label>
                        <asp:TextBox CssClass="form-control" ID="txtProductDescription" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <asp:Label CssClass="form-label" ID="lblPrice" runat="server" Text="Price:"></asp:Label>
                        <asp:TextBox CssClass="form-control" ID="txtPrice" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <asp:Label CssClass="form-label" ID="lblStock" runat="server" Text="Stock:"></asp:Label>
                        <asp:TextBox ID="txtStock" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div>
                        <asp:Label CssClass="form-label" ID="lblProductImage" runat="server" Text="Product Image:"></asp:Label>
                        <asp:FileUpload ID="fuProductImage" CssClass="form-control" runat="server" />
                    </div>
                    <br />
                    <div class="col-md-12 text-center">
                        <asp:Button ID="btnSave" CssClass="btn btn-primary" runat="server" Text="Save" OnClick="btnSave_Click1" />&nbsp;
                        <asp:Button ID="btnUpdate" CssClass="btn btn-primary" runat="server" Text="Update" OnClick="btnUpdate_Click" Visible="false" />&nbsp;
                        <asp:Button ID="btnCancel" CssClass="btn btn-primary" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                    </div>
                </asp:Panel>

                <br />
                <asp:GridView ID="gvProducts" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" DataKeyNames="PID" OnRowCommand="gvProducts_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="PID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="P_NAME" HeaderText="Product Name" />
                        <asp:BoundField DataField="DESCRIPTION" HeaderText="Description" />
                        <asp:BoundField DataField="MRP" HeaderText="Price" />
                        <asp:BoundField DataField="STOCK" HeaderText="Stock" />
                        <asp:BoundField DataField="IMAGE_URL" HeaderText="Image"/>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" CssClass="btn btn-primary" runat="server" CommandName="EditProduct" CommandArgument='<%# Eval("PID") %>' Text="Edit" />
                                <asp:Button ID="btnDelete" CssClass="btn btn-primary" runat="server" CommandName="DeleteProduct" CommandArgument='<%# Eval("PID") %>' Text="Delete" OnClientClick="return confirm('Are you sure you want to delete this product?');" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

