using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;
namespace IncomemanagementSystem
{
    public partial class ViewIncomeTransaction : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getData();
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

        protected void getData()
        {
            var transaction = (from i in db.IncomeTransactions
                              select new
                              {
                                  i.TransactionID,
                                  SourceName = i.IncomeSource.Sourcename,
                                  Amount = i.Amount
                              }).ToList();

            if(transaction.Count() > 0)
            {
                lblIncomeRecord.DataSource = transaction;
                lblIncomeRecord.DataBind();
                idbiv.Visible = true;
            }
            else
            {
               idbiv.Visible = false;
            }
        }
        protected void lblIncomeRecord_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int transactionId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Edt")
            {
                Response.Redirect("RecordIncomeTransactionPage.aspx?pk=" + transactionId);
            }
            else if (e.CommandName == "Del")
            {
                DeleteRecord(transactionId);
            }
            else if (e.CommandName == "Viw")
            {
                Response.Redirect("IncomeDetailsPage.aspx?pk=" + transactionId);
            }
        }

        protected void DeleteRecord(int transactionId)
        {
            var transactionToDelete = db.IncomeTransactions.FirstOrDefault(t => t.TransactionID == transactionId);
            if (transactionToDelete != null)
            {
                db.IncomeTransactions.Remove(transactionToDelete);
                db.SaveChanges();
            }
            getData(); 
        }
    }
}