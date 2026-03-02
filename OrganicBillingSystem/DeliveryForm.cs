using iTextSharp.text;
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
using DrawingImage = System.Drawing.Image;

namespace OrganicBillingSystem
{
    public partial class DeliveryForm : Form
    {
        int currentDeliveryId = 0;
        string proofFilePath = "";
        int fromBillingBillId = 0;
        public string TempCustomerName = "";
        public string TempMobile = "";
        public string TempAddress = "";
        public string TempPaymentMode = "";
        public string TempPaymentStatus = "";

        public DeliveryForm()
        {
            InitializeComponent();
            this.Load += DeliveryForm_Load;
         
        }

        public void LoadFromBillingTemp()
        {
            txtCustomerName.Text = TempCustomerName;
            txtMobile.Text = TempMobile;
            txtAddress.Text = TempAddress;
        }
        public void OpenFromBilling(int billId)
        {
            fromBillingBillId = billId;
        }

        // ======================================================
        // FORM LOAD
        // ======================================================
        private void DeliveryForm_Load(object sender, EventArgs e)
        {
            LoadPendingBillsForDelivery();
          //  LoadOutForDeliveryBills();
            LoadDeliveryBoys();

            pnlFailDelivery.Visible = false;
            pnlOTP.Visible = false;
            pnlProof.Visible = false;
            btnFailDelivery.Visible = false;
            btnResumeOTP.Visible = false;
            // LoadFailedDeliveries();
            LoadDeliveryHistory();
           // LoadActiveDeliveries();
        }

        void LoadDeliveryHistory()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
        SELECT 
            d.DeliveryId,
            d.BillId,
            h.Status,
            d.DeliveryAddress,
            h.ChangedOn
        FROM Deliveries d
        INNER JOIN DeliveryStatusHistory h 
            ON d.DeliveryId = h.DeliveryId
        ORDER BY h.ChangedOn DESC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDeliveryStatus.DataSource = dt;
            }
        }

        // ======================================================
        // BILL CHANGE
        // ======================================================
        private void cmbBillNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBillNo.SelectedIndex == -1) return;
            if (cmbBillNo.SelectedValue == null) return;
            if (cmbBillNo.SelectedValue is DataRowView) return;

            int billId;
            if (!int.TryParse(cmbBillNo.SelectedValue.ToString(), out billId)) return;

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT c.CustomerName, c.Mobile
                    FROM Bills b
                    INNER JOIN Customers c ON b.CustomerId = c.CustomerId
                    WHERE b.BillId = @id", con);

                cmd.Parameters.AddWithValue("@id", billId);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtCustomerName.Text = dr["CustomerName"].ToString();
                    txtMobile.Text = dr["Mobile"].ToString();
                }
            }
        }

        // ======================================================
        // LOAD PENDING BILLS for Dellivery
        // ======================================================
        void LoadPendingBillsForDelivery()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da;

                // 🔥 IF opened from BillingForm
                if (fromBillingBillId > 0)
                {
                    da = new SqlDataAdapter(@"
                SELECT BillId
                FROM Bills
                WHERE BillId = @bid", con);

                    da.SelectCommand.Parameters.AddWithValue("@bid", fromBillingBillId);
                }
                else
                {
                    // 🔁 Normal delivery screen open
                    da = new SqlDataAdapter(@"
                SELECT b.BillId
                FROM Bills b
                LEFT JOIN Deliveries d ON b.BillId = d.BillId
                WHERE b.BalanceAmount > 0
                  AND (d.DeliveryStatus IS NULL OR d.DeliveryStatus = 'PENDING')
                ORDER BY b.BillId DESC", con);
                }

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbBillNo.DataSource = dt;
                cmbBillNo.DisplayMember = "BillId";
                cmbBillNo.ValueMember = "BillId";

                if (fromBillingBillId > 0)
                {
                    cmbBillNo.SelectedValue = fromBillingBillId;
                    cmbBillNo.Enabled = false; // 🔒 lock
                }
                else
                {
                    cmbBillNo.SelectedIndex = -1;
                    cmbBillNo.Enabled = true;
                }
            }
        }

        // ======================================================
        // LOAD DELIVERY BOYS
        // ======================================================
        void LoadDeliveryBoys()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT AgentId, AgentName FROM DeliveryAgents WHERE IsActive = 1", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDeliveryBoy.DataSource = dt;
                cmbDeliveryBoy.DisplayMember = "AgentName";
                cmbDeliveryBoy.ValueMember = "AgentId";
                cmbDeliveryBoy.SelectedIndex = -1;
            }
        }

        // ======================================================
        // SAVE DELIVERY (PENDING)
        // ======================================================
        private void btnSaveDelivery_Click(object sender, EventArgs e)
        {
            if (cmbBillNo.SelectedIndex == -1 ||
                cmbDeliveryBoy.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Fill all required fields");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    int billId = Convert.ToInt32(cmbBillNo.SelectedValue);
                    int agentId = Convert.ToInt32(cmbDeliveryBoy.SelectedValue);

                    SqlCommand getCust = new SqlCommand(
                        "SELECT CustomerId FROM Bills WHERE BillId=@bid", con, tr);
                    getCust.Parameters.AddWithValue("@bid", billId);

                    int customerId = Convert.ToInt32(getCust.ExecuteScalar());

                    SqlCommand cmd = new SqlCommand(@"
                        INSERT INTO Deliveries
                        (BillId, CustomerId, AgentId, DeliveryStatus,
                         DeliveryAddress, ExpectedDate, Remarks)
                        VALUES
                        (@bill, @cust, @agent, 'PENDING',
                         @addr, @exp, @rem);
                        SELECT SCOPE_IDENTITY();", con, tr);

                    cmd.Parameters.AddWithValue("@bill", billId);
                    cmd.Parameters.AddWithValue("@cust", customerId);
                    cmd.Parameters.AddWithValue("@agent", agentId);
                    cmd.Parameters.AddWithValue("@addr", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@exp", dtpExpectedDate.Value);
                    cmd.Parameters.AddWithValue("@rem", txtRemarks.Text);

                    currentDeliveryId = Convert.ToInt32(cmd.ExecuteScalar());

                    SqlCommand hist = new SqlCommand(@"
                        INSERT INTO DeliveryStatusHistory
                        (DeliveryId, Status, ChangedBy)
                        VALUES (@did, 'PENDING', 'SYSTEM')", con, tr);

                    hist.Parameters.AddWithValue("@did", currentDeliveryId);
                    hist.ExecuteNonQuery();

                    tr.Commit();
                    MessageBox.Show("Delivery saved successfully");
                    ClearAfterDelivery();
                    LoadPendingBillsForDelivery();
                    LoadOutForDeliveryBills();                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ======================================================
        // OUT FOR DELIVERY + OTP
        // ======================================================
        private void btnOutForDelivery_Click(object sender, EventArgs e)
        {

            if(cmbBillNo.SelectedIndex==-1 || cmbBillNo.SelectedValue==null)
            {
                MessageBox.Show("Please Select BIllno");
                return;
            }


            if (cmbDeliveryBoy.SelectedIndex == -1||cmbDeliveryBoy.SelectedValue==null)
            {
                MessageBox.Show("please  Select Delivery Boy");
                return;
            }



            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    SqlCommand get = new SqlCommand(@"
                        SELECT DeliveryId
                        FROM Deliveries
                        WHERE BillId=@bid AND DeliveryStatus='PENDING'", con, tr);

                    get.Parameters.AddWithValue("@bid", cmbBillNo.SelectedValue);

                    object res = get.ExecuteScalar();
                    if (res == null)
                    {
                        MessageBox.Show("Invalid delivery state");
                        tr.Rollback();
                        return;
                    }

                    currentDeliveryId = Convert.ToInt32(res);

                    
                    string otp = new Random(Guid.NewGuid().GetHashCode())
                                    .Next(100000, 999999).ToString();

                    SqlCommand upd = new SqlCommand(@"
                        UPDATE Deliveries
                        SET DeliveryStatus='OUT_FOR_DELIVERY',
                            AgentId=@agent,
                            DeliveryDate=GETDATE(),
                            OTP=@otp
                        WHERE DeliveryId=@did", con, tr);

                    upd.Parameters.AddWithValue("@agent", cmbDeliveryBoy.SelectedValue);
                    upd.Parameters.AddWithValue("@otp", otp);
                    upd.Parameters.AddWithValue("@did", currentDeliveryId);
                    upd.ExecuteNonQuery();

                    SqlCommand hist = new SqlCommand(@"
                        INSERT INTO DeliveryStatusHistory
                        (DeliveryId, Status, ChangedBy)
                        VALUES (@did, 'OUT_FOR_DELIVERY', 'SYSTEM')", con, tr);

                    hist.Parameters.AddWithValue("@did", currentDeliveryId);
                    hist.ExecuteNonQuery();

                    tr.Commit();
                    // 🔥 FETCH CUSTOMER EMAIL
                    using (SqlConnection con2 = new SqlConnection(
                        ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
                    {
                        SqlCommand cmdEmail = new SqlCommand(@"
    SELECT c.Email, c.CustomerName
    FROM Deliveries d
    INNER JOIN Bills b ON d.BillId = b.BillId
    INNER JOIN Customers c ON b.CustomerId = c.CustomerId
    WHERE d.DeliveryId=@id", con2);

                        cmdEmail.Parameters.AddWithValue("@id", currentDeliveryId);

                        con2.Open();
                        SqlDataReader dr = cmdEmail.ExecuteReader();

                        if (dr.Read())
                        {
                            string email = dr["Email"].ToString();
                            string name = dr["CustomerName"].ToString();

                            if (!string.IsNullOrEmpty(email))
                            {
                                bool sent = SendDeliveryOTP(email, name, otp);

                                if (!sent)
                                {
                                    MessageBox.Show("OTP email failed to send.");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Customer email not found.");
                            }
                        }
                    }

                    pnlOTP.Visible = true;
                    pnlProof.Visible = false;
                    txtOTP.Clear();

                    lblCurrentOTP.Text = "Customer OTP : " + otp;
                    lblCurrentOTP.Visible = true;
                    txtAddress.Visible = false;
                    txtRemarks.Visible = false;
                    cmbDeliveryType.Visible = false;
                    dtpExpectedDate.Visible = false;
                    txtDeliveryCharge.Visible = false;
                    label3.Visible = false;
                    label8.Visible = false;
                    LoadOutForDeliveryBills();

                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ======================================================
        // VERIFY OTP
        // ======================================================
        private void btnVerifyOTP_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
                    SELECT 1 FROM Deliveries
                    WHERE DeliveryId=@did
                      AND OTP=@otp
                      AND DeliveryStatus='OUT_FOR_DELIVERY'", con);

                cmd.Parameters.AddWithValue("@did", currentDeliveryId);
                cmd.Parameters.AddWithValue("@otp", txtOTP.Text.Trim());

                if (cmd.ExecuteScalar() == null)
                {
                    MessageBox.Show("Invalid OTP");
                    return;
                }

                pnlOTP.Visible = false;
                lblCurrentOTP.Visible = false;
                pnlProof.Visible = true;

                LoadProofTypes();
                MessageBox.Show("OTP Verified");
                btnMarkDelivered.Visible = false;
            }
        }

        // ======================================================
        // MARK DELIVERED
        // ======================================================
        private void btnMarkDelivered_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(proofFilePath))
            {
                MessageBox.Show("Upload delivery proof before marking delivered");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    SqlCommand upd = new SqlCommand(@"
                        UPDATE Deliveries
                        SET DeliveryStatus='DELIVERED',
                            DeliveryDate=GETDATE()
                        WHERE DeliveryId=@did", con, tr);

                    upd.Parameters.AddWithValue("@did", currentDeliveryId);
                    upd.ExecuteNonQuery();

                    SqlCommand hist = new SqlCommand(@"
                        INSERT INTO DeliveryStatusHistory
                        (DeliveryId, Status, ChangedBy)
                        VALUES (@did, 'DELIVERED', 'SYSTEM')", con, tr);

                    hist.Parameters.AddWithValue("@did", currentDeliveryId);
                    hist.ExecuteNonQuery();

                    // 🔹 CHECK PAYMENT MODE FROM BILL (COD FIX)
                    SqlCommand getBill = new SqlCommand(@"
    SELECT 
        b.BillId,
        b.PaymentMode,
        b.TotalAmount
    FROM Deliveries d
    INNER JOIN Bills b ON d.BillId = b.BillId
    WHERE d.DeliveryId = @did", con, tr);

                    getBill.Parameters.AddWithValue("@did", currentDeliveryId);

                    int billId = 0;
                    string paymentMode = "";
                    decimal finalAmount = 0;

                    using (SqlDataReader dr = getBill.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (dr.Read())
                        {
                            billId = Convert.ToInt32(dr["BillId"]);
                            paymentMode = dr["PaymentMode"].ToString();
                            finalAmount = Convert.ToDecimal(dr["TotalAmount"]);
                        }
                    } // 👈 Reader CLOSED HERE (VERY IMPORTANT)

                    // 🔹 IF CASH ON DELIVERY → MARK BILL AS PAID
                    if (paymentMode == "Cash On Delivery")
                    {
                        SqlCommand updBill = new SqlCommand(@"
        UPDATE Bills
        SET 
            PaidAmount = @amt,
            BalanceAmount = 0,
            PaymentStatus = 'PAID'
        WHERE BillId = @bid", con, tr);

                        updBill.Parameters.AddWithValue("@amt", finalAmount);
                        updBill.Parameters.AddWithValue("@bid", billId);
                        updBill.ExecuteNonQuery();
                    }

                    tr.Commit();

                    MessageBox.Show("Delivery Completed");
                    pnlProof.Visible = false;
                    ClearAfterDelivery();
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ======================================================
        // FAIL DELIVERY
        // ======================================================
        private void btnFailDelivery_Click(object sender, EventArgs e)
        {
            if (currentDeliveryId == 0)
            {
                MessageBox.Show(" Select a Delivery From Grid");
                return;
            }

            pnlFailDelivery.Visible = true;
            pnlOTP.Visible = false;
            pnlProof.Visible = false;
            txtFailReason.Clear();
        }

        private void btnConfirmFail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFailReason.Text))
            {
                MessageBox.Show("Enter fail reason");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    SqlCommand upd = new SqlCommand(@"
                        UPDATE Deliveries
                        SET DeliveryStatus='FAILED',
                            FailReason=@reason,
                            DeliveryDate=GETDATE()
                        WHERE DeliveryId=@did", con, tr);

                    upd.Parameters.AddWithValue("@reason", txtFailReason.Text);
                    upd.Parameters.AddWithValue("@did", currentDeliveryId);
                    upd.ExecuteNonQuery();

                    SqlCommand hist = new SqlCommand(@"
                        INSERT INTO DeliveryStatusHistory
                        (DeliveryId, Status, ChangedBy)
                        VALUES (@did, 'FAILED', 'SYSTEM')", con, tr);

                    hist.Parameters.AddWithValue("@did", currentDeliveryId);
                    hist.ExecuteNonQuery();

                    tr.Commit();

                    MessageBox.Show("Delivery Failed");
                    pnlFailDelivery.Visible = false;
                    ClearAfterDelivery();
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // ======================================================
        // PROOF
        // ======================================================
        void LoadProofTypes()
        {
            cmbProofType.Items.Clear();
            cmbProofType.Items.Add("Photo");
           // cmbProofType.Items.Add("Signature");
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                proofFilePath = ofd.FileName;
                txtProofPath.Text = proofFilePath;
                pictureBoxProof.Image = DrawingImage.FromFile(proofFilePath);
                       // pictureBoxProof.Image = Image.FromFile(proofFilePath);
                pictureBoxProof.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void btnSaveProof_Click(object sender, EventArgs e)
        {
            if (cmbProofType.SelectedIndex == -1 || string.IsNullOrEmpty(proofFilePath))
            {
                MessageBox.Show("Select proof type & file");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO DeliveryProof
                    (DeliveryId, ProofType, ProofPath)
                    VALUES (@did, @type, @path)", con);

                cmd.Parameters.AddWithValue("@did", currentDeliveryId);
                cmd.Parameters.AddWithValue("@type", cmbProofType.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@path", proofFilePath);

                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Proof Saved");
                btnMarkDelivered.Visible = true;
                btnMarkDelivered.Enabled = true;
            }
        }

        // ======================================================
        // CLEAR
        // ======================================================
        void ClearAfterDelivery()
        {
            cmbBillNo.SelectedIndex = -1;
            txtCustomerName.Clear();
            txtMobile.Clear();
            txtAddress.Clear();
            txtRemarks.Clear();
            cmbDeliveryBoy.SelectedIndex = -1;

            cmbProofType.SelectedIndex = -1;
            txtProofPath.Clear();
            pictureBoxProof.Image = null;

            proofFilePath = "";
            currentDeliveryId = 0;
        }

      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void DeliveryForm_Load_1(object sender, EventArgs e)
        {
            DeliveryForm_Load(sender, e);
        }



        void LoadOutForDeliveryBills()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT d.DeliveryId, d.BillId,d.DeliveryStatus
            FROM Deliveries d
            WHERE d.DeliveryStatus = 'OUT_FOR_DELIVERY'
            ORDER BY d.DeliveryId DESC
        ", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDeliveryStatus.DataSource = dt;
            }
        }

        private void dgvDeliveryStatus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        
            if (e.RowIndex < 0) return;

            currentDeliveryId = Convert.ToInt32(
                dgvDeliveryStatus.Rows[e.RowIndex].Cells["DeliveryId"].Value
            );

            /* string status = dgvDeliveryStatus.Rows[e.RowIndex]
                             .Cells[2].Value.ToString()
                             .Trim().ToUpper();*/

            string status = " ";
            if(dgvDeliveryStatus.Columns.Contains("DeliveryStatus"))
            {
                var cellvalue = dgvDeliveryStatus.Rows[e.RowIndex].Cells["DeliveryStatus"].Value;
                if (cellvalue != null)
                    status = cellvalue.ToString().Trim().ToUpper();
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
        SELECT BillId, DeliveryAddress, Remarks, AgentId,ExpectedDate
        FROM Deliveries
        WHERE DeliveryId=@id", con);

                cmd.Parameters.AddWithValue("@id", currentDeliveryId);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    cmbBillNo.SelectedValue = dr["BillId"];
                    txtAddress.Text = dr["DeliveryAddress"].ToString();
                    txtRemarks.Text = dr["Remarks"].ToString();

                    if (dr["AgentId"] != DBNull.Value)
                        cmbDeliveryBoy.SelectedValue = dr["AgentId"];
                  
                    // ✅ Expected Date Auto Fill
                    if (dr["ExpectedDate"] != DBNull.Value)
                        dtpExpectedDate.Value = Convert.ToDateTime(dr["ExpectedDate"]);
                }
            }

            // reset buttons
            btnResumeOTP.Visible = false;
            btnFailDelivery.Visible = false;

            if (status == "OUT_FOR_DELIVERY")
            {
                btnResumeOTP.Visible = true;
                btnFailDelivery.Visible = true;
            }
        }
          
        

        


        void LoadActiveDeliveries()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                DeliveryId,
                BillId,
                DeliveryStatus,
                DeliveryAddress,
                DeliveryDate
            FROM Deliveries
            WHERE DeliveryStatus = 'OUT_FOR_DELIVERY'
            ORDER BY DeliveryDate DESC
        ", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDeliveryStatus.DataSource = dt;
            }
        }

        private void btnResumeOTP_Click(object sender, EventArgs e)
        {


         
            if (currentDeliveryId == 0)
            {
                MessageBox.Show("Select a delivery from grid");
                return;
            }

          //  string otpFromDb = "";

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
        SELECT OTP
        FROM Deliveries
        WHERE DeliveryId=@id
          AND DeliveryStatus='OUT_FOR_DELIVERY'", con);

                cmd.Parameters.AddWithValue("@id", currentDeliveryId);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    lblCurrentOTP.Text = "Customer OTP : " + result.ToString();
                    lblCurrentOTP.Visible = true;
                }
                else
                {
                    MessageBox.Show("OTP not found or delivery not active");
                    return;
                }
            }

            // 🔥 Show OTP
          

            // 🔥 Open OTP Panel
            pnlFailDelivery.Visible = false;
            pnlProof.Visible = false;
            pnlOTP.Visible = true;
            txtOTP.Clear();
        }
        
        

        private void btnCloseOTP_Click(object sender, EventArgs e)
        {
            pnlOTP.Visible = false;
        }

        private void btnCloseProof_Click(object sender, EventArgs e)
        {
            pnlProof.Visible = false;
        }

        private void btnCloseFail_Click(object sender, EventArgs e)
        {
            pnlFailDelivery.Visible = false;
        }

        private void btnPrintSlip_Click(object sender, EventArgs e)
        {

        }
        private bool SendDeliveryOTP(string toEmail, string customerName, string otp)
        {
            try
            {
                string fromMail = ConfigurationManager.AppSettings["MailFrom"];
                string appPassword = ConfigurationManager.AppSettings["MailPassword"];

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromMail);
                mail.To.Add(toEmail);
                mail.Subject = "Your Delivery OTP";

                mail.Body =
        $@"Dear {customerName},

Your Delivery OTP is: {otp}

Please share this OTP with delivery agent.

Thank you,
ROOT IT ORGANIC PRODUCTS 🌿";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential(fromMail, appPassword);
                smtp.EnableSsl = true;
                smtp.Send(mail);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Email Send Failed:\n" + ex.Message);
                return false;
            }
        }

        private void lblCurrentOTP_Click(object sender, EventArgs e)
        {

        }
    }
}