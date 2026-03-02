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
    public partial class AdminDashboard : Form
    {
        bool lowStockShown = false;
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductForm pf = new ProductForm();
            pf.Show();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadLowStockAlert();
           // LoadLowStockCount();
        }

        void LoadLowStockCount()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) 
FROM Inventory 
WHERE AvailableStock <= LowStockLimit", con);

                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                lblLowStock.Text = "Low Stock Items : " + count;

                btnLowStock.Visible = count > 0;
            }
        }

        void LoadLowStockAlert()
        {
            if (lowStockShown) return;

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM Inventory 
            WHERE AvailableStock <= LowStockLimit", con);

                con.Open();
                int lowStockCount = Convert.ToInt32(cmd.ExecuteScalar());

                lblLowStock.Text = "Low Stock Items: " + lowStockCount;

                if (lowStockCount > 0)
                {
                    btnLowStock.Visible = true;
                    lblLowStock.ForeColor = Color.Red;
                    lowStockShown = true;
                    LowStockForm f = new LowStockForm();
                    f.ShowDialog();
                }
                else
                {
                    btnLowStock.Visible = false;
                }
            }

        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            LowStockForm frm = new LowStockForm();
            frm.ShowDialog();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            Inventory i = new Inventory();
            i.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            ReportsForm rf = new ReportsForm();
            rf.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PaymentFormNew pf = new PaymentFormNew();
            pf.Show();

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm login = new LoginForm();
            login.Show();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            new ChangePasswordForm().ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UserForm uf = new UserForm();
            uf.Show();
        }
    }
}
