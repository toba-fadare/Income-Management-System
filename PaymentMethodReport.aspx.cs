using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;

namespace IncomemanagementSystem
{
    public partial class PaymentMethodReport : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                GetPaymentMethodSummary();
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

        protected  void GetPaymentMethodSummary()
        {
            var summary = db.IncomeTransactions
                            .GroupBy(t => t.PaymentMethod.Methodname)
                            .Select(g => new
                            {
                                MethodName = g.Key,
                                TotalAmount = g.Sum(t => t.Amount)
                            })
                            .OrderByDescending(s => s.TotalAmount)
                            .ToList();

            lvPaymentMethodSummary.DataSource = summary;
            lvPaymentMethodSummary.DataBind();
        }
    }
}
