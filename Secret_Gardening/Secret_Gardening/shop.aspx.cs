using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class shop : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-FREDG9PR\\SQLEXPRESS03;Initial Catalog=plantnursery;Integrated Security=True;Encrypt=False");
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != null)
            {
                Bind_Data();
            }
            else
            {
                Bind_AllData();
            }
        }

    }
    public void Bind_Data()
    {
        try
        {
            string imgpath = string.Empty;
            SqlCommand cmd = new SqlCommand("SELECT [PID],[CID],[P_NAME],[MRP],[P_IMG] FROM [dbo].[Product_Master] WHERE [IS_ACTIVE]=1 AND CID=@CID", con);
            cmd.Parameters.AddWithValue("@CID", Convert.ToInt32(Request.QueryString["id"]));
            SqlDataAdapter DA = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            DA.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if(dt.Rows[i]["P_IMG"].ToString() != "" || dt.Rows[i]["P_IMG"].ToString() != string.Empty)
                    {
                        imgpath = dt.Rows[i]["P_IMG"].ToString().Substring(3);
                    }
                    else
                    {
                        imgpath = "images/1.png";
                    }
                    
                    ltrShop.Text += "<div class=\"col-md-6 col-lg-3 ftco-animate\">" +
                                             "<div class=\"product\">" +
                                                 "<a href = '#' class=\"img-prod\"><img class=\"img-fluid\" src='"+ imgpath + "' alt='Colorlib Template'>" +
                                                     "<span class=\"status\">30%</span>" +
                                                     "<div class=\"overlay\"></div>" +
                                                 "</a>" +
                                                 "<div class=\"text py-3 pb-4 px-3 text-center\">" +
                                                     "<h3><a href = '#' >"+ dt.Rows[i]["P_NAME"].ToString() +"</a></h3>" +
                                                     "<div class=\"d-flex\">" +
                                                         "<div class=\"pricing\">" +
                                                            "<p class=\"price\"><span class=\"mr-2 price-dc\"></span><span class=\"price-sale\">" + dt.Rows[i]["MRP"].ToString() + "</span></p>" +
                                                           "</div>" +
                                                      "</div>" +
                                                      "<div class=\"bottom-area d-flex px-3\">" +
                                                          "<div class=\"m-auto d-flex\">" +
                                                              "<a href = '#' class=\"add-to-cart d-flex justify-content-center align-items-center text-center\">" +
                                                                  "<span><i class=\"ion-ios-menu\"></i></span>" +
                                                              "</a>" +
                                                              "<a href='product_detail.aspx?id=" + dt.Rows[i]["CID"].ToString() + "&pid=" + dt.Rows[i]["PID"].ToString() + "' class=\"buy-now d-flex justify-content-center align-items-center mx-1\">" +
                                                                  "<span><i class=\"ion-ios-cart\"></i></span>" +
                                                              "</a>" +
                                                              "<a href = '#' class=\"heart d-flex justify-content-center align-items-center\">" +
                                                                  "<span><i class=\"ion-ios-heart\"></i></span>" +
                                                              "</a>" +
                                                             "</div>" +
                                                         "</div>" +
                                                     "</div>" +
                                             "</div>" +
                                         "</div>";

                }
            }
        }
        catch (Exception ex)
        {
        }
    }

    public void Bind_AllData()
    {
        try
        {
            string imgpath = string.Empty;
            SqlCommand cmd = new SqlCommand("SELECT [PID],[P_NAME],[MRP],[P_IMG] FROM [dbo].[Product_Master] WHERE [IS_ACTIVE]=1", con);
            SqlDataAdapter DA = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            DA.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["P_IMG"].ToString() != "" || dt.Rows[i]["P_IMG"].ToString() != string.Empty)
                    {
                        imgpath = dt.Rows[i]["P_IMG"].ToString().Substring(3);
                    }
                    else
                    {
                        imgpath = "images/1.png";
                    }

                    ltrShop.Text += "<div class=\"col-md-6 col-lg-3 ftco-animate\">" +
                                             "<div class=\"product\">" +
                                                 "<a href = '#' class=\"img-prod\"><img class=\"img-fluid\" src='" + imgpath + "' alt='Colorlib Template'>" +
                                                     "<span class=\"status\">30%</span>" +
                                                     "<div class=\"overlay\"></div>" +
                                                 "</a>" +
                                                 "<div class=\"text py-3 pb-4 px-3 text-center\">" +
                                                     "<h3><a href = '#' >" + dt.Rows[i]["P_NAME"].ToString() + "</a></h3>" +
                                                     "<div class=\"d-flex\">" +
                                                         "<div class=\"pricing\">" +
                                                            "<p class=\"price\"><span class=\"mr-2 price-dc\"></span><span class=\"price-sale\">" + dt.Rows[i]["MRP"].ToString() + "</span></p>" +
                                                           "</div>" +
                                                      "</div>" +
                                                      "<div class=\"bottom-area d-flex px-3\">" +
                                                          "<div class=\"m-auto d-flex\">" +
                                                              "<a href = '#' class=\"add-to-cart d-flex justify-content-center align-items-center text-center\">" +
                                                                  "<span><i class=\"ion-ios-menu\"></i></span>" +
                                                              "</a>" +
                                                              "<a href='product_detail.aspx?pid=" + dt.Rows[i]["PID"].ToString() + "' class=\"buy-now d-flex justify-content-center align-items-center mx-1\">" +
                                                                  "<span><i class=\"ion-ios-cart\"></i></span>" +
                                                              "</a>" +
                                                              "<a href = '#' class=\"heart d-flex justify-content-center align-items-center\">" +
                                                                  "<span><i class=\"ion-ios-heart\"></i></span>" +
                                                              "</a>" +
                                                             "</div>" +
                                                         "</div>" +
                                                     "</div>" +
                                             "</div>" +
                                         "</div>";

                }
            }
        }
        catch (Exception ex)
        {
        }
    }
}