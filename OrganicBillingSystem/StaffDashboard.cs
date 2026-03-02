using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrganicBillingSystem
{
    public partial class StaffDashboard : Form
    {

        public StaffDashboard()
        {
            InitializeComponent();

        }

        private void btnNewBill_Click(object sender, EventArgs e)
        {
            BillForm bf = new BillForm();
            bf.Show();
        }

        private void StaffDashboard_Load(object sender, EventArgs e)
        {
            
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DeliveryForm df = new DeliveryForm();
            df.Show();
        }


        private void btnClose_Click(object sender,EventArgs e)
        {
            Application.Exit();

        }

                       

        private void lblSalesVal_Click(object sender, EventArgs e)
        {

        }

        private void btnChangePassword_Click_1(object sender, EventArgs e)
        {
            new ChangePasswordForm().ShowDialog();
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {

            this.Hide();
            LoginForm login = new LoginForm();
            login.Show();
        }

        private void lblDeliveryVal_Click(object sender, EventArgs e)
        {

        }

        void LoadTodayDashboard()
        {
            using (SqlConnection con = new SqlConnection(
                   ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                // 1️⃣ Today Total Bills
                SqlCommand cmdBills = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM Bills
            WHERE CAST(BillDate AS DATE) = CAST(GETDATE() AS DATE)
              AND BillStatus = 'COMPLETED'", con);

                lblSalesVal.Text = cmdBills.ExecuteScalar().ToString();


                // 2️⃣ Today Total Delivery
                SqlCommand cmdDelivery = new SqlCommand(@"
            SELECT COUNT(*)
FROM Deliveries
WHERE CAST(DeliveryDate AS DATE) = CAST(GETDATE() AS DATE)
  AND DeliveryStatus = 'DELIVERED';", con);

                lblDeliveryVal.Text = cmdDelivery.ExecuteScalar().ToString();


                // 3️⃣ Today Sales
                SqlCommand cmdSales = new SqlCommand(@"
            SELECT ISNULL(SUM(TotalAmount), 0)
            FROM Bills
            WHERE CAST(BillDate AS DATE) = CAST(GETDATE() AS DATE)
              AND PaymentStatus = 'PAID'", con);

                decimal todaySales = Convert.ToDecimal(cmdSales.ExecuteScalar());
                lblTodayVal.Text = "₹ " + todaySales.ToString("N2");
            }
        }

        private void StaffDashboard_Load_1(object sender, EventArgs e)
        {
            LoadTodayDashboard();
          ;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTodayDashboard();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            LoadTodayDashboard();
        }
    }
}
