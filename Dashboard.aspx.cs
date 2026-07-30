using IncomemanagementSystem.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace IncomemanagementSystem
{
    public partial class Dashboard : System.Web.UI.Page
    {
        INCMSEntities db = new INCMSEntities();

        HttpCookie inst = HttpContext.Current.Request.Cookies["LoginDetail"];
        private int UserID;

        // Public properties to hold data for the front-end stat cards
        public string TotalIncome { get; set; }
        public string TotalTransactions { get; set; }
        public string TotalSources { get; set; }
        public string TotalPayers { get; set; }

        // Public property to hold JSON data for the chart
        public string ChtDataJson { get; private set; }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStatCards();
                LoadChartData();
                LoadRecentIncome();
                LoadTopPayers();
                LoadTopSources();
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

        protected void LoadStatCards()
        {
            var transactions = db.IncomeTransactions.AsQueryable();

            decimal totalIncomeAmount = (decimal)(transactions.Any() ? transactions.Sum(t => t.Amount) : 0);
            int totalTransactionCount = transactions.Count();
            int totalSourceCount = db.IncomeSources.Count();
            int totalPayerCount = db.Payers.Count();

            TotalIncome = totalIncomeAmount.ToString();
            TotalTransactions = totalTransactionCount.ToString();
            TotalSources = totalSourceCount.ToString();
            TotalPayers = totalPayerCount.ToString();
        }

        protected void LoadRecentIncome()
        {
            var recentIncome = (from t in db.IncomeTransactions
                                join s in db.IncomeSources on t.SourceID equals s.SourceID
                                join p in db.Payers on t.PayerID equals p.PayerID
                                orderby t.TransactionDate descending, t.TransactionID descending
                                select new
                                {
                                    SourceName = s.Sourcename,
                                    PayerName = p.PayerFullname,
                                    t.Amount,
                                    t.TransactionDate
                                }).Take(5).ToList();

            lvRecentIncome.DataSource = recentIncome;
            lvRecentIncome.DataBind();
        }

        protected void LoadTopPayers()
        {
            var topPayers = db.IncomeTransactions
                .GroupBy(t => t.Payer.PayerFullname)
                .Select(g => new
                {
                    PayerName = g.Key,
                    TotalAmount = g.Sum(t => t.Amount)
                })
                .OrderByDescending(x => x.TotalAmount)
                .Take(5).ToList();

            lvTopPayers.DataSource = topPayers;
            lvTopPayers.DataBind();
        }

        protected void LoadTopSources()
        {
            var topSources = db.IncomeTransactions
                .GroupBy(t => t.IncomeSource.Sourcename)
                .Select(g => new
                {
                    SourceName = g.Key,
                    TotalAmount = g.Sum(t => t.Amount)
                })
                .OrderByDescending(x => x.TotalAmount)
                .Take(5).ToList();

            lvTopSources.DataSource = topSources;
            lvTopSources.DataBind();
        }

        protected void LoadChartData()
        {
            var data = new List<object>();

            string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            string query = @"
SELECT 
    s.Sourcename AS SourceName,
    ISNULL(SUM(t.Amount), 0) AS TotalIncome
FROM 
    IncomeSource s
LEFT JOIN 
    IncomeTransaction t ON s.SourceID = t.SourceID
GROUP BY 
    s.Sourcename
ORDER BY 
    s.Sourcename ASC";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // --- This is the corrected part ---
                    // Read the columns that match your SQL query and JavaScript
                    data.Add(new
                    {
                        SourceName = reader["SourceName"].ToString(),
                        TotalIncome = Convert.ToDecimal(reader["TotalIncome"])
                    });
                    // --- End of correction ---
                }
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ChtDataJson = serializer.Serialize(data);
        }
    }
}