using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;
namespace IncomemanagementSystem
{
    public partial class Paymentmethodpage : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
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
            var method = (from i in db.PaymentMethods
                          select new
                          {
                              i.PaymentMethodID,
                              PaymentType = i.Methodname
                          }).ToList();

            if(method.Count > 0)
            {
                lblpaymentmethod.DataSource = method;
                lblpaymentmethod.DataBind();
                Iddiv.Visible = true;
            }

            else 
            {   
                Iddiv.Visible = false;
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            PaymentMethod org = new PaymentMethod();
            org.Methodname = txtmethod.Text;
            
            var chk = (from i in db.PaymentMethods where i.Methodname == org.Methodname select i).ToList().SingleOrDefault();

            if(chk == null)
            {
                db.PaymentMethods.Add(org);
                db.SaveChanges();
                string msg = "Payment Method Added successfully";
                Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/Paymentmethodpage';</script>");
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Payment Method Already Exist');</script>");
            }
        }

        protected void lblpaymentmethod_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "Del")
            {
                int Id = Convert.ToInt32(e.CommandArgument);
                deleteRecord(Id);
            }
        }

        protected void deleteRecord(int rec)
        {
            var to = (from y in db.PaymentMethods
                      where y.PaymentMethodID == rec
                      select y).ToList().SingleOrDefault();

            if (to != null)
            {
                db.PaymentMethods.Remove(to);
                db.SaveChanges();
                getdata();

            }
        }
    }
}