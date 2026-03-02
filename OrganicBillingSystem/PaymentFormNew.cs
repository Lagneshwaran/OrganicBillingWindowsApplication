using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using Font = iTextSharp.text.Font;

namespace OrganicBillingSystem
{
    public partial class PaymentFormNew : Form
    { int _billId = 0;
        
        public PaymentFormNew()
        {
            InitializeComponent();
        }

        private void PaymentFormNew_Load(object sender, EventArgs e)
        {
            LoadPendingBills();
            cmbPaymentMode.SelectedIndex = -1;
        }
            // ================= BILL LIST =================
            void LoadPendingBills()
            {
                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT BillId FROM Bills WHERE BalanceAmount > 0 ORDER BY BillId DESC", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                cmbBillNo.SelectedIndexChanged -= cmbBillNo_SelectedIndexChanged;


                    cmbBillNo.DataSource = dt;
                    cmbBillNo.DisplayMember = "BillId";
                    cmbBillNo.ValueMember = "BillId";
                    cmbBillNo.SelectedIndex = -1;
                cmbBillNo.SelectedIndexChanged += cmbBillNo_SelectedIndexChanged;
                }
            }

        private void cmbBillNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBillNo.SelectedIndex == -1)
                return;
            if (cmbBillNo.SelectedValue == null)
                return;
            if (cmbBillNo.SelectedValue is DataRowView)
                return;
            _billId = Convert.ToInt32(cmbBillNo.SelectedValue);

            
            LoadBillDetails();
            LoadPaymentHistory();
        }

        // ================= BILL DETAILS =================
        void LoadBillDetails()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                SELECT b.BillDate,b.TotalAmount,b.PaidAmount,b.BalanceAmount,
                       ISNULL(c.CustomerName,'') CustomerName
                FROM Bills b
                LEFT JOIN Customers c ON b.CustomerId=c.CustomerId
                WHERE b.BillId=@id", con);

                cmd.Parameters.AddWithValue("@id", _billId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtCustomerName.Text = dr["CustomerName"].ToString();
                    txtBillDate.Text = Convert.ToDateTime(dr["BillDate"]).ToString("dd-MM-yyyy");
                    txtTotalAmount.Text = dr["TotalAmount"].ToString();
                    txtPaidAmount.Text = dr["PaidAmount"].ToString();
                    txtBalanceAmount.Text = dr["BalanceAmount"].ToString();
                }
            }
        }

        // ================= PAYMENT HISTORY =================
        void LoadPaymentHistory()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT PaymentDate,PaymentMode,PaidAmount,ReferenceNo,Remarks FROM Payments WHERE BillId=@id",
                    con);
                da.SelectCommand.Parameters.AddWithValue("@id", _billId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPayments.DataSource = dt;
            }
        }

        // ================= SAVE PAYMENT =================
        private void btnSavePayment_Click(object sender, EventArgs e)
        {
            if (_billId == 0) { MessageBox.Show("Select bill"); return; }
            if (cmbPaymentMode.SelectedIndex == -1) { MessageBox.Show("Select mode"); return; }

            if (!decimal.TryParse(txtPayAmount.Text, out decimal pay)) { MessageBox.Show("Invalid amount"); return; }

            decimal bal = Convert.ToDecimal(txtBalanceAmount.Text);
            if (pay <= 0 || pay > bal) { MessageBox.Show("Invalid payment"); return; }

            SavePayment(pay);
        }

        void SavePayment(decimal amt)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    SqlCommand pay = new SqlCommand(@"
                    INSERT INTO Payments(BillId,PaymentMode,PaidAmount,PaymentDate,PaymentStatus,ReferenceNo,Remarks)
                    VALUES(@b,@m,@a,GETDATE(),'PAID',@r,@rm)", con, tr);

                    pay.Parameters.AddWithValue("@b", _billId);
                    pay.Parameters.AddWithValue("@m", cmbPaymentMode.Text);
                    pay.Parameters.AddWithValue("@a", amt);
                    pay.Parameters.AddWithValue("@r", txtReferenceNo.Text);
                    pay.Parameters.AddWithValue("@rm", txtRemarks.Text);
                    pay.ExecuteNonQuery();

                    decimal total = Convert.ToDecimal(txtTotalAmount.Text);
                    decimal paid = Convert.ToDecimal(txtPaidAmount.Text) + amt;
                    decimal bal = total - paid;

                    SqlCommand upd = new SqlCommand(@"
                    UPDATE Bills SET PaidAmount=@p,BalanceAmount=@b,
                    PaymentStatus=CASE WHEN @b=0 THEN 'PAID' ELSE 'PENDING' END
                    WHERE BillId=@id", con, tr);

                    upd.Parameters.AddWithValue("@p", paid);
                    upd.Parameters.AddWithValue("@b", bal);
                    upd.Parameters.AddWithValue("@id", _billId);
                    upd.ExecuteNonQuery();

                    tr.Commit();
                    MessageBox.Show("Payment Saved");

                    LoadBillDetails();
                    LoadPaymentHistory();
                    txtPayAmount.Clear();
                }
                catch
                {
                    tr.Rollback();
                    MessageBox.Show("Error saving payment");
                }
            }
        }

        // ================= REFUND (FIXED) =================
        private void btnRefund_Click(object sender, EventArgs e)
        {
            if (_billId == 0)
            {
                MessageBox.Show("Select bill first");
                return;
            }

            decimal paid = Convert.ToDecimal(txtPaidAmount.Text);

            if (paid <= 0)
            {
                MessageBox.Show("No amount available for refund");
                return;
            }

            using (RefundForm frm = new RefundForm())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.RefundAmount > paid)
                    {
                        MessageBox.Show("Refund amount cannot exceed paid amount");
                        return;
                    }

                    SaveRefund(frm.RefundAmount);
                }
            }
        }

        void SaveRefund(decimal refund)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Payments(BillId,PaymentMode,PaidAmount,PaymentDate,PaymentStatus)
                VALUES(@b,'REFUND',@a,GETDATE(),'REFUND')", con, tr);

                cmd.Parameters.AddWithValue("@b", _billId);
                cmd.Parameters.AddWithValue("@a", -refund);
                cmd.ExecuteNonQuery();

                decimal total = Convert.ToDecimal(txtTotalAmount.Text);
                decimal paid = Convert.ToDecimal(txtPaidAmount.Text) - refund;
                decimal bal = total - paid;

                SqlCommand upd = new SqlCommand(@"
                UPDATE Bills SET PaidAmount=@p,BalanceAmount=@b WHERE BillId=@id", con, tr);

                upd.Parameters.AddWithValue("@p", paid);
                upd.Parameters.AddWithValue("@b", bal);
                upd.Parameters.AddWithValue("@id", _billId);
                upd.ExecuteNonQuery();

                tr.Commit();

                LoadBillDetails();
                LoadPaymentHistory();
                MessageBox.Show("Refund Done");
            }
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (_billId == 0)
            {
                MessageBox.Show("Select bill Frist");
                return;

            }
            CreatePaymentReceiptPDF();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPayAmount.Clear();
            txtReferenceNo.Clear();
            txtRemarks.Clear();
            cmbPaymentMode.SelectedIndex = -1;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
               
        }

        void CreatePaymentReceiptPDF()
        {
            try
            {
                string folder = @"D:\OrganicBilling\Receipts";

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string filePath = folder + "\\Receipt_Bill_" + _billId + ".pdf";

                Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                Font boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);
                Font normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 11);

                // ===== TITLE =====
                doc.Add(new Paragraph("PAYMENT RECEIPT\n\n", titleFont));

                // ===== BILL DETAILS =====
                doc.Add(new Paragraph("Bill No       : " + _billId, normalFont));
                doc.Add(new Paragraph("Customer Name : " + txtCustomerName.Text, normalFont));
                doc.Add(new Paragraph("Bill Date     : " + txtBillDate.Text, normalFont));
                doc.Add(new Paragraph("\n"));

                // ===== AMOUNT DETAILS =====
                doc.Add(new Paragraph("Total Amount  : ₹ " + txtTotalAmount.Text, normalFont));
                doc.Add(new Paragraph("Paid Amount   : ₹ " + txtPaidAmount.Text, normalFont));
                doc.Add(new Paragraph("Balance       : ₹ " + txtBalanceAmount.Text, normalFont));
                doc.Add(new Paragraph("\n"));

                // ===== PAYMENT DETAILS =====
                doc.Add(new Paragraph("Payment Mode  : " + cmbPaymentMode.Text, normalFont));
                doc.Add(new Paragraph("Reference No  : " + txtReferenceNo.Text, normalFont));
                doc.Add(new Paragraph("Remarks       : " + txtRemarks.Text, normalFont));
                doc.Add(new Paragraph("\n\n"));

                doc.Add(new Paragraph("Thank you", boldFont));

                doc.Close();

                MessageBox.Show("Receipt saved successfully\n" + filePath);
                System.Diagnostics.Process.Start(filePath); // auto open PDF
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF Error : " + ex.Message);
            }
        }
    }
    }

