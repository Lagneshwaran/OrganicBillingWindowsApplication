using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace OrganicBillingSystem
{
    public partial class LoginForm : Form
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DB"].ConnectionString);

        Timer reminderTimer = new Timer();
        public LoginForm()
        {
            InitializeComponent();

            this.Paint += LoginForm_Paint;
            btnClose.Click += btnClose_Click;
            txtUsername.Enter += txtUsername_Enter;
            txtUsername.Leave += txtUsername_Leave;
            txtPassword.Enter += txtPassword_Enter;
            txtPassword.Leave += txtPassword_Leave;

           txtPassword.UseSystemPasswordChar = true;
           
                
        }

   
        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (txtUsername.Text == "") 
            {
                MessageBox.Show(" enter a Username"); 
                return;
            }
            else if (txtPassword.Text=="")
            {
                MessageBox.Show("enter a Password");
                return;
            }
           

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {

                SqlCommand cmd = new SqlCommand(@"
                    SELECT Role 
                     FROM Users 
                     WHERE LOWER  (Username) = LOWER (@u)
                     AND Password  = @p", con);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                string hashed =SecurityHelper. HashPassword(txtPassword.Text.Trim());
               // Clipboard.SetText(hashed);
               
              // MessageBox.Show("HASH VALUE");
                cmd.Parameters.AddWithValue("@p", hashed);

                con.Open();
                object roleObj = cmd.ExecuteScalar();
                if (roleObj != null)
                {
                    string role = roleObj.ToString().ToUpper();
                    this.Hide();
                    if (role == "ADMIN")
                    {
                        AdminDashboard ad = new AdminDashboard();
                        ad.Show();
                    }
                    else if (role == "STAFF")
                    {
                        StaffDashboard sd = new StaffDashboard();
                        sd.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid role Setup");
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Login");
                }
            }
           
         }

  
       private void LoginForm_Load_1(object sender,EventArgs e)
        {

        }

        private void button1_Click(object sender,EventArgs e)
        {
            RegisterForm rf = new RegisterForm();
            rf.Show();
        }


        private void lnkForgotPassword_LinkClicked(object sender,LinkLabelLinkClickedEventArgs e)
        {
            ForgotPasswordForm fpf = new ForgotPasswordForm();
            fpf.ShowDialog();
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 🎨 BACKGROUND + HEADING GRADIENT
        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            string text = "ORGANIC BILLING SYSTEM";
            using (System.Drawing. Font font = new System.Drawing.Font("Cooper Black", 42, FontStyle.Bold))
            {
                SizeF size = e.Graphics.MeasureString(text, font);
                float x = (Width - size.Width) / 2;
                float y = Height / 10;

                using (LinearGradientBrush brush =
                    new LinearGradientBrush(
                        new RectangleF(x, y, size.Width, size.Height),
                        Color.FromArgb(200, 255, 200),
                        Color.FromArgb(46, 125, 50),
                        LinearGradientMode.Horizontal))
                {
                    e.Graphics.DrawString(text, font, brush, x, y);
                }
            }
        }

        // 👤 USERNAME EFFECT
        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Enter Username")
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.White;
                pnlUserLine.BackColor = Color.FromArgb(129, 199, 132);
                pnlUserLine.Height = 3;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "Enter Username";
                txtUsername.ForeColor = Color.DimGray;
                pnlUserLine.BackColor = Color.FromArgb(60, 60, 60);
                pnlUserLine.Height = 2;
            }
        }

        // 🔐 PASSWORD EFFECT
        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Enter Password")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.White;
               // txtPassword.PasswordChar = '●';
                pnlPassLine.BackColor = Color.FromArgb(129, 199, 132);
                pnlPassLine.Height = 3;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "Enter Password";
                txtPassword.ForeColor = Color.DimGray;
              //  txtPassword.PasswordChar = '\0';
                pnlPassLine.BackColor = Color.FromArgb(60, 60, 60);
                pnlPassLine.Height = 2;
            }
        }
    
private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

            reminderTimer.Interval = 1000;
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();

        }

        private void ReminderTimer_Tick(object sender,EventArgs e)
        {
        
           

            bool sent = ReminderService.CheckAndSendReminders();

            if (sent)
            {
                lblReminderStatus.Text = "Reminder mail sent ✔";
                lblReminderStatus.Visible = true;

                Timer hideTimer = new Timer();
                hideTimer.Interval = 5000;

                hideTimer.Tick += (s, ev) =>
                {
                    lblReminderStatus.Visible = false;
                    hideTimer.Stop();
                };

                hideTimer.Start();

               
            }
        }
        

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnEyeLogin_Click(object sender, EventArgs e)
        {

          if(txtPassword.UseSystemPasswordChar)
            {
                txtPassword.UseSystemPasswordChar = false;
                btnEyeLogin.Text = "🙈";
            }

            else
            {
                txtPassword.UseSystemPasswordChar = true;
                btnEyeLogin.Text = "👁";
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    ReminderService.CheckAndSendReminders();
                }
                catch (Exception ex)
                {
                    File.AppendAllText("ReminderErrorLog.txt",
                        DateTime.Now + " - " + ex.Message + Environment.NewLine);
                }
            });
        }
    }
    }
    




