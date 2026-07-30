using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;



namespace IncomemanagementSystem
{
    public partial class SiteMaster : MasterPage
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (inst != null)
            {
                if (inst.Values["UserID"] != null)
                    UserID = Convert.ToInt32(inst.Values["UserID"]);
            }
            else
            {
                Response.Redirect("/LoginPage");
            }
        }

        protected void btn_logout_ServerClick(object sender, EventArgs e)
        {
            HttpCookie authCookie = Request.Cookies["LoginDetail"];
            if (authCookie != null)
            {
                authCookie.Expires = DateTime.UtcNow.AddMinutes(-1);
                Response.Cookies.Add(authCookie);
                Response.Redirect("/LoginPage");
            }
        }
    }
}