using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace OrganicBillingSystem
{
    internal class ReminderService
    {

        public static bool CheckAndSendReminders()
        {
            bool mailSent = false;

            var reminderData = new Dictionary<int, CustomerReminder>();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
  SELECT c.CustomerId,
         c.CustomerName,
         c.Email,
         p.ProductName,
         cp.Id
  FROM CustomerProductCycle cp
  INNER JOIN Customers c ON cp.CustomerId = c.CustomerId
  INNER JOIN Products p ON cp.ProductId = p.ProductId
  WHERE CAST(cp.NextReminderDate AS DATE) = CAST(GETDATE() AS DATE)
  AND cp.ReminderSent = 0
  AND cp.DaysGap > 0", con);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        int customerId = Convert.ToInt32(dr["CustomerId"]);
                        string name = dr["CustomerName"].ToString();
                        string email = dr["Email"]?.ToString();
                        string product = dr["ProductName"].ToString();
                        int cycleId = Convert.ToInt32(dr["Id"]);

                        if (!reminderData.ContainsKey(customerId))
                        {
                            reminderData[customerId] = new CustomerReminder
                            {
                                CustomerName = name,
                                Email = email
                            };
                        }

                        reminderData[customerId].Products.Add(product);
                        reminderData[customerId].CycleIds.Add(cycleId);
                    }
                }
            }

            foreach (var item in reminderData.Values)
            {
                if (!string.IsNullOrWhiteSpace(item.Email))
                {
                    bool sent = SendGroupedReminderEmail(item.Email, item.CustomerName, item.Products);

                    if (sent)
                    {
                        foreach (var id in item.CycleIds)
                        {
                            MarkReminderSent(id);
                        }

                        mailSent = true;
                    }
                }
            }

            return mailSent;
        }
       

        public class CustomerReminder
        {
            public string CustomerName { get; set; }
            public string Email { get; set; }
            public List<string> Products { get; set; } = new List<string>();
            public List<int> CycleIds { get; set; } = new List<int>();
        }


        private static bool SendGroupedReminderEmail(string toEmail, string customerName, List<string> products)
        {
            try
            {
                string fromMail = ConfigurationManager.AppSettings["MailFrom"];
                string appPassword = ConfigurationManager.AppSettings["MailPassword"];

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromMail);
                mail.To.Add(toEmail);
                mail.Subject = "Product Refill Reminder - ROOT IT ORGANIC PRODUCTS";

                StringBuilder productList = new StringBuilder();

                foreach (var product in products.Distinct())
                {
                    productList.AppendLine("🔸" + product);
                }

                mail.Body = $@"Hi {customerName},

Your previously purchased products:

  {productList}

may be running out soon.

If needed, please revisit our store.

Thank you,
ROOT IT ORGANIC PRODUCTS";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(fromMail, appPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);

                return true;
            }
            catch (Exception ex)
            {
                File.AppendAllText("maillErrorLog.txt", DateTime.Now + "-" + ex.Message + Environment.NewLine);
                return false;
            }
        }


        private static void MarkReminderSent(int id)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE CustomerProductCycle SET ReminderSent = 1 WHERE Id = @id", con);

                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
    

       