using Google.Apis.Drive.v3.Data;
using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace OrganicBillingSystem
{
    public partial class ShareBillForm : Form
    {
        string _pdfPath;
        string _mobile;
        string _email;
     //   string _customerName;
        int _billId; // 🔧 FIX (removed stray character)
        bool _isSending = false;
        public ShareBillForm()
        {
            InitializeComponent();
        }

        private void ShareBillForm_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_mobile))
                txtMobile.Text = _mobile;

            rdoWhatsApp.Checked = true;

            if (!string.IsNullOrWhiteSpace(_email))
                txtEmail.Text = _email;
            
        }

        void UpdateShareInputVisibility()
        {
            txtMobile.Visible = false;
            txtEmail.Visible = false;

            if (rdoWhatsApp.Checked)
            {
                txtMobile.Visible = true;
            }
            else if (rdoEmail.Checked)
            {
                txtEmail.Visible = true;
            }
            else if (rdoBoth.Checked)
            {
                txtMobile.Visible = true;
                txtEmail.Visible = true;
            }
        }

        private void ShowPdfPreview()
        {
            picBillPreview.Image = Properties.Resources.pdf_icon;
            picBillPreview.SizeMode = PictureBoxSizeMode.Zoom;
            lblStatus.Text = "Bill Ready to Share";
        }

        private void picBillPreview_Click(object sender, EventArgs e)
        {
            if (System.IO. File.Exists(_pdfPath))
                Process.Start(_pdfPath);
            else
                MessageBox.Show("PDF not found");
        }

        bool SendViaWhatsApp(string mobile, string pdfPath)
        {
            if (string.IsNullOrWhiteSpace(mobile) || mobile.Length != 10)
            {
                MessageBox.Show("Enter valid 10 digit mobile number");
                return false;
            }

            if (!System.IO. File.Exists(pdfPath))
            {
                MessageBox.Show("Bill PDF not found");
                return false;
            }

            string driveLink = GoogleDriveHelper.UploadFile(pdfPath);

            if (string.IsNullOrWhiteSpace(driveLink))
                return false;

            string message =
     "🧾 ROOT IT ORGANIC PRODUCTS\n\n" +
     $"Your Bill ID : {_billId}\n\n" +
     "Thank you for your purchase!\n\n" +
     "You can download your bill using the link below:\n" +
     driveLink;
    

            string url =
                $"https://wa.me/91{mobile}?text={Uri.EscapeDataString(message)}";

            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });

            return true;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
         
            string toEmail = txtEmail.Text.Trim();
            bool success = false;
            string driveLink = null;

            if (_isSending)
                return;

            _isSending = true;
            btnSend.Enabled = false;

            // ================= WHATSAPP ONLY =================
            if (rdoWhatsApp.Checked)
            {
                success = SendViaWhatsApp(txtMobile.Text.Trim(), _pdfPath);
            }

            // ================= EMAIL ONLY =================
            else if (rdoEmail.Checked)
            {
                if (!IsValidEmail(toEmail))
                {
                    MessageBox.Show("Please enter a valid Email ID");
                    goto END;
                }

                driveLink = GoogleDriveHelper.UploadFile(_pdfPath);

                if (!string.IsNullOrWhiteSpace(driveLink))
                {
                    SendBillViaEmail(toEmail, driveLink);
                    success = true;
                }
            }

            // ================= BOTH =================
            else if (rdoBoth.Checked)
            {
                
                    // 🔹 STEP 1: validate email FIRST
                    if (!IsValidEmail(txtEmail.Text.Trim()))
                    {
                        var result = MessageBox.Show(
                            "Email ID is invalid.\n\nDo you want to correct it?",
                            "Invalid Email",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );

                        if (result == DialogResult.Yes)
                        {
                            // 🔁 allow editing email
                            _isSending = false;
                            btnSend.Enabled = true;
                            txtEmail.Focus();
                            return;
                        }
                        else
                        {
                            // 🔹 NO → WhatsApp ONLY
                            success = SendViaWhatsApp(txtMobile.Text.Trim(), _pdfPath);
                            goto END;
                        }
                    }

                    // 🔹 STEP 2: Email correct → upload once
                    if (string.IsNullOrWhiteSpace(driveLink))
                    {
                        driveLink = GoogleDriveHelper.UploadFile(_pdfPath);
                    }

                    // 🔹 STEP 3: send BOTH
                    bool whatsappOk = SendViaWhatsApp(txtMobile.Text.Trim(), _pdfPath);
                    SendBillViaEmail(txtEmail.Text.Trim(), driveLink);

                    success = whatsappOk;
                }
            

        END:
            if (success)
            {
                lblStatus.Text = "BILL SHARED SUCCESSFULLY";
                MessageBox.Show("BILL SHARED SUCCESSFULLY");
                this.Close();
            }

            _isSending = false;
            btnSend.Enabled = true;
        }
        

        void SendBillViaEmail(string toEmail, string driveLink)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(toEmail))
                {
                    MessageBox.Show("Enter email id");
                    return;
                }

                string fromMail = ConfigurationManager.AppSettings["MailFrom"];
                string appPassword = ConfigurationManager.AppSettings["MailPassword"];

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromMail);
                mail.To.Add(toEmail);
                mail.Subject = " ROOT IT ORGANIC PRODUCTS";
                mail.Body =
"🧾 ROOT IT ORGANIC PRODUCTS\n\n" +
     $"Your Bill ID : {_billId}\n\n" +
     "Thank you for your purchase!\n\n" +
     "You can download your bill using the link below:\n" +
     driveLink;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(fromMail, appPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void SetBillDetails(int billId, string mobile, string email)
        {
            _billId = billId;
            _mobile = mobile;
            _email = email;

            txtMobile.Text = _mobile;

            _pdfPath = Path.Combine(@"C:\Bills", $"Bill_{billId}.pdf");

            if (!System.IO. File.Exists(_pdfPath))
            {
                MessageBox.Show("Bill PDF Not Found");
                this.Close();
                return;
            }

            ShowPdfPreview();
        }

        private void rdoWhatsApp_CheckedChanged(object sender, EventArgs e)
        {
            UpdateShareInputVisibility();
        }

        private void rdoEmail_CheckedChanged(object sender, EventArgs e)
        {
            UpdateShareInputVisibility();
        }

        private void rdoBoth_CheckedChanged(object sender, EventArgs e)
        {
            UpdateShareInputVisibility();
        }


        bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);

                // must contain dot after @
                if (!addr.Host.Contains("."))
                    return false;

                // common sense domain length check
                if (addr.Host.Length < 5)
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtMobile_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}