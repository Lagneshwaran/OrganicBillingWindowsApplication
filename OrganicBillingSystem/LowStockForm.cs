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
    public partial class LowStockForm : Form
    {

        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DB"].ConnectionString);
        public LowStockForm()
        {
            InitializeComponent();
        }

        private void dgvLowStock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LowStockForm_Load(object sender, EventArgs e)
        {

            using (SqlConnection con = new SqlConnection(
                   ConfigurationManager.ConnectionStrings["DB"].ConnectionString))

            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                p.ProductName,
                i.AvailableStock,
                i.LowStockLimit
            FROM Inventory i
            JOIN Products p ON p.ProductId = i.ProductId
            WHERE i.AvailableStock <= i.LowStockLimit", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLowStock.DataSource = dt;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

