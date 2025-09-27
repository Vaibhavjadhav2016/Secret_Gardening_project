using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class product_detail : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False");

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["USERNAME"] != null)
            {
                if (Request.QueryString["pid"] != null)
                {
                    Bind_Data();
                }
                else
                {
                    lblProductName.Text = "Product ID is missing.";
                }
            }
            else
            {
                // Redirect to login page if user is not logged in
                Response.Redirect("userLogin.aspx");
            }
        }
    }

    public void Bind_Data()
    {
        try
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"SELECT PM.[P_NAME], 
                                             (SELECT [NAME] FROM [plantnursery].[dbo].[Category_master] WHERE [C_ID]=PM.[CID]) AS CATEGORY_NM, 
                                             PM.[MRP], PM.[P_IMG] 
                                             FROM [plantnursery].[dbo].[Product_master] AS PM 
                                             WHERE PM.[PID]=@PID", con);
            cmd.Parameters.AddWithValue("@PID", Request.QueryString["pid"]);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lblProductName.Text = dt.Rows[0]["P_NAME"].ToString();
                lblCategoryName.Text = dt.Rows[0]["CATEGORY_NM"].ToString();
                lblPrice.Text = dt.Rows[0]["MRP"].ToString();
                if (!string.IsNullOrEmpty(dt.Rows[0]["P_IMG"].ToString()))
                {
                    imgProduct.ImageUrl = dt.Rows[0]["P_IMG"].ToString().Substring(2);
                }
                else
                {
                    imgProduct.ImageUrl = "images/1.png";
                }
            }
            else
            {
                lblProductName.Text = "No product found";
            }
        }
        catch (Exception ex)
        {
            lblProductName.Text = "Error: " + ex.Message;
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
    }

    protected void btnAddToCart_Click(object sender, EventArgs e)
    {
        try
        {
            con.Open();
            if (Request.QueryString["pid"] == null)
            {
                lblProductName.Text = "Product ID is missing.";
                return;
            }

            if (Session["UserEmail"] == null)
            {
                lblProductName.Text = "User is not logged in.";
                return;
            }

            int productId = int.Parse(Request.QueryString["pid"]);
            int quantity = int.Parse(txtQty.Text);
            decimal price = decimal.Parse(lblPrice.Text);
            decimal totalPrice = price * quantity;

            // Get user ID from session
            string userEmail = Session["UserEmail"].ToString();
            SqlCommand getUserCmd = new SqlCommand("SELECT [U_ID] FROM [plantnursery].[dbo].[tbl_Userdata] WHERE [USERNAME]=@Email", con);
            getUserCmd.Parameters.AddWithValue("@Email", userEmail);
            object userIdObj = getUserCmd.ExecuteScalar();
            if (userIdObj == null)
            {
                lblProductName.Text = "User not found.";
                return;
            }

            int userId = (int)userIdObj;

            SqlCommand cmd = new SqlCommand(@"INSERT INTO [dbo].[tbl_cart_table]
                                              ([U_ID], [P_ID], [QTY], [MRP], [TOTAL_MRP]) 
                                              VALUES (@U_ID, @P_ID, @QTY, @MRP, @TOTAL_PRICE)", con);
            cmd.Parameters.AddWithValue("@U_ID", userId);
            cmd.Parameters.AddWithValue("@P_ID", productId);
            cmd.Parameters.AddWithValue("@QTY", quantity);
            cmd.Parameters.AddWithValue("@MRP", price);
            cmd.Parameters.AddWithValue("@TOTAL_PRICE", totalPrice);

            cmd.ExecuteNonQuery();

            // Redirect to My Cart page
            Response.Redirect("cart.aspx");
        }
        catch (Exception ex)
        {
            // Display error message
            lblProductName.Text = "Error: " + ex.Message;
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
    }
}