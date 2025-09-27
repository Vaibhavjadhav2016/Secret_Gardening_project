using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class cart : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False");


    protected void Page_Load(object sender, EventArgs e)
    {
         try
        {
            if (!IsPostBack)
            {
                BindCartGrid();
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Response.Write("Error: " + ex.Message);
        }

    }

    protected void btnCheckout_Click(object sender, EventArgs e)
    {
        Response.Redirect("checkout.aspx");

    }
    private void BindCartGrid()
    {
        try
        {
            if (Session["USERNAME"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            string sessionuser = Session["USERNAME"].ToString();
            int userId = getuserid(sessionuser);

            if (userId == 0)
            {
                Response.Write("Error: Invalid user.");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"SELECT c.P_ID AS ProductID, p.P_NAME AS ProductName, c.MRP AS Price, c.OFFER_PRICE AS OfferPrice, c.QTY AS Quantity, 
                                          (c.OFFER_PRICE * c.QTY) AS Total
                                          FROM tbl_cart_table c
                                          JOIN Product_master p ON c.P_ID = p.PID
                                          WHERE c.U_ID = @U_ID", con);
            cmd.Parameters.AddWithValue("@U_ID", userId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvCart.DataSource = dt;
            gvCart.DataBind();

            double grandTotal = 0;
            foreach (DataRow row in dt.Rows)
            {
                // Handle DBNull values
                double total = row["Total"] != DBNull.Value ? Convert.ToDouble(row["Total"]) : 0;
                grandTotal += total;
            }
            lblGrandTotal.Text = grandTotal.ToString("C");
        }
        catch (Exception ex)
        {
            Response.Write("Error: " + ex.Message);
        }
    }



    private void RemoveProductFromCart(int productId)
    {
        try
        {
            if (Session["USERNAME"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            string sessionuser = Session["USERNAME"].ToString();
            int userId = getuserid(sessionuser);

            if (userId == 0)
            {
                Response.Write("Error: Invalid user.");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"DELETE FROM [plantnursery].[dbo].[tbl_cart_table]
                                              WHERE [P_ID] = @ProductID AND U_ID = @U_ID", con);
            cmd.Parameters.AddWithValue("@ProductID", productId);
            cmd.Parameters.AddWithValue("@U_ID", userId);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        catch (Exception ex)
        {
            Response.Write("Error: " + ex.Message);
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
    }

    protected void btnRemove_Click(object sender, EventArgs e)
    {
        Button btn = (Button)sender;
        int productId = Convert.ToInt32(btn.CommandArgument);
        RemoveProductFromCart(productId);
        BindCartGrid();

    }

    protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int productId = Convert.ToInt32(e.CommandArgument);
        if (e.CommandName == "IncreaseQuantity")
        {
            UpdateProductQuantity(productId, 1);
        }
        else if (e.CommandName == "DecreaseQuantity")
        {
            UpdateProductQuantity(productId, -1);
        }
        else if (e.CommandName == "Remove")
        {
            RemoveProductFromCart(productId);
        }
        BindCartGrid();
    }

    private void UpdateProductQuantity(int productId, int change)
    {
        try
        {
            if (Session["USERNAME"] == null)
            {
                Response.Redirect("login.aspx");
                return;
            }

            string sessionuser = Session["USERNAME"].ToString();
            int userId = getuserid(sessionuser);

            if (userId == 0)
            {
                Response.Write("Error: Invalid user.");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"UPDATE [plantnursery].[dbo].[tbl_cart_table] 
                                              SET [QTY] = [QTY] + @Change 
                                              WHERE [P_ID] = @ProductID AND [U_ID] = @U_ID;
                                              DELETE FROM [plantnursery].[dbo].[tbl_cart_table] 
                                              WHERE [P_ID] = @ProductID AND [U_ID] = @U_ID AND [QTY] <= 0;", con);
            cmd.Parameters.AddWithValue("@Change", change);
            cmd.Parameters.AddWithValue("@ProductID", productId);
            cmd.Parameters.AddWithValue("@U_ID", userId);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            BindCartGrid();
        }
        catch (Exception ex)
        {
            Response.Write("Error: " + ex.Message);
        }
        finally
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
    }

    public int getuserid(string username)
    {
        int myval = 0;
        try
        {
            SqlCommand cmd = new SqlCommand("SELECT [U_ID] FROM [dbo].[tbl_UserData] WHERE [USERNAME]=@ID", con);
            cmd.Parameters.AddWithValue("@ID", username);
            con.Open();
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                myval = Convert.ToInt32(result);
            }
            con.Close();
        }
        catch (Exception ex)
        {
            con.Close();
            Response.Write("Error: " + ex.Message);
        }
        return myval;
    }

}
