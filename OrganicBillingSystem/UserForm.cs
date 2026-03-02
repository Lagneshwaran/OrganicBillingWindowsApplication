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
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void LoadUserCounts()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                SqlCommand cmdTotal = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE IsActive=1", con);

                SqlCommand cmdAdmin = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Role='Admin' AND IsActive=1", con);

                SqlCommand cmdStaff = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Role='Staff' AND IsActive=1", con);

                lblTotalUsers.Text = "Total Users: " +
                    cmdTotal.ExecuteScalar().ToString();

                lblAdminCount.Text = "Admin: " +
                    cmdAdmin.ExecuteScalar().ToString();

                lblStaffCount.Text = "Staff: " +
                    cmdStaff.ExecuteScalar().ToString();
            }
        }

        private void LoadUsers()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT UserId, Username,Password, Role, IsActive FROM Users",
                    con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvUsers.DataSource = dt;
            }
        }
        private void UserForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadUserCounts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
        
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select user to delete");
                return;
            }

            int userId = Convert.ToInt32(
                dgvUsers.SelectedRows[0].Cells["UserId"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure to delete this user?",
                "Confirm",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Users WHERE UserId=@id", con);

                cmd.Parameters.AddWithValue("@id", userId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User deleted successfully");

            LoadUsers(); // refresh grid
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
         
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select user to edit");
                return;
            }

            int userId = Convert.ToInt32(
                dgvUsers.SelectedRows[0].Cells["UserId"].Value);

            string username = dgvUsers.SelectedRows[0]
                .Cells["Username"].Value.ToString();

            string role = dgvUsers.SelectedRows[0]
                .Cells["Role"].Value.ToString();

            bool isActive = Convert.ToBoolean(
                dgvUsers.SelectedRows[0].Cells["IsActive"].Value);

            string newUsername =
                Microsoft.VisualBasic.Interaction.InputBox(
                "Edit Username", "Update", username);

            if (newUsername == "")
                return;

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Username=@u WHERE UserId=@id", con);

                cmd.Parameters.AddWithValue("@u", newUsername);
                cmd.Parameters.AddWithValue("@id", userId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("User updated successfully");

            LoadUsers();
        }

        private void lblStaffCount_Click(object sender, EventArgs e)
        {

        }
    }
    }
    

