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
    public partial class ChangePasswordForm : Form
    {
        public ChangePasswordForm()
        {
            InitializeComponent();
            txtOldPassword.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
            lblMatchStatus.Visible = false;

            txtNewPassword.TextChanged += CheckPasswordMatch;
            txtConfirmPassword.TextChanged += CheckPasswordMatch;
        }

        private void CheckPasswordMatch(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                lblMatchStatus.Visible = false;
                return;
            }

            if (txtNewPassword.Text == txtConfirmPassword.Text)
            {
                lblMatchStatus.Text = "✔ Password Matching";
                lblMatchStatus.ForeColor = Color.Green;
            }
            else
            {
                lblMatchStatus.Text = "✖ Password Not Matching";
                lblMatchStatus.ForeColor = Color.Red;
            }

            lblMatchStatus.Visible = true;
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
       
            if (txtUsername.Text == "" ||
                txtOldPassword.Text == "" ||
                txtNewPassword.Text == "" ||
                txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }

            // HASH OLD PASSWORD
            string oldHashed =
                SecurityHelper.HashPassword(txtOldPassword.Text.Trim());

            // HASH NEW PASSWORD
            string newHashed =
                SecurityHelper.HashPassword(txtNewPassword.Text.Trim());

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                // CHECK OLD PASSWORD
                SqlCommand check = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p",
                    con);

                check.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                check.Parameters.AddWithValue("@p", oldHashed);

                int exists = Convert.ToInt32(check.ExecuteScalar());

                if (exists == 0)
                {
                    MessageBox.Show("Old password incorrect");
                    return;
                }

                // UPDATE NEW PASSWORD
                SqlCommand update = new SqlCommand(
                    "UPDATE Users SET Password=@p WHERE Username=@u",
                    con);

                update.Parameters.AddWithValue("@p", newHashed);
                update.Parameters.AddWithValue("@u", txtUsername.Text.Trim());

                update.ExecuteNonQuery();
            }

            MessageBox.Show("Password changed successfully");
            this.Close();
        }
        

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {

        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEyeOld_Click(object sender, EventArgs e)
        {
            txtOldPassword.UseSystemPasswordChar = !txtOldPassword.UseSystemPasswordChar;
        }

        private void btnEyeNew_Click(object sender, EventArgs e)
        {
            txtNewPassword.UseSystemPasswordChar = !txtNewPassword.UseSystemPasswordChar;

        }

        private void btnEyeConfirm_Click(object sender, EventArgs e)
        {
            txtConfirmPassword.UseSystemPasswordChar = !txtConfirmPassword.UseSystemPasswordChar;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
