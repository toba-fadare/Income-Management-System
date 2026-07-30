using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;

namespace IncomemanagementSystem
{
    public partial class IncomeDetailsPage : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["pk"] != null)
                {
                    int transactionId = Convert.ToInt32(Request.QueryString["pk"]);
                    FetchDetails(transactionId);
                }
                else
                {
                    ShowError();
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

        protected void FetchDetails(int transactionId)
        {
            var transaction = (from t in db.IncomeTransactions
                               where t.TransactionID == transactionId
                               join s in db.IncomeSources on t.SourceID equals s.SourceID
                               join p in db.Payers on t.PayerID equals p.PayerID
                               join m in db.PaymentMethods on t.PaymentMethodID equals m.PaymentMethodID
                               join u in db.Users on t.UserID equals u.UserID
                               select new
                               {
                                   t.TransactionID,
                                   SourceName = s.Sourcename,
                                   PayerName = p.PayerFullname,
                                   t.Amount,
                                   t.TransactionDate,
                                   MethodName = m.Methodname,
                                   RecordedBy = u.Firstname + " " + u.Lastname
                               }).FirstOrDefault();

            if (transaction != null)
            {
                lblTransactionID.Text = transaction.TransactionID.ToString();
                lblSourceName.Text = transaction.SourceName;
                lblAmount.Text = string.Format("{0:N2}", transaction.Amount); 
                lblTransactionDate.Text = string.Format("{0:dd MMMM, yyyy}", transaction.TransactionDate); 
                lblPayerName.Text = transaction.PayerName;
                lblPaymentMethod.Text = transaction.MethodName;
                lblRecordedBy.Text = transaction.RecordedBy;
            }
            else
            {
                ShowError();
            }
        }

        private void ShowError()
        {
            detailsView.Visible = false;
            errorView.Visible = true;
        }
    }
}