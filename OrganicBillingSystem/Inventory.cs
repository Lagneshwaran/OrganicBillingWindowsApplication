using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace OrganicBillingSystem
{
    public partial class Inventory : Form
    {
        int currentProductId = 0;
        bool isGridSelecting = false;
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DB"].ConnectionString);
        public Inventory()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
           // dgvInventory.AutoGenerateColumns = false;
            LoadProducts();
            LoadInventoryGrid();
        }
        void LoadProducts()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(
                 ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
              SELECT ProductId,ProductName FROM Products WHERE ISActive=1 ORDER BY ProductName
        ", con);


                da.Fill(dt);
            }
            cmbProduct.DataSource = dt;
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember = "ProductId";
             cmbProduct.SelectedIndex = -1;
            
        }

        private void btnSaveInventory_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Select product");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                  ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
IF EXISTS (SELECT 1 FROM Inventory WHERE ProductId=@pid)
    UPDATE Inventory 
    SET AvailableStock=@stock, LowStockLimit=@low, LastUpdated=GETDATE()
    WHERE ProductId=@pid
ELSE
    INSERT INTO Inventory(ProductId, AvailableStock, LowStockLimit)
    VALUES(@pid, @stock, @low)", con);

                cmd.Parameters.AddWithValue("@pid", cmbProduct.SelectedValue);
                cmd.Parameters.AddWithValue("@stock", txtAvailableStock.Text);
                cmd.Parameters.AddWithValue("@low", txtLowStock.Text);

                cmd.ExecuteNonQuery();
            }
            LogStockHistory(Convert.ToInt32(cmbProduct.SelectedValue), Convert.ToDecimal(txtAvailableStock.Text), "ADD", "Inventory Update");

            MessageBox.Show("Inventory saved");
            LoadInventoryGrid();
        }

        void LoadInventoryGrid()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
SELECT i.ProductId, p.ProductName, i.AvailableStock, i.LowStockLimit
FROM Inventory i
JOIN Products p ON p.ProductId = i.ProductId", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvInventory.DataSource = dt;
            }
            dgvInventory.Columns["ProductId"].Visible = false;
        }





        void LogStockHistory(int productId, decimal qty, string type, string refNo)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
INSERT INTO StockHistory(ProductId, ChangeQty, ActionType, RefNo)
VALUES(@pid,@qty,@type,@ref)", con);

                cmd.Parameters.AddWithValue("@pid", productId);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@ref", refNo);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void dgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            isGridSelecting = true;

            int pid =
               Convert.ToInt32(dgvInventory.Rows[e.RowIndex].Cells["ProductId"].Value);


            cmbProduct.SelectedValue = pid;

            txtAvailableStock.Text =
                dgvInventory.Rows[e.RowIndex].Cells["AvailableStock"].Value.ToString();

            txtLowStock.Text =
                dgvInventory.Rows[e.RowIndex].Cells["LowStockLimit"].Value.ToString();

            currentProductId = pid;
            isGridSelecting = false;
           
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isGridSelecting) return;
            
                if (cmbProduct.SelectedIndex == -1) return;

                currentProductId = Convert.ToInt32(cmbProduct.SelectedValue);

                using (SqlConnection con = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand(
                        "SELECT AvailableStock, LowStockLimit FROM Inventory WHERE ProductId=@pid",
                        con);

                    cmd.Parameters.AddWithValue("@pid", currentProductId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtAvailableStock.Text = dr["AvailableStock"].ToString();
                        txtLowStock.Text = dr["LowStockLimit"].ToString();
                    }
                    else
                    {
                        txtAvailableStock.Text = "";
                        txtLowStock.Text = "";
                    }
                }

            }
    }
}
