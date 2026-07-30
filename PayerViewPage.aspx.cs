using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;

namespace IncomemanagementSystem
{
    public partial class PayerViewPage : System.Web.UI.Page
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
            var payers = (from x in db.Payers
                          select new
                          {
                              x.PayerID,
                              CustomerName = x.PayerFullname,
                              Email = x.PayerEmail,
                              Contact = x.PayerContact
                          }).ToList();
            if(payers.Count > 0)
            {
                lblCustomerRecord.DataSource = payers;
                lblCustomerRecord.DataBind();
                idbiv.Visible = true;
            }
            else
            {
                idbiv.Visible = false;
            }
        }

        protected void lblCustomerRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int PayerID = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "Edt")
            {
                Response.Redirect("Payerpage?pk=" + PayerID);
            }

            else if (e.CommandName == "Del")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                deleteRecord(id);
            }
        }

        protected void deleteRecord(int rec)
        {
            var to = (from y in db.Payers
                      where y.PayerID == rec
                      select y).ToList().SingleOrDefault();

            if (to != null)
            {
                db.Payers.Remove(to);
                db.SaveChanges();

            }
            getdata();
        }
    }
}