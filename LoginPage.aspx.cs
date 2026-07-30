using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;

namespace IncomemanagementSystem
{
    public partial class LoginPage : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            HttpCookie authCookie = new HttpCookie("LoginDetail");
            string email = txtemail.Text.Trim();
            string password = txtpassword.Text.Trim();

            var user = db.Users.FirstOrDefault(t => t.Email == email && t.Password == password);

            if (user != null)
            {
                authCookie.Values["UserID"] = user.UserID.ToString();
                authCookie.Values["Email"] = user.Email.ToString();
                authCookie.Values["Password"] = user.Password;
                HttpContext.Current.Response.AppendCookie(authCookie);

                string msg = "Login Sucessful";
                Response.Write("<script language='javascript'>window.alert('" + msg + "');</script>");
                Response.Redirect("/Dashboard.aspx");
            }
            else
            {
                string msg = "Incorrect Email or Password";
                Response.Write("<script language='javascript'>window.alert('" + msg + "');</script>");
            }
        }
    }
}