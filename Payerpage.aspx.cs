using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;

namespace IncomemanagementSystem
{
    public partial class Payerpage : System.Web.UI.Page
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
                    fetchPayer(crr);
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


        void fetchPayer(int PayerID)
        {
            var gh = db.Payers.Where(x => x.PayerID == PayerID).SingleOrDefault();

            txtfullname.Text = gh.PayerFullname.ToString();
            txtemail.Text = gh.PayerEmail.ToString();
            txtcontatc.Text = gh.PayerContact.ToString();

            btnsubmit.Text = "Update";
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            if (btnsubmit.Text == "Submit")
            {
                Payer org = new Payer();
                org.PayerFullname = txtfullname.Text;
                org.PayerEmail = txtemail.Text;
                org.PayerContact = txtcontatc.Text;

                var chk = (from i in db.Payers
                           where i.PayerFullname == org.PayerFullname
                           && i.PayerEmail == org.PayerEmail
                           && i.PayerContact == org.PayerContact
                           select i).ToList().SingleOrDefault();
                if (chk == null)
                {
                    db.Payers.Add(org);
                    db.SaveChanges();
                    string msg = "Payer details Added successfully";
                    Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/PayerViewPage';</script>");
                }

                else
                {
                                       Response.Write("<script language='javascript'>window.alert('Payer details  Already Exist');</script>");
                }
            }
            else if (btnsubmit.Text == "Update")
            {
                int crr = Convert.ToInt32(Page.Request.QueryString["pk"]);

               var th = (from s in db.Payers
                          where s.PayerID == crr
                          select s).ToList().SingleOrDefault();

                th.PayerFullname = txtfullname.Text;
                th.PayerEmail = txtemail.Text;
                th.PayerContact = txtcontatc.Text;


                db.SaveChanges();
                string msg = "Payer details Updated successfully";
                Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/PayerViewPage';</script>");
            }
        }
    }
}