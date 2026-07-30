using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IncomemanagementSystem.Model;
namespace IncomemanagementSystem
{
    public partial class RecordIncomeTransactionPage : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fetchusers();
                fetchpayer();
                fetchsource();
                fetchpaymentmethod();

                if (Page.Request["pk"] != null)
                {
                    int transactionId = Convert.ToInt32(Page.Request.QueryString["pk"]);
                    FetchIncomeTransaction(transactionId);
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


        void FetchIncomeTransaction(int transactionId)
        {
            var transaction = db.IncomeTransactions.FirstOrDefault(t => t.TransactionID == transactionId);
            if (transaction != null)
            {
                ddlSource.SelectedValue = transaction.SourceID.ToString();
                ddlPayer.SelectedValue = transaction.PayerID.ToString();
                ddlPaymentMethod.SelectedValue = transaction.PaymentMethodID.ToString();
                ddlUser.SelectedValue = transaction.UserID.ToString();
                txtAmount.Text = transaction.Amount.ToString();
                txtTransactionDate.Text = transaction.TransactionDate?.ToString("yyyy-MM-dd");

                btnSubmit.Text = "Update Transaction";
            }
        }
        void fetchusers()
        {
            var user = db.Users.Select(x => new
            {
                x.UserID,
                UserName = x.Firstname + " " + x.Lastname
            }).ToList();
             ddlUser.DataSource = user;
            ddlUser.DataValueField = "UserID";
            ddlUser.DataTextField = "UserName";
            ddlUser.DataBind();
            ddlUser.Items.Insert(0, "Select Staff");
        }


        void fetchpayer()
        {
            var payer = db.Payers.Select(x => new
            {
                x.PayerID,
                x.PayerFullname
            }).ToList();
            ddlPayer.DataSource = payer;
            ddlPayer.DataValueField = "PayerID";
            ddlPayer.DataTextField = "PayerFullname";
            ddlPayer.DataBind();
            ddlPayer.Items.Insert(0, "Select Payer");
        }

        void fetchpaymentmethod()
        {
            var paymentmethod = db.PaymentMethods.Select(x => new
            {
                x.PaymentMethodID,
                x.Methodname
            }).ToList();
            ddlPaymentMethod.DataSource = paymentmethod;
            ddlPaymentMethod.DataValueField = "PaymentMethodID";
            ddlPaymentMethod.DataTextField = "Methodname";
            ddlPaymentMethod.DataBind();
            ddlPaymentMethod.Items.Insert(0, "Select Payment Method");
        }

        void fetchsource()
        {
            var source = db.IncomeSources.Select(x => new
            {
                x.SourceID,
                x.Sourcename
            }).ToList();
            ddlSource.DataSource = source;
            ddlSource.DataValueField = "SourceID";
            ddlSource.DataTextField = "Sourcename";
            ddlSource.DataBind();
            ddlSource.Items.Insert(0, "Select Source");
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "Save Transaction")
            {
                IncomeTransaction org = new IncomeTransaction();
                org.UserID = Convert.ToInt32(ddlUser.SelectedValue);
                org.PayerID = Convert.ToInt32(ddlPayer.SelectedValue);
                org.SourceID = Convert.ToInt32(ddlSource.SelectedValue);
                org.Amount = Convert.ToDecimal(txtAmount.Text);
                org.TransactionDate = Convert.ToDateTime(txtTransactionDate.Text);
                org.PaymentMethodID = Convert.ToInt32(ddlPaymentMethod.SelectedValue);
                var chk = (from i in db.IncomeTransactions
                           where i.PayerID == org.PayerID
                           && i.SourceID == org.SourceID
                           && i.Amount == org.Amount
                           && i.TransactionDate == org.TransactionDate
                           && i.PaymentMethodID == org.PaymentMethodID
                           && i.UserID == org.UserID
                           select i).ToList().SingleOrDefault();
                if (chk == null)
                {
                    db.IncomeTransactions.Add(org);
                    db.SaveChanges();
                    string msg = "Income Transaction details Added successfully";
                    Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/ViewIncomeTransaction';</script>");
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Income Transaction details  Already Exist');</script>");
                }
            }
            else if (btnSubmit.Text == "Update Transaction")
            {
                int crr = Convert.ToInt32(Page.Request.QueryString["pk"]);

                var th = (from s in db.IncomeTransactions
                          where s.TransactionID == crr
                          select s).ToList().SingleOrDefault();

                th.UserID = Convert.ToInt32(ddlUser.SelectedValue);
                th.PayerID = Convert.ToInt32(ddlPayer.SelectedValue);
                th.SourceID = Convert.ToInt32(ddlSource.SelectedValue);
                th.Amount = Convert.ToDecimal(txtAmount.Text);
                th.TransactionDate = Convert.ToDateTime(txtTransactionDate.Text);
                th.PaymentMethodID = Convert.ToInt32(ddlPaymentMethod.SelectedValue);

                db.SaveChanges();
                string msg = "Income Transaction details Updated successfully";
                Response.Write("<script language='javascript'>window.alert('" + msg + "');window.location='/ViewIncomeTransaction';</script>");
            }
        }
    }
}