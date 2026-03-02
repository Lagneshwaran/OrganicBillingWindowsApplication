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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            txtRegPassword.UseSystemPasswordChar = true;
            txtRegConfirm.UseSystemPasswordChar = true;
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("ADMIN");
            cmbRole.Items.Add("STAFF");
            cmbRole.SelectedIndex = -1;
        }


        bool IsValidPassword(string password)
        {
            if (password.Length < 8) return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
        private void btnCreateUser_Click(object sender, EventArgs e)
        {

            if (txtRegUsername.Text == "" ||
             txtRegPassword.Text == "" ||
            txtRegConfirm.Text == "" ||
               cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            if (txtRegPassword.Text != txtRegConfirm.Text)
            {
                MessageBox.Show("Password not match");
                return;
            }

            if (!IsValidPassword(txtRegPassword.Text))
            {
                MessageBox.Show("Password must contain:\n- 8 characters\n- 1 Uppercase\n- 1 Lowercase\n- 1 Number\n- 1 Special Character");
                return;
            }

            using (SqlConnection con = new SqlConnection(
    ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                // Check duplicate username first
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE LOWER(Username)=LOWER(@u)", con);

                checkCmd.Parameters.AddWithValue("@u", txtRegUsername.Text.Trim());

                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show("Username already exists ❌");
                    return;
                }

                string hashed = SecurityHelper.HashPassword(txtRegPassword.Text.Trim());

                SqlCommand cmd = new SqlCommand(@"
        INSERT INTO Users (Username, Password, Role)
        VALUES (@u, @p, @r)", con);

                cmd.Parameters.AddWithValue("@u", txtRegUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@p", hashed);
                cmd.Parameters.AddWithValue("@r", cmbRole.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("User registered successfully ✅");
                this.Close();
            }
        }

        private void txtRegPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtRegConfirm_TextChanged(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(txtRegConfirm.Text))
            {
                lblMatchStatus.Visible = false;
                return;
            }

            if (txtRegPassword.Text == txtRegConfirm.Text)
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

        private void btnEyePassword_Click(object sender, EventArgs e)
        {
            txtRegPassword.UseSystemPasswordChar = !txtRegPassword.UseSystemPasswordChar;
        }

        private void btnEyeConfirm_Click(object sender, EventArgs e)
        {
            txtRegConfirm.UseSystemPasswordChar = !txtRegConfirm.UseSystemPasswordChar;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
    }

