using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class registrationaspx : System.Web.UI.Page
{
    //string con = "Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False";
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False");

    protected void Page_Load(object sender, EventArgs e)
    {

    }



    protected void btnRegister_Click(object sender, EventArgs e)
    {
        // Retrieve user input from the form
        string name = txtName.Text;
        string email = txtEmail.Text;
        string mobile = txtMobile.Text;
        string password = txtPassword.Text;
        string rePassword = txtRePassword.Text;

        if (password != rePassword)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Passwords do not match.');", true);
            return;
        }

        if (mobile.Length != 10 || !System.Text.RegularExpressions.Regex.IsMatch(mobile, @"^\d{10}$"))
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Mobile number must be exactly 10 digits.');", true);
            return;
        }
        // Insert user details into the database
        string query = "INSERT INTO [plantnursery].[dbo].[tbl_UserData] ([U_NAME], [USERNAME],[MOBILE_NO], [PASSWORD], [REPASS],[ROLE]) VALUES (@Name, @Email, @Mobile, @Password, @Repass,'Customer')";

        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            // Add parameters to the command
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Mobile", mobile);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@Repass", rePassword);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();

                //ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Registration successful.');", true);
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Registration successful.'); window.location='index.aspx';", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Error');", true);

            }
            finally
            {
                con.Close();
            }
        }
    
    }
}