using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class userLogin : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False");

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Clear any existing sessions
            Session.Clear();
            Session.Abandon();
        }

    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string userEmail = txtEmail.Text;
        string password = txtPassword.Text;

        // Replace with your actual connection string
        using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False"))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM [tbl_Userdata] WHERE [USERNAME]=@Email AND [PASSWORD]=@Password", con);
            cmd.Parameters.AddWithValue("@Email", userEmail);
            cmd.Parameters.AddWithValue("@Password", password);
            int count = Convert.ToInt32(cmd.ExecuteScalar());

            if (count == 1)
            {
                Session["USERNAME"] = userEmail; // Set username or some identifier
                Session["UserEmail"] = userEmail; // Set email for the session

                // Redirect to homepage or dashboard
                Response.Redirect("index.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid credentials.";
            }
        }
    }
}