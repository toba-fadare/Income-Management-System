using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;

namespace IncomemanagementSystem
{
    public partial class Incomesourcepage : System.Web.UI.Page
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

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            IncomeSource org = new IncomeSource();
            org.Sourcename = txtcategory.Text;
            org.Description = txtdescription.Text;

            var chk = (from i in db.IncomeSources where i.Sourcename == org.Sourcename
                       && i.Description == org.Description 
                       select i).ToList().SingleOrDefault();

            if (chk == null)
            {
                db.IncomeSources.Add(org);
                db.SaveChanges();

                string msg = "Income Source Added successfully";
                Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/Incomesourcepage';</script>");
            }

            else
            {
                               Response.Write("<script language='javascript'>window.alert('Income Source Already Exist');</script>");

            }
        }

        protected void getdata()
        {
            var category = (from i in db.IncomeSources
                            select new
                            {
                                i.SourceID,
                                Category = i.Sourcename,
                                i.Description
                            }).ToList();

            if (category.Count > 0)
            {
                lblcategory.DataSource = category;
                lblcategory.DataBind();
                Iddiv.Visible = true;
            }
            else
            {
                Iddiv.Visible = false;
            }
        }

        protected void lblcategory_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "Del")
            {
                int Id = Convert.ToInt32(e.CommandArgument);
                deleteRecord(Id);
            }
        }

        protected void deleteRecord(int rec)
        {
            var to = (from y in db.IncomeSources
                      where y.SourceID == rec
                      select y).ToList().SingleOrDefault();

            if (to != null)
            {
                db.IncomeSources.Remove(to);
                db.SaveChanges();
                getdata();

            }
        }
    }
}