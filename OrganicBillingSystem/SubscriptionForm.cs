using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrganicBillingSystem
{
    
    public partial class SubscriptionForm : Form
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DB"].ConnectionString);
      public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }

        private int _customerId;
        private string _customerName;
        private string _email;
        public SubscriptionForm()
        {
            InitializeComponent();
           
        }

        private void SubscriptionForm_Load(object sender, EventArgs e)
        {
            // LoadCustomers();
            txtEmail.Text = Email;
            txtsubcname.Text = CustomerName;
            _customerId = CustomerId;
            _customerName = CustomerName;
            _email = Email;
        }

        private void btnSaveSubscription_Click(object sender, EventArgs e)
        {
            if (CustomerId == 0)
            {
                MessageBox.Show("Invalid customer");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Enter email id");
                return;
            }

            if (cmbType.SelectedIndex == -1)
            {
                MessageBox.Show("Select subscription type");
                return;
            }

            string subType = cmbType.Text;
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = startDate;
            DateTime nextDate = startDate;

            // 🔁 Calculate next send date
            if (subType == "WEEKLY")
            {
                nextDate = startDate.AddDays(7);
                endDate = startDate.AddDays(7);
            }
            else if (subType == "MONTHLY")
            {
                nextDate = startDate.AddMonths(1);
                endDate = startDate.AddMonths(1);
            }
            else if (subType == "YEARLY")
            {
                nextDate = startDate.AddYears(1);                    
                endDate = startDate.AddYears(1);
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
INSERT INTO Subscriptions
(CustomerId, Email, SubscriptionType, StartDate, NextSendDate,EndDate ,IsActive, CreatedDate)
VALUES
(@cid, @mail, @type, @start, @next,@end, 1, GETDATE())", con);

                cmd.Parameters.AddWithValue("@cid", CustomerId);
                cmd.Parameters.AddWithValue("@mail", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@type", subType);
                cmd.Parameters.AddWithValue("@start", startDate);
                cmd.Parameters.AddWithValue("@next", nextDate);
                cmd.Parameters.AddWithValue("@end", endDate);

                cmd.ExecuteNonQuery();

                con.Close();

                // ✅ Send Subscription Mail
                SendSubscriptionMail(txtEmail.Text.Trim(), subType);

                MessageBox.Show("Subscription Activated ✅");

                this.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
            }
        }


        private void SendSubscriptionMail(string toEmail, string subType)
        {
            try
            {
                string fromMail = ConfigurationManager.AppSettings["MailFrom"];
                string appPassword = ConfigurationManager.AppSettings["MailPassword"];

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromMail);
                mail.To.Add(toEmail);

                mail.Subject = "🌿 ROOT IT ORGANIC PRODUCTS - Subscription Activated";
                string recentProducts = GetRecentProducts(_customerId);

               ;

                mail.Body =
  "🌿 ROOT IT ORGANIC PRODUCTS 🌿\n\n" +
  $"Dear {_customerName},\n\n" +
  $"🎉 Your {cmbType.Text} Subscription has been activated successfully!\n\n" +
  "Your Recent Buy  A Products :\n"+
    recentProducts + "\n\n" +
  "🔥 Special Offer:\n" +
  "Get 5% discount on repeat orders under subscription.\n\n" + 
  "Thank you for choosing ROOT IT ORGANIC PRODUCTS 🌿";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(fromMail, appPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mail Error: " + ex.Message);
            }
        }


        private string GetRecentProducts(int customerId)
        {
            StringBuilder productList = new StringBuilder();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                // 🔹 Get Last BillId
                SqlCommand billCmd = new SqlCommand(@"
            SELECT TOP 1 BillId 
            FROM Bills 
            WHERE CustomerId=@cid 
            ORDER BY BillDate DESC", con);

                billCmd.Parameters.AddWithValue("@cid", customerId);

                object billIdObj = billCmd.ExecuteScalar();

                if (billIdObj == null)
                    return "No previous purchases found.";

                int lastBillId = Convert.ToInt32(billIdObj);

                // 🔹 Get Products from BillItems
                SqlCommand itemCmd = new SqlCommand(@"
            SELECT ProductName, Quantity, Unit 
            FROM BillItems 
            WHERE BillId=@bid", con);

                itemCmd.Parameters.AddWithValue("@bid", lastBillId);

                SqlDataReader dr = itemCmd.ExecuteReader();

                while (dr.Read())
                {
                    productList.AppendLine(
                        $"• {dr["ProductName"]} - {dr["Quantity"]} {dr["Unit"]}");
                }
            }

            return productList.ToString();
        }

        private void btnStopSubscription_Click(object sender, EventArgs e)
        {

        }
    }
    }

