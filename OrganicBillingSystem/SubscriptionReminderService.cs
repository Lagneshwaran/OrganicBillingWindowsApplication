using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;

namespace OrganicBillingSystem
{
    public class SubscriptionReminderService
    {
        public static void CheckAndSendReminders()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                string query = @"SELECT SubscriptionId, Email, SubscriptionType, EndDate 
                                 FROM Subscriptions 
                                 WHERE IsActive = 1 
                                 AND ReminderSent = 0 
                                 AND CAST(EndDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    int id = Convert.ToInt32(dr["SubscriptionId"]);
                    string email = dr["Email"].ToString();
                    string type = dr["SubscriptionType"].ToString();
                
                  if(!string.IsNullOrEmpty(email) &&  email.Contains("@gmail.com"))
                    SendExpiryMail(email, type);
                    MarkReminderSent(id);
                }

                con.Close();
            }
        }



        private static void SendExpiryMail(string toEmail, string subType)
        {
            string fromMail = ConfigurationManager.AppSettings["MailFrom"];
            string appPassword = ConfigurationManager.AppSettings["MailPassword"];

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromMail);
            mail.To.Add(toEmail);
            mail.Subject = "Subscription Expiry Reminder";

            mail.Body =
$@"Dear Customer,

⚠ Your {subType} Subscription is expiring today.

Renew now to continue enjoying exclusive offers!

Thank you,
ROOT IT ORGANIC PRODUCTS 🌿";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential(fromMail, appPassword);
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }


    

        private static void MarkReminderSent(int id)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                string update = "UPDATE Subscriptions SET ReminderSent = 1 WHERE SubscriptionId = @id";
                SqlCommand cmd = new SqlCommand(update, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }



    }
}