using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrganicBillingSystem
{
    public partial class HoldBillsForm : Form
    {
        public HoldBillsForm()
        {
            InitializeComponent();
        }

        private void HoldBillsForm_Load(object sender, EventArgs e)
        {

            using (SqlConnection con = new SqlConnection(
     ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
        SELECT BillId, BillDate, TotalAmount, PaymentStatus
        FROM Bills
        WHERE BillStatus = 'HOLD'
        ORDER BY BillDate DESC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvHoldBills.AutoGenerateColumns = true;
                dgvHoldBills.DataSource = dt;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        void LoadHoldBills()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                b.BillId,
                ISNULL(c.CustomerName, 'Guest') AS CustomerName,
                ISNULL(c.Mobile, '-') AS Mobile,
                b.TotalAmount,
                b.BillDate,
                b.PaymentStatus
            FROM Bills b
            LEFT JOIN Customers c ON b.CustomerId = c.CustomerId
            WHERE b.BillStatus = 'HOLD'
            ORDER BY b.BillDate DESC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvHoldBills.AutoGenerateColumns = true;
                dgvHoldBills.DataSource = dt;
            }
        }


    }
}
    

