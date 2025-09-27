<%@ Page Title="" Language="C#" MasterPageFile="~/ADMIN/AdminMasterPage.master" AutoEventWireup="true" CodeFile="Category_Master.aspx.cs" Inherits="ADMIN_Category_Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <div class="card">
            <div class="card-body">
                <h2 class="text-center" style="color: orange;">Category Management</h2>
                <asp:Literal ID="ltMessage" runat="server"></asp:Literal>
                <div class="form-group">
                    <label class="form-label" for="txtCategoryName">Category Name</label>
                    <asp:TextBox ID="txtCategoryName" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label class="form-label" for="ddlParentCategory">Parent Category</label>
                    <asp:DropDownList ID="ddlParentCategory" runat="server" CssClass="form-control">
                        <asp:ListItem Text="--Select Parent Category--" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label class="form-label" for="ddlActiveStatus">Active Status</label>
                    <asp:DropDownList ID="ddlActiveStatus" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Inactive" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-success" OnClick="btnAdd_Click" />
                </div>
            </div>
        </div>
        <div class="card mt-4">
            <div class="card-body">
                <h2 class="text-center" style="color: orange;">Category List</h2>
                <asp:GridView ID="gvCategories" runat="server" CssClass="table table-bordered">
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

