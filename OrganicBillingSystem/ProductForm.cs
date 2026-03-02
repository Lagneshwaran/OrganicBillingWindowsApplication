using OrganicBillingSystem;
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
    public partial class ProductForm : Form
    {
        bool isEditMode = false;

        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            cmbUnit.Items.Clear();
            cmbUnit.Items.AddRange(new object[]
            {
                "KG","GRAM","LITER","ML","PIECE","PACK","BUNDLE"
            });
            cmbUnit.SelectedIndex = 0;

            LoadProducts();
        }

        void LoadProducts()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT * FROM Products WHERE IsActive=1", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProducts.DataSource = dt;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
         
            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                string.IsNullOrWhiteSpace(txtBarcode.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtUnitQty.Text))
            {
                MessageBox.Show("Fill all required fields");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !decimal.TryParse(txtUnitQty.Text, out decimal qty))
            {
                MessageBox.Show("Invalid Price or Quantity");
                return;
            }

            decimal gst = 0;
            if (!string.IsNullOrWhiteSpace(txtGstPercent.Text))
                decimal.TryParse(txtGstPercent.Text, out gst);

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                if (isEditMode)
                {
                    SqlCommand cmd = new SqlCommand(
                        @"UPDATE Products 
                  SET ProductName=@name,
                      Barcode=@barcode,
                      Unit=@unit,
                      UnitQuantity=@qty,
                      Price=@price,
                      GstPercent=@gst
                  WHERE Barcode=@oldBarcode", con);

                    cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@barcode", txtBarcode.Text.Trim());
                    cmd.Parameters.AddWithValue("@unit", cmbUnit.Text);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@gst", gst);
                    cmd.Parameters.AddWithValue("@oldBarcode", txtBarcode.Tag.ToString());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Updated Successfully");
                }
                else
                {
                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Products WHERE Barcode=@b", con);

                    check.Parameters.AddWithValue("@b", txtBarcode.Text.Trim());

                    if ((int)check.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Barcode already exists");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO Products
                (ProductName,Barcode,Unit,UnitQuantity,Price,GstPercent,IsActive)
                VALUES (@name,@barcode,@unit,@qty,@price,@gst,1)", con);

                    cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@barcode", txtBarcode.Text.Trim());
                    cmd.Parameters.AddWithValue("@unit", cmbUnit.Text);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@gst", gst);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product Saved Successfully");
                }
            }

            ClearFields();
            LoadProducts();
        }
        

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtProductName.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();
                txtPrice.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["Price"].Value.ToString();
                txtBarcode.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["Barcode"].Value.ToString();
                txtUnitQty.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["UnitQuantity"].Value.ToString();
                cmbUnit.Text =
                    dgvProducts.Rows[e.RowIndex].Cells["Unit"].Value.ToString();
                txtGstPercent.Text = dgvProducts.Rows[e.RowIndex].Cells["GstPercent"].Value.ToString();

                txtBarcode.Tag = txtBarcode.Text;
                isEditMode = true;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtBarcode.Text == "")
            {
                MessageBox.Show("Select product first");
                return;
            }

            if (MessageBox.Show("Delete this product?",
                "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Products SET ISACTIVE=0 WHERE Barcode=@b", con);
                cmd.Parameters.AddWithValue("@b", txtBarcode.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Product Deleted Successfully");
            ClearFields();
            LoadProducts();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        void ClearFields()
        {
            txtProductName.Clear();
            txtPrice.Clear();
            txtBarcode.Clear();
            txtUnitQty.Clear();
            cmbUnit.SelectedIndex = 0;
            isEditMode = false;
            txtGstPercent.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
          
        }



        private void txtBarcode_TextChanged(object sender,EventArgs e)
        {

        }
        private void cmbUnit_SelectedIndexChanged(object sender,EventArgs e)
        {

            txtPrice.Enabled = true;
            txtUnitQty.Enabled = true;
        }
        

        private void txtUnitQty_TextChanged(object sender,EventArgs e)
        {

        }

        
        

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }
    }
    }


