<%@ Page Title="" Language="C#" MasterPageFile="~/Secret Gardening.master" AutoEventWireup="true" CodeFile="registrationaspx.aspx.cs" Inherits="registrationaspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link rel="stylesheet" href="css/bootstrap.min.css">

    <script type="text/javascript">
        function validateForm() {
            var mobile = document.getElementById("<%= txtMobile.ClientID %>").value;
            var regex = /^\d{10}$/;

            if (!regex.test(mobile)) {
                alert("Mobile number must be exactly 10 digits.");
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="bg-image"
        style="background-image: url('https://mdbcdn.b-cdn.net/img/Photos/new-templates/search-box/img4.webp');">
        <div class="mask d-flex align-items-center h-100 gradient-custom-3">
            <div class="container h-100">
                <div class="row d-flex justify-content-center align-items-center h-100">
                    <div class="col-12 col-md-9 col-lg-7 col-xl-6">
                        <br />
                        <div class="card" style="border-radius: 15px;">
                            <div class="card-body p-5">
                                <h2 class="text-uppercase text-center mb-5" style="color: orange;">Create an account</h2>


                                <div data-mdb-input-init class="form-outline mb-4">
                                    <label class="form-label" for="txtName">Name</label>

                                    <asp:TextBox ID="txtName" runat="server" Placeholder=" Enter Name" CssClass="form-control form-control-lg" />
                                </div>

                                <div data-mdb-input-init class="form-outline mb-4">
                                    <label class="form-label" for="txtEmail">Email</label>
                                    <asp:TextBox ID="txtEmail" runat="server" Placeholder=" Enter Username/Email" CssClass="form-control form-control-lg" TextMode="Email" />
                                    
                                </div>

                                <div data-mdb-input-init class="form-outline mb-4">
                                    <label class="form-label" for="txtMobile">Mobile Number</label>
                                    <asp:TextBox ID="txtMobile" runat="server" Placeholder=" Enter Mobile number" CssClass="form-control form-control-lg" />
                                    
                                </div>

                                <div data-mdb-input-init class="form-outline mb-4">
                                    <label class="form-label" for="txtPassword">Password</label>
                                    <asp:TextBox ID="txtPassword" runat="server" Placeholder=" Enter  Password" CssClass="form-control form-control-lg" TextMode="Password" />
                                    
                                </div>

                                <div data-mdb-input-init class="form-outline mb-4">
                                    <label class="form-label" for="txtRePassword">Confirm Password</label>
                                    <asp:TextBox ID="txtRePassword" runat="server" Placeholder=" Confirm Password" CssClass="form-control form-control-lg" TextMode="Password" />
                                    
                                </div>

                                <div class="form-check d-flex justify-content-center mb-5">
                                    <input class="me-2" type="checkbox" value="" id="form2Example3cg" />&nbsp;
                                        <label class="form-check-label" for="form2Example3g">
                                            I agree to all statements in <a href="#!" class="text-body"><u>Terms of service</u></a>
                                        </label>
                                </div>

                                <div class="d-flex justify-content-center">
                                    <asp:Button ID="btnRegister" runat="server" CssClass="btn btn-success btn-block btn-lg gradient-custom-4 text-body" Text="Register" OnClick="btnRegister_Click" />
                                </div>

                                <p class="text-center text-muted mt-5 mb-0">
                                    Already have an account? <a href="login.aspx" class="fw-bold text-body"><u>Login here</u></a>
                                </p>
                                <asp:Literal ID="ltMessage" runat="server"></asp:Literal>

                            </div>
                        </div>
                        <br />
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>

