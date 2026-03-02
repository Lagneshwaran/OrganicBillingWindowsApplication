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
    public partial class ForgotPasswordForm : Form
    {
       
        public ForgotPasswordForm()
        {
            InitializeComponent();

            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;
           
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
        private void btnReset_Click(object sender, EventArgs e)
        {

            if (txtUsername.Text == "" ||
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
            if (!IsValidPassword(txtNewPassword.Text))
            {
                MessageBox.Show("Password must contain:\n- 8 characters\n- 1 Uppercase\n- 1 Lowercase\n- 1 Number\n- 1 Special Character");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand check = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u", con);

                check.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                con.Open();

                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                {
                    MessageBox.Show("Username not found");
                    return;
                }

                string hashed = SecurityHelper.HashPassword(txtNewPassword.Text.Trim());


                SqlCommand update = new SqlCommand(
                    "UPDATE Users SET Password=@p WHERE Username=@u", con);

                update.Parameters.AddWithValue("@p",hashed);
                update.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                update.ExecuteNonQuery();
            }

            MessageBox.Show("Password reset successful");
            this.Close();
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {

        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
         
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                lblPasswordStatus.Text = "";
                lblPasswordStatus.Visible = false;
                return;
            }

            lblPasswordStatus.Visible = true;

            if (IsValidPassword(txtNewPassword.Text))
            {
                lblPasswordStatus.Text = "Strong Password ✔";
                lblPasswordStatus.ForeColor = Color.LimeGreen;
            }
            else
            {
                lblPasswordStatus.Text = "Weak Password ❌";
                lblPasswordStatus.ForeColor = Color.Red;
            }
        }

        

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
        
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                lblMatchStatus.Text = "";
                lblMatchStatus.Visible = false;
                return;
            }

            lblMatchStatus.Visible = true;

            if (txtConfirmPassword.Text == txtNewPassword.Text)
            {
                lblMatchStatus.Text = "Password Matched ✔";
                lblMatchStatus.ForeColor = Color.LimeGreen;
            }
            else
            {
                lblMatchStatus.Text = "Password Not Match ❌";
                lblMatchStatus.ForeColor = Color.Red;
            }
        }
        

        private void btnEyeNew_Click(object sender, EventArgs e)
        {

            txtNewPassword.UseSystemPasswordChar = !txtNewPassword.UseSystemPasswordChar;

        }

        private void btnEyeConfirm_Click(object sender, EventArgs e)
        {

            txtConfirmPassword.UseSystemPasswordChar = !txtConfirmPassword.UseSystemPasswordChar;
        }

        private void lblPasswordStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
