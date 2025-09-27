using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.IO;
public partial class ADMIN_Product_Master : System.Web.UI.Page
{
    string connectionString = ConfigurationManager.ConnectionStrings["agro"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindProductGrid();
        }
    }
    protected void btnSave_Click1(object sender, EventArgs e)
    {
        string ImageUrl = UploadImage();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("INSERT INTO [agro].[dbo].[tbl_Product_master] ([P_NAME], [DESCRIPTION], [MRP], [STOCK],[P_IMG]) VALUES (@ProductName, @ProductDescription, @Price, @Stock,@ImageUrl)", con))
            {
                cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@ProductDescription", txtProductDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text.Trim()));
                cmd.Parameters.AddWithValue("@ImageUrl", ImageUrl);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Product added successfully!');", true);
                    BindProductGrid();
                    pnlAddEditProduct.Visible = false;
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: {ex.Message}');", true);
                }
            }
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        int productId = Convert.ToInt32(lblProductID.Text);
        string ImageUrl = UploadImage();

      

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE [agro].[dbo].[tbl_Product_master] SET [P_NAME]=@ProductName, [DESCRIPTION]=@ProductDescription, [MRP]=@Price, [STOCK]=@Stock,[P_IMG]=@ImageUrl WHERE [PID]=@ProductID", con))
            {
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@ProductDescription", txtProductDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text.Trim()));
                cmd.Parameters.AddWithValue("@ImageUrl",ImageUrl);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Product updated successfully!');", true);
                    BindProductGrid();
                    pnlAddEditProduct.Visible = false;
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: {ex.Message}');", true);
                }
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        pnlAddEditProduct.Visible = false;
    }

    protected void btnAddNewProduct_Click(object sender, EventArgs e)
    {
        ClearForm();
        pnlAddEditProduct.Visible = true;
        btnSave.Visible = true;
        btnUpdate.Visible = false;
    }

    protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditProduct")
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM [agro].[dbo].[tbl_Product_master] WHERE [PID]=@ProductID", con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            lblProductID.Text = reader["PID"].ToString();
                            txtProductName.Text = reader["P_NAME"].ToString();
                            txtProductDescription.Text = reader["DESCRIPTION"].ToString();
                            txtPrice.Text = reader["MRP"].ToString();
                            txtStock.Text = reader["STOCK"].ToString();
                            pnlAddEditProduct.Visible = true;
                            btnSave.Visible = false;
                            btnUpdate.Visible = true;
                        }
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: {ex.Message}');", true);
                    }
                }
            }
        }
        else if (e.CommandName == "DeleteProduct")
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM [agro].[dbo].[tbl_Product_master] WHERE [PID]=@ProductID", con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        BindProductGrid();
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Product deleted successfully!');", true);
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: {ex.Message}');", true);
                    }
                }
            }
        }
    }
    private void BindProductGrid()
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM [agro].[dbo].[tbl_Product_master]", con))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvProducts.DataSource = dt;
                    gvProducts.DataBind();
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Error: {ex.Message}');", true);
                }
            }
        }
    }
    private void ClearForm()
    {
        lblProductID.Text = string.Empty;
        txtProductName.Text = string.Empty;
        txtProductDescription.Text = string.Empty;
        txtPrice.Text = string.Empty;
        txtStock.Text = string.Empty;
        fuProductImage.Attributes.Clear();
    }
    private string UploadImage()
{
    if (fuProductImage.HasFile)
    {
        try
        {
            string filename = Path.GetFileName(fuProductImage.PostedFile.FileName);
            string filepath = "img/" + filename;
            fuProductImage.SaveAs(Server.MapPath(filepath));
            return filepath;
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Image upload failed: {ex.Message}');", true);
        }
    }
    return string.Empty;

    }
}