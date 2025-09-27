using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class checkout : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False");
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadCart();
        }

    }
    private void LoadCart()
    {
        try
        {
            DataTable cartItems = Session["CartItems"] as DataTable;
            if (cartItems != null)
            {
                rptCart.DataSource = cartItems;
                rptCart.DataBind();

                lblTotalPrice.Text = Session["TotalMRP"].ToString();
                lblOfferPrice.Text = Session["TotalOfferPrice"].ToString();
                lblTotalGST.Text = Session["TotalGSTAmount"].ToString();
                lblGrandTotal.Text = Session["NetAmount"].ToString();
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Response.Write("Error: " + ex.Message);
        }
    }

    protected void btnPlaceOrder_Click(object sender, EventArgs e)
    {
        try
        {
            con.Open();
            string userEmail = Session["UserEmail"].ToString();
            SqlCommand cmd = new SqlCommand(@"INSERT INTO tbl_Order_master 
                                              (U_ID, TOTAL_QTY, TOTAL_MRP, TOTAL_OFFERPRICE, TOTAL_DISCOUNT, AFTER_DISCOUNT, TOTAL_GSTAMT, NET_AMOUNT, PAYTYPE, DISCRIPTION, ORDER_STATUS,[APPROVED_DATE]) 
                                              VALUES 
                                              (@U_ID, @TOTAL_QTY, @TOTAL_MRP, @TOTAL_OFFERPRICE, @TOTAL_DISCOUNT, @AFTER_DISCOUNT, @TOTAL_GSTAMT, @NET_AMOUNT, @PAYTYPE, @DISCRIPTION, @ORDER_STATUS,@order_date)", con);

            int totalQty = Session["TotalQty"] != null ? Convert.ToInt32(Session["TotalQty"]) : 0;
            decimal totalMRP = Session["TotalMRP"] != null ? Convert.ToDecimal(Session["TotalMRP"]) : 0;
            decimal totalOfferPrice = Session["TotalOfferPrice"] != null ? Convert.ToDecimal(Session["TotalOfferPrice"]) : 0;
            decimal totalDiscount = Session["TotalDiscount"] != null ? Convert.ToDecimal(Session["TotalDiscount"]) : 0;
            decimal afterDiscount = Session["AfterDiscount"] != null ? Convert.ToDecimal(Session["AfterDiscount"]) : 0;
            decimal totalGSTAmount = Session["TotalGSTAmount"] != null ? Convert.ToDecimal(Session["TotalGSTAmount"]) : 0;
            decimal netAmount = Session["NetAmount"] != null ? Convert.ToDecimal(Session["NetAmount"]) : 0;


            cmd.Parameters.AddWithValue("@U_ID", userEmail);
            cmd.Parameters.AddWithValue("@TOTAL_QTY", totalQty);
            cmd.Parameters.AddWithValue("@TOTAL_MRP", totalMRP);
            cmd.Parameters.AddWithValue("@TOTAL_OFFERPRICE", totalOfferPrice);
            cmd.Parameters.AddWithValue("@TOTAL_DISCOUNT", totalDiscount);
            cmd.Parameters.AddWithValue("@AFTER_DISCOUNT", afterDiscount);
            cmd.Parameters.AddWithValue("@TOTAL_GSTAMT", totalGSTAmount);
            cmd.Parameters.AddWithValue("@NET_AMOUNT", netAmount);
            cmd.Parameters.AddWithValue("@PAYTYPE", "Cash on delivery"); // Add appropriate value
            cmd.Parameters.AddWithValue("@DISCRIPTION", ""); // Add appropriate value
            cmd.Parameters.AddWithValue("@ORDER_STATUS", "Pending"); // Default value
            cmd.Parameters.AddWithValue("@order_date", DateTime.Now);

            cmd.ExecuteNonQuery();

            // Clear the cart after placing the order
            ClearCart(userEmail);

            // Redirect to a confirmation page or display a success message
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Order placed successfully!Thanks for choosing us!'); window.location='home.aspx';", true);

        }
        catch (Exception ex)
        {
            // Handle exceptions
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
    private void ClearCart(string userEmail)
    {
        try
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM tbl_Table_cart WHERE U_ID = @U_ID", con);
            cmd.Parameters.AddWithValue("@U_ID", userEmail);
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            // Handle exceptions
            Response.Write("Error: " + ex.Message);
        }
    }
}