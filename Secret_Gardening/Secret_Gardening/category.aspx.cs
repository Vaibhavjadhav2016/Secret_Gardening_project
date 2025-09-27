using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class category : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False");

    protected void Page_Load(object sender, EventArgs e)
    {
        Bind_Data();
    }

    protected void Bind_Data()
    {
        try
        {
            using (SqlCommand cmd = new SqlCommand("SELECT [C_ID],[NAME],[IMG] FROM [dbo].[Category_Master] WHERE [IS_ACTIVE]=1", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        ltrShop.Text += "<div class=\"col-md-6 col-lg-3 ftco-animate\">" +
                                            "<div class=\"product\">" +
                                                "<a href='shop.aspx?id=" + dt.Rows[i]["C_ID"].ToString() + "' class=\"img-prod\"><img class=\"img-fluid\" src='" + dt.Rows[i]["IMG"].ToString() + "' alt='Colorlib Template'>" +
                                                    "<div class=\"overlay\"></div>" +
                                                "</a>" +
                                                "<div class=\"text py-3 pb-4 px-3 text-center\">" +
                                                    "<h3><a href='shop.aspx?id=\" + dt.Rows[i][\"C_ID\"].ToString() + \"'>" + dt.Rows[i]["NAME"].ToString() + "</a></h3> " +
                                                    "<div class=\"d-flex\">" +
                                                        "<div class=\"pricing\">" +
                                                  //"<p class=\"price\"><span class=\"mr-2 price-dc\">$120.00</span><span class=\"price-sale\">$80.00</span></p>" +
                                                        "</div>" +
                                                    "</div>" +
                                                 "<div class=\"bottom-area d-flex px-3\">" +
                                                     "<div class=\"m-auto d-flex\">" +
                                                         "<a href='shop.aspx?id=\" + dt.Rows[i][\"C_ID\"].ToString() + \"' class=\"add-to-cart d-flex justify-content-center align-items-center text-center\">" +
                                                             "<span><i class=\"ion-ios-menu\"></i></span>" +
                                                         "</a>" +
                                                         "<a href='shop.aspx?id=\" + dt.Rows[i][\"C_ID\"].ToString() + \"' class=\"buy-now d-flex justify-content-center align-items-center mx-1\">" +
                                                             "<span><i class=\"ion-ios-cart\"></i></span>" +
                                                         "</a>" +
                                                        "</div>" +
                                                    "</div>" +
                                                "</div>" +
                                            "</div>" +
                                        "</div>";
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
}