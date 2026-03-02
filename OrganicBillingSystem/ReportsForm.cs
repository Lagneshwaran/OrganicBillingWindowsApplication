using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace OrganicBillingSystem
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        void DrawProfitChart(DataTable dt)
        {
            ChartReport.Series.Clear();
            ChartReport.ChartAreas.Clear();

            ChartArea area = new ChartArea("Main");
            ChartReport.ChartAreas.Add(area);

            Series sales = new Series("Sales");
            Series cost = new Series("Cost");
            Series profit = new Series("Profit");

            sales.ChartType = SeriesChartType.Column;
            cost.ChartType = SeriesChartType.Column;
            profit.ChartType = SeriesChartType.Line;

            foreach (DataRow row in dt.Rows)
            {
                string date = Convert.ToDateTime(row["SaleDate"])
                                .ToString("dd-MMM");

                sales.Points.AddXY(date, Convert.ToDecimal(row["TotalSales"]));
                cost.Points.AddXY(date, Convert.ToDecimal(row["TotalCost"]));
                profit.Points.AddXY(date, Convert.ToDecimal(row["Profit"]));
            }

            ChartReport.Series.Add(sales);
            ChartReport.Series.Add(cost);
            ChartReport.Series.Add(profit);
        }

        // ===========================
        // SHOW DETAILS BUTTON
        // ===========================
        private void btnLoad_Click(object sender, EventArgs e)
            {
                ChartReport.Series.Clear();
                ChartReport.ChartAreas.Clear();

                switch (cmbReportType.Text)
                {
                    case "Daily Sales":
                        LoadDailySales();
                        break;

                    case "Monthly Sales":
                        LoadMonthlySales();
                        break;

                    case "Total Bills":
                        LoadTotalBills();
                        break;

                    case "Highest Selling Product (Daily)":
                        LoadHighestProductDaily();
                        break;

                    case "Highest Selling Product (Monthly)":
                        LoadHighestProductMonthly();
                        break;

                    case "Products Not Sold":
                        LoadNotSoldProducts();
                        break;

                    case "Payment Wise Sales":
                    LoadPaymentWiseSales();
                    break;

                    case "Delivery Status Report":
                    LoadDeliveryStatusReport();
                    break;

                    case "Profit Report":
                    LoadProfitReport();
                    break;
                  

                    default:
                        MessageBox.Show("Select Report Type");
                        break;
                }
            }

        void LoadProfitReport()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                CAST(b.BillDate AS DATE) AS SaleDate,
                SUM(bi.Amount) AS TotalSales,
                SUM(bi.Quantity * p.Price) AS TotalCost,
                SUM(bi.Amount - (bi.Quantity * p.Price)) AS Profit
            FROM BillItems bi
            INNER JOIN Bills b ON bi.BillId = b.BillId
            INNER JOIN Products p ON bi.ProductId = p.ProductId
            WHERE CAST(b.BillDate AS DATE) BETWEEN @from AND @to
            GROUP BY CAST(b.BillDate AS DATE)
            ORDER BY SaleDate", con);

                da.SelectCommand.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@to", dtTo.Value.Date);

                da.Fill(dt);
            }

            dgvReport.DataSource = dt;
            lblSummary.Text = "Profit Report";

            DrawProfitChart(dt);
        }

        void LoadDeliveryStatusReport()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                d.DeliveryStatus,
                COUNT(d.DeliveryId) AS TotalDeliveries,
                ISNULL(SUM(b.TotalAmount), 0) AS TotalAmount
            FROM Deliveries d
            INNER JOIN Bills b ON d.BillId = b.BillId
            WHERE CAST(b.BillDate AS DATE) BETWEEN @from AND @to
            GROUP BY d.DeliveryStatus
            ORDER BY d.DeliveryStatus", con);

                da.SelectCommand.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@to", dtTo.Value.Date);

                da.Fill(dt);
            }

            // 🔹 GRID
            dgvReport.DataSource = dt;
            lblSummary.Text = "Delivery Status Report";

            // 🔹 CHART (SYNC WITH GRID)
            DrawChart(
                dt,
                "DeliveryStatus",   // X-axis
                "TotalDeliveries",  // Y-axis
                SeriesChartType.Column,
                "Delivery Count"
            );
        }
        void LoadPaymentWiseSales()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                PaymentMode,
                COUNT(BillId) AS TotalBills,
                SUM(TotalAmount) AS TotalAmount
            FROM Bills
            WHERE CAST(BillDate AS DATE) BETWEEN @from AND @to
            GROUP BY PaymentMode
            ORDER BY PaymentMode", con);

                da.SelectCommand.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@to", dtTo.Value.Date);

                da.Fill(dt);
            }

            // 🔹 GRID
            dgvReport.DataSource = dt;
            lblSummary.Text = "Payment Wise Sales Report";

            // 🔹 CHART (SYNC WITH GRID)
            DrawChart(
                dt,
                "PaymentMode",     // X axis
                "TotalAmount",     // Y axis
                SeriesChartType.Column,
                "Payment Wise Amount"
            );
        }
        // ===========================
        // DAILY SALES
        // ===========================
        void LoadDailySales()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT 
                        CAST(BillDate AS DATE) AS SaleDate,
                        SUM(TotalAmount) AS TotalSales
                    FROM Bills
                    WHERE CAST(BillDate AS DATE) BETWEEN @from AND @to
                    GROUP BY CAST(BillDate AS DATE)
                    ORDER BY SaleDate", con);

                    da.SelectCommand.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                    da.SelectCommand.Parameters.AddWithValue("@to", dtTo.Value.Date);

                    da.Fill(dt);
                }

                dgvReport.DataSource = dt;
                lblSummary.Text = "Daily Sales Report";

                DrawChart(dt, "SaleDate", "TotalSales", SeriesChartType.Column, "Daily Sales");
            }

            // ===========================
            // MONTHLY SALES
            // ===========================
            void LoadMonthlySales()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT 
                        FORMAT(BillDate,'yyyy-MM') AS Month,
                        SUM(TotalAmount) AS TotalSales
                    FROM Bills
                    GROUP BY FORMAT(BillDate,'yyyy-MM')
                    ORDER BY Month", con);

                    da.Fill(dt);
                }

                dgvReport.DataSource = dt;
                lblSummary.Text = "Monthly Sales Report";

                DrawChart(dt, "Month", "TotalSales", SeriesChartType.Column, "Monthly Sales");
            }

            // ===========================
            // TOTAL BILLS
            // ===========================
            void LoadTotalBills()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT COUNT(*) AS TotalBills, SUM(TotalAmount) AS TotalSales FROM Bills", con);

                    da.Fill(dt);
                }

                dgvReport.DataSource = dt;
                lblSummary.Text = "Total Bills Summary";
            }

            // ===========================
            // HIGHEST PRODUCT DAILY
            // ===========================
            void LoadHighestProductDaily()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT 
                        P.ProductName,
                        SUM(BI.Quantity) AS TotalQty
                    FROM BillItems BI
                    JOIN Products P ON BI.ProductId = P.ProductId
                    JOIN Bills B ON BI.BillId = B.BillId
                    WHERE CAST(B.BillDate AS DATE) = @date
                    GROUP BY P.ProductName
                    ORDER BY TotalQty DESC", con);

                    da.SelectCommand.Parameters.AddWithValue("@date", dtFrom.Value.Date);
                    da.Fill(dt);
                }

                dgvReport.DataSource = dt;
                lblSummary.Text = "Highest Selling Product (Daily)";

                DrawChart(dt, "ProductName", "TotalQty", SeriesChartType.Pie, "Top Products");
            }

            // ===========================
            // HIGHEST PRODUCT MONTHLY
            // ===========================
            void LoadHighestProductMonthly()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT 
                        P.ProductName,
                        SUM(BI.Quantity) AS TotalQty
                    FROM BillItems BI
                    JOIN Products P ON BI.ProductId = P.ProductId
                    JOIN Bills B ON BI.BillId = B.BillId
                    WHERE MONTH(B.BillDate) = @m AND YEAR(B.BillDate) = @y
                    GROUP BY P.ProductName
                    ORDER BY TotalQty DESC", con);

                    da.SelectCommand.Parameters.AddWithValue("@m", dtFrom.Value.Month);
                    da.SelectCommand.Parameters.AddWithValue("@y", dtFrom.Value.Year);

                    da.Fill(dt);
                }

                dgvReport.DataSource = dt;
                lblSummary.Text = "Highest Selling Product (Monthly)";

                DrawChart(dt, "ProductName", "TotalQty", SeriesChartType.Pie, "Top Products");
            }

            // ===========================
            // NOT SOLD PRODUCTS
            // ===========================
            void LoadNotSoldProducts()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT ProductName
                    FROM Products
                    WHERE ProductId NOT IN (SELECT DISTINCT ProductId FROM BillItems)", con);

                    da.Fill(dt);
                }

                dgvReport.DataSource = dt;
                lblSummary.Text = "Products Not Sold";
            }

            // ===========================
            // CENTRAL CHART METHOD (KEY)
            // ===========================
            void DrawChart(
                DataTable dt,
                string xField,
                string yField,
                SeriesChartType chartType,
                string seriesName)
            {
                if (dt.Rows.Count == 0) return;

                ChartReport.Series.Clear();
                ChartReport.ChartAreas.Clear();

                ChartReport.ChartAreas.Add(new ChartArea("Main"));

                Series s = new Series(seriesName);
                s.ChartType = chartType;

                foreach (DataRow row in dt.Rows)
                {
                    s.Points.AddXY(row[xField].ToString(),
                                   Convert.ToDecimal(row[yField]));
                }

                ChartReport.Series.Add(s);
            }

            // ===========================
            // EXPORT PDF
            // ===========================
            private void btnExportPDF_Click(object sender, EventArgs e)
            {
                try
                {
                    string folder = @"C:\Reports";
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string filePath = folder + "\\Report_" +
                        DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".pdf";

                    Document doc = new Document(PageSize.A4);
                    PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                    doc.Open();

                    doc.Add(new Paragraph(lblSummary.Text));
                    doc.Add(new Paragraph("Generated on: " + DateTime.Now));
                    doc.Add(new Paragraph(" "));

                    PdfPTable table = new PdfPTable(dgvReport.Columns.Count);

                    foreach (DataGridViewColumn col in dgvReport.Columns)
                        table.AddCell(col.HeaderText);

                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (row.IsNewRow) continue;
                        foreach (DataGridViewCell cell in row.Cells)
                            table.AddCell(cell.Value?.ToString());
                    }

                    doc.Add(table);
                    doc.Close();

                    MessageBox.Show("PDF Exported\n" + filePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            // ===========================
            // EXPORT EXCEL (CSV)
            // ===========================
            private void btnExportExcel_Click(object sender, EventArgs e)
            {
                try
                {
                    string folder = @"C:\Reports";
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string filePath = folder + "\\Report_" +
                        DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".csv";

                    using (StreamWriter sw = new StreamWriter(filePath))
                    {
                        for (int i = 0; i < dgvReport.Columns.Count; i++)
                        {
                            sw.Write(dgvReport.Columns[i].HeaderText);
                            if (i < dgvReport.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();

                        foreach (DataGridViewRow row in dgvReport.Rows)
                        {
                            if (row.IsNewRow) continue;
                            for (int i = 0; i < dgvReport.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value);
                                if (i < dgvReport.Columns.Count - 1)
                                    sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }

                    MessageBox.Show("Excel Exported\n" + filePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }



        public void ReportsForm_Load(object sender,EventArgs e)
        {
            cmbReportType.Items.Clear();

            cmbReportType.Items.Add("Daily Sales");
            cmbReportType.Items.Add("Monthly Sales");
            cmbReportType.Items.Add("Total Bills");
            cmbReportType.Items.Add("Highest Selling Product (Daily)");
            cmbReportType.Items.Add("Highest Selling Product (Monthly)");
            cmbReportType.Items.Add("Payment Wise Sales");
            cmbReportType.Items.Add("Delivery Status Report");
            cmbReportType.Items.Add("Products Not Sold");
            cmbReportType.Items.Add("Profit Report");


        }








        }
    }



