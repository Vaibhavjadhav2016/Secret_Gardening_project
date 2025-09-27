using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ADMIN_Product_Master_SG : System.Web.UI.Page
{
    string connectionString = "Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False";
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            BindProductGrid();
            BindCategories();
        }

    }


    protected void btnSave_Click(object sender, EventArgs e)
    {
        string ImageUrl = UploadImage();

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("INSERT INTO [plantnursery].[dbo].[Product_master] ([P_NAME],[CID], [IS_ACTIVE], [MRP], [OFFER_PRICE], [P_IMG], [DATE]) VALUES (@ProductName,@CID, @ProductIS_ACTIVE, @Price, @OfferPrice, @ImageUrl, GETDATE())", con))
            {
                cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@CID", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@ProductIS_ACTIVE", chkActive.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@OfferPrice", string.IsNullOrEmpty(txtOfferPrice.Text.Trim()) ? (object)DBNull.Value : Convert.ToDecimal(txtOfferPrice.Text.Trim()));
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
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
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
            using (SqlCommand cmd = new SqlCommand("UPDATE [plantnursery].[dbo].[Product_master] SET [P_NAME]=@ProductName,[CID]=@CID, [IS_ACTIVE]=@ProductIS_ACTIVE, [MRP]=@Price, [OFFER_PRICE]=@OfferPrice, [P_IMG]=@ImageUrl WHERE [PID]=@ProductID", con))
            {
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@CID", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@ProductIS_ACTIVE", chkActive.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@OfferPrice", string.IsNullOrEmpty(txtOfferPrice.Text.Trim()) ? (object)DBNull.Value : Convert.ToDecimal(txtOfferPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@ImageUrl", ImageUrl);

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
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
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
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM [plantnursery].[dbo].[Product_master] WHERE [PID]=@ProductID", con))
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
                            chkActive.Checked = Convert.ToBoolean(reader["IS_ACTIVE"]);
                            txtPrice.Text = reader["MRP"].ToString();
                            txtOfferPrice.Text = reader["OFFER_PRICE"] != DBNull.Value ? reader["OFFER_PRICE"].ToString() : string.Empty;
                            pnlAddEditProduct.Visible = true;
                            btnSave.Visible = false;
                            btnUpdate.Visible = true;
                        }
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
                    }
                }
            }
        }
        else if (e.CommandName == "DeleteProduct")
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("DELETE FROM [plantnursery].[dbo].[Product_master] WHERE [PID]=@ProductID", con))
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
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
                    }
                }
            }
        }
    }

    private void BindProductGrid()
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM [plantnursery].[dbo].[Product_master]", con))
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
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
                }
            }
        }
    }

    private void ClearForm()
    {
        lblProductID.Text = string.Empty;
        txtProductName.Text = string.Empty;
        chkActive.Checked = false;
        txtPrice.Text = string.Empty;
        txtOfferPrice.Text = string.Empty;
        fuProductImage.Attributes.Clear();
    }

    private string UploadImage()
    {
        if (fuProductImage.HasFile)
        {
            try
            {
                string filename = Path.GetFileName(fuProductImage.PostedFile.FileName);
                string filepath = "../images/" + filename;
                fuProductImage.SaveAs(Server.MapPath(filepath));
                return filepath;
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Image upload failed: {ex.Message}');", true);
            }
        }
        return string.Empty;
    }
    protected void BindCategories()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            try
            {
                conn.Open();
                string query = "SELECT [C_ID], [NAME] FROM [dbo].[Category_Master]";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        ddlCategory.DataSource = reader;
                        ddlCategory.DataTextField = "NAME";
                        ddlCategory.DataValueField = "C_ID";
                        ddlCategory.DataBind();
                        ddlCategory.Items.Insert(0, new ListItem("Select Category", "0"));
                    }
                }
            }
            catch (Exception ex)
            {
                string script = $"alert('Error: {ex.Message}');";
                ClientScript.RegisterStartupScript(this.GetType(), "LoadParentCategoriesError", script, true);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
