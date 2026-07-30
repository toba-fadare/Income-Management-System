using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;

namespace IncomemanagementSystem
{
    public partial class Userviewpage : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getdata();
            }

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


        protected void getdata()
        {
            var users =( from x in db.Users
                         select new
                         {
                             x.UserID,
                             UserName = x.Firstname + " " + x.Lastname,
                                x.Email,
                                x.Role
                         }).ToList();

            if(users.Count > 0)
            {
                lblUserRecord.DataSource = users;
                lblUserRecord.DataBind();
                idbiv.Visible = true;

            }
            else
            {
                idbiv.Visible = false;
            }
        }
        protected void lblUserRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int UserID = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edt")
            {
                Response.Redirect("Userpage?pk=" + UserID);
            }

            else if (e.CommandName == "Del")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                deleteRecord(id);
            }
        }

        protected void deleteRecord(int rec)
        {
            var to = (from y in db.Users
                      where y.UserID == rec
                      select y).ToList().SingleOrDefault();

            if (to != null)
            {
                db.Users.Remove(to);
                db.SaveChanges();

            }
            getdata();
        }
    }
}