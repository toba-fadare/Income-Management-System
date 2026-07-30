using IncomemanagementSystem.Model;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IncomemanagementSystem
{
    public partial class IncomeReport : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();
        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtStartDate.Text = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToString("yyyy-MM-dd");
                txtEndDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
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

        protected void BindReportData()
        {
            DateTime startDate = Convert.ToDateTime(txtStartDate.Text);
            DateTime endDate = Convert.ToDateTime(txtEndDate.Text).AddDays(1);

            var reportdata = ( from t in db.IncomeTransactions
                               where t.TransactionDate >= startDate && t.TransactionDate < endDate
                               join s in db.IncomeSources on t.SourceID equals s.SourceID
                               join p  in db.Payers on t.PayerID equals p.PayerID
                               join m in db.PaymentMethods on t.PaymentMethodID equals m.PaymentMethodID
                               join u in db.Users on t.UserID equals u.UserID
                               orderby t.TransactionDate
                               select new
                               {
                                   t.TransactionID,
                                   SourceName = s.Sourcename,
                                   PayerName = p.PayerFullname,
                                   t.Amount,
                                   t.TransactionDate,
                                   MethodName = m.Methodname,
                                   RecordedBy = u.Firstname + " " + u.Lastname
                               }).ToList();

            if (reportdata.Any())
            {
                lvIncomeReport.DataSource = reportdata;
                lvIncomeReport.DataBind();
                reportPanel.Visible = true;
            }
            else
            {
                reportPanel.Visible = false;
                Response.Write("<script>alert('No records found for the selected date range.');</script>");
            }
        }
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            DateTime startDate = Convert.ToDateTime(txtStartDate.Text);
            DateTime endDate = Convert.ToDateTime(txtEndDate.Text).AddDays(1);
            var dataToExport = (from t in db.IncomeTransactions
                                where t.TransactionDate >= startDate && t.TransactionDate < endDate
                                select t).ToList();

            if (dataToExport.Any())
            {
                GridView gv = new GridView();
                gv.DataSource = dataToExport.Select(t => new {
                    SourceName = t.IncomeSource.Sourcename,
                    PayerName = t.Payer.PayerFullname,
                    t.Amount,
                    t.TransactionDate,
                    MethodName = t.PaymentMethod.Methodname,
                    RecordedBy = t.User.Firstname + " " + t.User.Lastname
                }).ToList();
                gv.DataBind();

                Response.ClearContent();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment; filename=IncomeReport.xls");
                Response.ContentType = "application/ms-excel";
                Response.Charset = "";
                StringWriter sw = new StringWriter();
                HtmlTextWriter htw = new HtmlTextWriter(sw);
                gv.RenderControl(htw);
                Response.Output.Write(sw.ToString());
                Response.Flush();
                Response.End();
            }
        }

        [Obsolete]
        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            DateTime startDate = Convert.ToDateTime(txtStartDate.Text);
            DateTime endDate = Convert.ToDateTime(txtEndDate.Text).AddDays(1);
            var dataToExport = (from t in db.IncomeTransactions
                                where t.TransactionDate >= startDate && t.TransactionDate < endDate
                                select new
                                {
                                    SourceName = t.IncomeSource.Sourcename,
                                    PayerName = t.Payer.PayerFullname,
                                    t.Amount,
                                    t.TransactionDate,
                                    MethodName = t.PaymentMethod.Methodname,
                                    RecordedBy = t.User.Firstname + " " + t.User.Lastname
                                }).ToList();

            if (dataToExport.Any())
            {
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[6] {
                    new DataColumn("Source", typeof(string)),
                    new DataColumn("Payer", typeof(string)),
                    new DataColumn("Amount", typeof(decimal)),
                    new DataColumn("Date", typeof(DateTime)),
                    new DataColumn("Method", typeof(string)),
                    new DataColumn("Recorded By", typeof(string))
                });

                foreach (var item in dataToExport)
                {
                    dt.Rows.Add(item.SourceName, item.PayerName, item.Amount, item.TransactionDate, item.MethodName, item.RecordedBy);
                }

                using (StringWriter sw = new StringWriter())
                {
                    using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                    {
                        GridView gv = new GridView();
                        gv.DataSource = dt;
                        gv.DataBind();
                        gv.RenderControl(hw);

                        StringReader sr = new StringReader(sw.ToString());
                        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
                        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            PdfWriter.GetInstance(pdfDoc, memoryStream);
                            pdfDoc.Open();
                            htmlparser.Parse(sr);
                            pdfDoc.Close();
                            byte[] bytes = memoryStream.ToArray();
                            memoryStream.Close();

                            Response.Clear();
                            Response.ContentType = "application/pdf";
                            Response.AddHeader("content-disposition", "attachment;filename=IncomeReport.pdf");
                            Response.Buffer = true;
                            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
                            Response.BinaryWrite(bytes);
                            Response.End();
                        }
                    }
                }
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Confirms that an HtmlForm control is rendered for the specified ASP.NET server control at run time. */
        }

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            BindReportData();
        }
    }
}