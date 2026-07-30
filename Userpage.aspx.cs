using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;
namespace IncomemanagementSystem
{
    public partial class Userpage : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Page.Request["pk"] != null)
                {
                    int crr = Convert.ToInt32(Page.Request.QueryString["pk"]);
                    fetchUsers(crr);
                }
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

        void fetchUsers(int UserID)
        {
            var gh = db.Users.Where(x => x.UserID == UserID).SingleOrDefault();

            txtfirstname.Text = gh.Firstname.ToString();
            txtlastname.Text = gh.Lastname.ToString();
            txtemail.Text = gh.Email.ToString();
            txtpassword.Text = gh.Password.ToString();
            txtrole.Text = gh.Role.ToString();
            btnsubmit.Text = "Update";
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            if(btnsubmit.Text== "Register") 
            {
                User org = new User();
                org.Firstname = txtfirstname.Text;
                org.Lastname = txtlastname.Text;
                org.Email = txtemail.Text;
                org.Password = txtpassword.Text;
                org.Role = txtrole.Text;

                var chk = (from i in db.Users where i.Firstname == org.Firstname
                           && i.Lastname == org.Lastname
                           && i.Email == org.Email
                           && i.Password == org.Password
                           && i.Role == org.Role select i).ToList().SingleOrDefault();

                if(chk == null)
                {
                    db.Users.Add(org);
                    db.SaveChanges();

                    string msg = "User Registered successfully";
                    Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/Userviewpage';</script>");
                }

                else
                {
                    Response.Write("<script language='javascript'>window.alert('User Already Exist');</script>");
                }
            }
            else if(btnsubmit.Text== "Update")
            {
                int crr = Convert.ToInt32(Page.Request.QueryString["pk"]);

                var th = (from s in db.Users 
                          where s.UserID == crr select s).ToList().SingleOrDefault();

                th.Firstname = txtfirstname.Text;
                th.Lastname = txtlastname.Text;
                th.Email = txtemail.Text;
                th.Password = txtpassword.Text;
                th.Role = txtrole.Text;

                db.SaveChanges();

                string msg = "User Updated successfully";
                Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/Userviewpage';</script>");
            }
        }
    }
}