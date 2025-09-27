using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Secret_Gardening : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["USERNAME"] != null)
        {
            menuloginreg.Visible = false;
        }
        else
        {
            menuloginreg.Visible = true;

        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        // Clear the session
        Session.Abandon();

        // Optionally, you can also clear the authentication cookie if you're using forms authentication
        if (Request.Cookies[".ASPXAUTH"] != null)
        {
            HttpCookie authCookie = new HttpCookie(".ASPXAUTH");
            authCookie.Expires = DateTime.Now.AddDays(-1);
            Response.Cookies.Add(authCookie);
        }

        // Redirect to the login page or any other page
        Response.Redirect("Login.aspx");
    }

}
