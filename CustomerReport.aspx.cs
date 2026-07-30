using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;
namespace IncomemanagementSystem
{
    public partial class CustomerReport : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                LoadCustomerData();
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

        protected void LoadCustomerData()
        {
            var summary = db.IncomeTransactions
                            .GroupBy(t => t.Payer.PayerFullname)
                            .Select(g => new
                            {
                                PayerName = g.Key,
                                TotalAmount = g.Sum(t => t.Amount)
                            })
                            .OrderByDescending(s => s.TotalAmount)
                            .ToList();

            lvPayerSummary.DataSource = summary;
            lvPayerSummary.DataBind();
        }
    }
}