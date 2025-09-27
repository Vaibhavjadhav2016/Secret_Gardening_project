using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class ADMIN_Category_Master_SG : System.Web.UI.Page
{
    string connectionString = "Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False";
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            Bind_Parent_Cat();
            LoadCategories();
        }

    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM [plantnursery].[dbo].[Category_master] WHERE [NAME] LIKE @CategoryName AND [PARENT_CID] LIKE @ParentCategory AND [IS_ACTIVE] LIKE @ActiveStatus", con);
            cmd.Parameters.AddWithValue("@CategoryName", "%" + txtCategoryName.Text.Trim() + "%");
            cmd.Parameters.AddWithValue("@ParentCategory", "%" + ddlParentCategory.SelectedValue + "%");
            cmd.Parameters.AddWithValue("@ActiveStatus", "%" + ddlActiveStatus.SelectedValue + "%");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvCategories.DataSource = dt;
            gvCategories.DataBind();
        }
    }


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO [plantnursery].[dbo].[Category_master] ([NAME], [PARENT_CID], [IS_ACTIVE],[DATE]) VALUES (@CategoryName, @ParentCategory, @ActiveStatus,@date)", con);
            cmd.Parameters.AddWithValue("@CategoryName", txtCategoryName.Text.Trim());
            if (ddlParentCategory.SelectedValue != "0")
            {
                cmd.Parameters.AddWithValue("@ParentCategory", ddlParentCategory.SelectedValue);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ParentCategory", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@ActiveStatus", ddlActiveStatus.SelectedValue);
            cmd.Parameters.AddWithValue("@date", DateTime.Now);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();



            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Category added successfully!');", true);
            LoadCategories();
        }

    }
    private void LoadCategories()
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(@"SELECT CM.[NAME],
                                                (SELECT [NAME] FROM [plantnursery].[dbo].[Category_master] WHERE [C_ID]=CM.[PARENT_CID]) AS PARENT_CAT,
                                                CM.[DATE],CM.[IS_ACTIVE]
                                                FROM [plantnursery].[dbo].[Category_master] AS CM
                                                WHERE [IS_ACTIVE]=1", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                gvCategories.DataSource = dt;
                gvCategories.DataBind();
            }
        }
    }
    public void Bind_Parent_Cat()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                ddlParentCategory.ClearSelection();
                SqlCommand cmd = new SqlCommand("SELECT [C_ID],[NAME] FROM [plantnursery].[dbo].[Category_master] WHERE [IS_ACTIVE]=1", con);
                SqlDataAdapter adpt = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adpt.Fill(dt);
                ddlParentCategory.DataTextField = "NAME";
                ddlParentCategory.DataValueField = "C_ID";
                ddlParentCategory.DataSource = dt;
                ddlParentCategory.DataBind();
                ddlParentCategory.Items.Insert(0, new ListItem("--Select Parent Category--", "0"));
            }
        }
        catch (Exception ex)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert(ex);", true);
        }
    }
}