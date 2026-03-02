using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.ComponentModel.Com2Interop;
using PDFFont = iTextSharp.text.Font;
using PDFRectangle = iTextSharp.text.Rectangle;
namespace OrganicBillingSystem
{
    public partial class BillForm : Form
    {
        int currentBillId = 0;
        int currentProductId = 0;
        decimal currentGstPercent = 0;
        decimal discountAmount = 0;
        decimal finalPayable = 0;
        bool isUpdatingPaid = false;
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DB"].ConnectionString);
        int currentCustomerId = 0;
        decimal grandTotal = 0;
        string baseUnit = "";
        decimal basePrice = 0;
        private string currentBillpdfpath = " ";
       


        public BillForm()
        {
            InitializeComponent();

        }

       
        private void AddGenerateLabelButton()
        {
            // already add pannirundha duplicate varama iruka
            if (dgvItems.Columns["btnGenerateLabel"] != null)
                return;

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            btn.Name = "btnGenerateLabel";
            btn.HeaderText = "Label";
            btn.Text = "Generate";
            btn.UseColumnTextForButtonValue = true;
            btn.Width = 90;

            dgvItems.Columns.Add(btn);
        }

        int GetNextBillNo()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(BillId), 0) + 1 FROM Bills", con);

                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        void CheckCustomerStepCompleted()
        {
            if (!string.IsNullOrWhiteSpace(txtMobile.Text.Trim()) &&
                txtMobile.Text.Trim().Length == 10 &&
                !string.IsNullOrWhiteSpace(txtCustomerName.Text.Trim()) &&
                !string.IsNullOrWhiteSpace(txtEmail.Text.Trim()))
            {
                btnNextToPayment.Visible = true;
            }
            else
            {
                btnNextToPayment.Visible = false;
            }
        }

        private void BillForm_Load(object sender, EventArgs e)
        {
            int nextBillno = GetNextBillNo();
            currentBillId = nextBillno;
            lblCurrentBillNo.Text = "Bill No : " + currentBillId;



            dgvItems.AutoGenerateColumns = false;
            AddGenerateLabelButton();
            cmbUnit.Items.Clear();
            cmbUnit.Items.AddRange(new string[]
                {
                    "GRAM",
                    "KG",
                    "LITER",
                    "MILLI LITER",
                    "PIECE",
                    "BOX",
                    "PACK"


              });


            cmbPaymentMode.Items.Clear();
            cmbPaymentMode.Items.Add("CASH");
            cmbPaymentMode.Items.Add("UPI");
            cmbPaymentMode.Items.Add("Cash On Delivery");
            cmbPaymentMode.SelectedIndex = -1;


            pnlCustomer.Visible = false;
            pnlPayment.Visible = false;
            btnNextToCustomer.Visible = false;
            btnNextToPayment.Visible = false;
            btnSaveBill.Enabled = false;


        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadProductByBarcode();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }

        }



        void LoadProductByBarcode()
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text)) return;
            if (!int.TryParse(txtBarcode.Text.Trim(), out int barcode)) return;


            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT ProductId, ProductName, Unit, Price,GstPercent,IsVariantProduct FROM Products WHERE Barcode=@b", con);

                cmd.Parameters.AddWithValue("@b", txtBarcode.Text.Trim());

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    currentProductId = Convert.ToInt32(dr["ProductId"]);
                    txtProductName.Text = dr["ProductName"].ToString();
                    baseUnit = dr["Unit"].ToString();
                    basePrice = Convert.ToDecimal(dr["Price"]);
                    cmbUnit.Text = baseUnit;
                    txtPrice.Text = basePrice.ToString("0.00");               
                    currentGstPercent = dr["GstPercent"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["GstPercent"]);
                   

                }



                else

                {
                    MessageBox.Show("Product Not Found");
                    ClearProduct();

                }

            }
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            decimal qty;
            if (!decimal.TryParse(txtQuantity.Text, out qty))
                return;
            if (qty <= 0) return;
            decimal amount = CalculateAmount(
                basePrice, baseUnit, cmbUnit.Text, qty);
         
            txtPrice.Text = basePrice.ToString("0.00");
            RecalculateFinalPayable();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {


            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                string.IsNullOrWhiteSpace(txtBarcode.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                cmbUnit.SelectedIndex == -1)
            {
                MessageBox.Show("Enter product details");
                return;
            }

            if (currentProductId == 0)
            {
                MessageBox.Show("Invalid product. Scan barcode again");
                txtBarcode.Focus();
                return;
            }

            // 🔢 SAFE QTY
            if (!decimal.TryParse(txtQuantity.Text, out decimal enteredQty) || enteredQty <= 0)
            {
                MessageBox.Show("Invalid quantity");
                return;
            }

            string billingUnit = cmbUnit.Text;
            decimal pricePerBaseUnit = Convert.ToDecimal(txtPrice.Text);

            // 🔁 CONVERT TO BASE UNIT (🔥 MAIN FIX)
            decimal baseQty = ConvertToBaseQty(enteredQty, billingUnit);

            // 🔴 STOCK CHECK (ONLY BASE UNIT)
            if (!CheckStock(currentProductId, baseQty))
                return;

            // 💰 AMOUNT
            decimal baseAmount = CalculateBaseAmount(
                pricePerBaseUnit,
                enteredQty,
                billingUnit
            );

            decimal gstAmount = Round2(
                (baseAmount * currentGstPercent) / 100);

            decimal finalAmount = Round2(
                baseAmount + gstAmount);

            // 🔁 MERGE SAME PRODUCT + SAME UNIT
            foreach (DataGridViewRow r in dgvItems.Rows)
            {
                if (r.IsNewRow) continue;

                int gridProductId = Convert.ToInt32(r.Cells["colProductId"].Value);
                string gridUnit = r.Cells["colUnit"].Value.ToString();

                if (gridProductId == currentProductId &&
                    gridUnit == billingUnit)
                {
                    decimal oldEnteredQty =
                        Convert.ToDecimal(r.Cells["colQty"].Value);

                    decimal newEnteredQty = oldEnteredQty + enteredQty;

                    decimal mergedBaseQty =
                        ConvertToBaseQty(newEnteredQty, billingUnit);

                    // 🔴 STOCK RECHECK (BASE UNIT)
                    if (!CheckStock(currentProductId, mergedBaseQty))
                        return;

                    decimal mergedBaseAmount =
                        CalculateBaseAmount(pricePerBaseUnit, newEnteredQty, billingUnit);

                    decimal mergedGst =
                        Math.Round((mergedBaseAmount * currentGstPercent) / 100, 2);

                    r.Cells["colQty"].Value = newEnteredQty;
                    r.Cells["colGstAmount"].Value = mergedGst;
                    r.Cells["colAmount"].Value = mergedBaseAmount + mergedGst;

                    CalculateTotal();
                    ClearProduct();
                    return;
                }
            }

            // ➕ ADD NEW ROW
            int rowIndex = dgvItems.Rows.Add();
            DataGridViewRow row = dgvItems.Rows[rowIndex];

            row.Cells["colProductId"].Value = currentProductId;
            row.Cells["colProductName"].Value = txtProductName.Text;
            row.Cells["colBarcode"].Value = txtBarcode.Text;
            row.Cells["colUnit"].Value = billingUnit;
            row.Cells["colQty"].Value = enteredQty;          // UI qty
            row.Cells["colPrice"].Value = pricePerBaseUnit;
            row.Cells["colGstPercent"].Value = currentGstPercent;
            row.Cells["colGstAmount"].Value = gstAmount;
            row.Cells["colAmount"].Value = finalAmount;

            // 🔴 LOW STOCK ROW COLOR
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT AvailableStock, LowStockLimit FROM Inventory WHERE ProductId=@pid", con);

                cmd.Parameters.AddWithValue("@pid", currentProductId);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    decimal available = Convert.ToDecimal(dr["AvailableStock"]);
                    decimal lowLimit = Convert.ToDecimal(dr["LowStockLimit"]);

                    if (available <= lowLimit)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }

            CalculateTotal();
            ClearProduct();
           /// clear product entry fields
            txtProductName.Clear();
            txtBarcode.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();

            if(dgvItems.Rows.Count >0)
            {
                btnNextToCustomer.Visible = true;

                 
            }
        }


        void RecalculateFinalPayable()
        {
            decimal total = 0;
            decimal.TryParse(txtTotal.Text, out total);

            decimal discountPercent = 0;

            if (txtCustomerType.Text == "Regular Customer")
                discountPercent = 5;

            discountAmount = Round2((total * discountPercent) / 100);
            finalPayable = Round2(total - discountAmount);
            txtDiscount.Text = discountAmount.ToString("0.00");
            txtFinalPayAmount.Text = finalPayable.ToString("0.00");
        }



        private void CalculateTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["colAmount"].Value != null)

                    total += Round2(Convert.ToDecimal(row.Cells["colAmount"].Value));
            }
            total = Round2(total);
            txtTotal.Text = total.ToString("0.00");
            RecalculateFinalPayable();
        }


        bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        void ValidateEmailLive()
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.BackColor = Color.White;
                return;
            }

            if (!IsValidEmail(txtEmail.Text.Trim()))
            {
                txtEmail.BackColor = Color.MistyRose;   // Light red
            }
            else
            {
                txtEmail.BackColor = Color.Honeydew;    // Light green
            }
        }

        bool IsDuplicateEmail(string email)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Customers WHERE Email=@e AND CustomerId<>@id",
                    con);

                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@id", currentCustomerId);

                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }

        private void btnSaveBill_Click(object sender, EventArgs e)
        {
            int itemCount = dgvItems.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow);

            // 🔴 Validation
            if (string.IsNullOrWhiteSpace(txtMobile.Text) || txtMobile.Text.Trim().Length != 10)
            {
                MessageBox.Show("Please  Enter Valid  Mobile Number");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please  Enter customer name");
                return;
            }

            if(string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please Enter Email ID");
                return;
            }
            if(!IsValidEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("Enter Valid Email ID");
                return;
            }
            if(IsDuplicateEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show("This Email ID Already exist for another customer");
                txtEmail.Focus();
                return;
            }

            if (itemCount == 0)
            {
                MessageBox.Show(" Please Add At Least One Product Before Saving Bill");
                return;
            }


            if (cmbPaymentMode.SelectedIndex == -1 ||
                cmbPaymentStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please Select Payment Mode And Payement Status Details");
                return;
            }



            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();
                SqlTransaction tr = con.BeginTransaction();

                try
                {
                    // ==============================
                    // 1️⃣ NEW CUSTOMER INSERT
                    // ==============================
                    if (currentCustomerId == 0)
                    {
                        SqlCommand custCmd = new SqlCommand(
                            @"INSERT INTO Customers (Mobile, CustomerName, Email, CreatedDate)
          VALUES (@m, @n, @e, GETDATE());
          SELECT SCOPE_IDENTITY();", con, tr);

                        custCmd.Parameters.AddWithValue("@m", txtMobile.Text.Trim());
                        custCmd.Parameters.AddWithValue("@n", txtCustomerName.Text.Trim());
                        custCmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());

                        currentCustomerId = Convert.ToInt32(custCmd.ExecuteScalar());
                    }
                    else
                    {
                        SqlCommand updCmd = new SqlCommand(
                            @"UPDATE Customers
          SET CustomerName = @n,
              Email = @e
          WHERE CustomerId = @id", con, tr);

                        updCmd.Parameters.AddWithValue("@n", txtCustomerName.Text.Trim());
                        updCmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                        updCmd.Parameters.AddWithValue("@id", currentCustomerId);

                        updCmd.ExecuteNonQuery();
                    }

                    // ==============================
                    // 2️⃣ CALCULATE GRAND TOTAL
                    // ==============================
                    grandTotal = 0;

                    foreach (DataGridViewRow row in dgvItems.Rows)
                    {
                        if (row.IsNewRow) continue;
                        grandTotal += Convert.ToDecimal(row.Cells["colAmount"].Value);
                    }

                    txtTotal.Text = grandTotal.ToString("0.00");

                    //DISCOUNT AMOUNT
                    decimal discountPercent = 0;
                    if (txtCustomerType.Text == "Regular Customer")
                    {
                        discountPercent = 5;
                    }
                    discountAmount =Round2( (grandTotal * discountPercent) / 100);
                    finalPayable =Round2( grandTotal - discountAmount);
                    txtDiscount.Text = discountAmount.ToString("0.00");
                    txtFinalPayAmount.Text = finalPayable.ToString("0.00");



                    // ==============================
                    // 3️⃣ INSERT BILL
                    // ==============================

                    decimal paidAmount = 0;
                    decimal.TryParse(txtPaidAmount.Text, out paidAmount);
                    decimal finalRounded = Round2(finalPayable);
                    decimal paidRounded = Round2(paidAmount);
                    decimal balanceAmount = Round2(finalRounded - paidAmount);
                    if (balanceAmount < 0 && balanceAmount > -0.05m)
                    {
                        balanceAmount = 0;
                    }
                    txtBalanceAmount.Text = balanceAmount.ToString("0.00");
                    // ✅ COD LOGIC – INSERT HERE
                    string paymentMode = cmbPaymentMode.Text;

                    if (paymentMode == "Cash On Delivery")
                    {
                        paidAmount = 0;
                        paidRounded = 0;
                        balanceAmount = finalRounded;
                        txtPaidAmount.Text = "0.00";
                        txtBalanceAmount.Text = balanceAmount.ToString("0.00");
                    }
                    string paymentStatus = balanceAmount == 0 ? "PAID" : "PENDING";
                    SqlCommand billCmd = new SqlCommand(
                        @"INSERT INTO Bills
                  (CustomerId, BillDate, TotalAmount,PaidAmount,BalanceAmount, PaymentMode, PaymentStatus)
                  VALUES (@cid, GETDATE(), @total,@paid,@balance, @pmode, @pstatus);
                  SELECT SCOPE_IDENTITY();", con, tr);

                    billCmd.Parameters.AddWithValue("@cid", currentCustomerId);
                    billCmd.Parameters.AddWithValue("@total", finalRounded);
                    billCmd.Parameters.AddWithValue("@paid", paidRounded);
                    billCmd.Parameters.AddWithValue("@balance", balanceAmount);
                    billCmd.Parameters.AddWithValue("@pmode", cmbPaymentMode.Text);
                    billCmd.Parameters.AddWithValue("@pstatus", cmbPaymentStatus.Text);

                    int billId = Convert.ToInt32(billCmd.ExecuteScalar());
                    currentBillId = billId;
                    lblCurrentBillNo.Text = "Bill No :  " + currentBillId;

                    // ==============================
                    // 4️⃣ INSERT BILL ITEMS
                    // ==============================
                    foreach (DataGridViewRow row in dgvItems.Rows)
                    {// 🔹 ProductId SAFE
                        if (row.Cells["colProductId"].Value == null) continue;
                        if (!int.TryParse(row.Cells["colProductId"].Value.ToString(), out int productId))
                            continue;

                        // 🔹 Product Name SAFE
                        if (row.Cells["colProductName"].Value == null) continue;
                        string productName = row.Cells["colProductName"].Value.ToString().Trim();
                        if (productName == "") continue;

                        // 🔹 Unit SAFE
                        if (row.Cells["colUnit"].Value == null) continue;
                        string unit = row.Cells["colUnit"].Value.ToString();

                        // 🔹 Qty SAFE
                        if (row.Cells["colQty"].Value == null) continue;
                        if (!decimal.TryParse(row.Cells["colQty"].Value.ToString(), out decimal qty))
                            continue;
                        if (qty <= 0) continue;

                        // 🔹 Price SAFE
                        if (row.Cells["colPrice"].Value == null) continue;
                        decimal price = Convert.ToDecimal(row.Cells["colPrice"].Value);

                        // 🔹 GST % SAFE
                        decimal gstp = row.Cells["colGstPercent"].Value == null
                            ? 0
                            : Convert.ToDecimal(row.Cells["colGstPercent"].Value);

                        // 🔹 GST Amount SAFE
                        decimal gsta = row.Cells["colGstAmount"].Value == null
                            ? 0
                            : Convert.ToDecimal(row.Cells["colGstAmount"].Value);

                        // 🔹 Amount SAFE
                        if (row.Cells["colAmount"].Value == null) continue;
                        decimal amt = Convert.ToDecimal(row.Cells["colAmount"].Value);




                        SqlCommand itemCmd = new SqlCommand(
                          @"INSERT INTO BillItems(BillId,ProductId,ProductName,Unit,Quantity,Price,GstPercent,GstAmount,Amount)VALUES 
                         (@bid,@pid,@pname,@unit,@qty,@price,@gstp,@gsta,@amt)", con, tr);

                        itemCmd.Parameters.AddWithValue("@bid", billId);
                        itemCmd.Parameters.AddWithValue("@pid", productId);
                        itemCmd.Parameters.AddWithValue("@pname", productName);
                        itemCmd.Parameters.AddWithValue("@unit", unit);
                        itemCmd.Parameters.AddWithValue("@qty", qty);
                        itemCmd.Parameters.AddWithValue("@price", price);
                        itemCmd.Parameters.AddWithValue("@amt", amt);
                        itemCmd.Parameters.AddWithValue("@gstp", gstp);
                        itemCmd.Parameters.AddWithValue("@gsta", gsta);
                        itemCmd.ExecuteNonQuery();
                        UpdateCustomerProductCycle(currentCustomerId, productId, DateTime.Now);
                    }
                    // ✅ FINALIZE HOLD BILL (REMOVE FROM PENDING LIST)
                    SqlCommand finishCmd = new SqlCommand(@"
UPDATE Bills
SET  
    PaidAmount = @paid,
    BalanceAmount = @balance,
    PaymentMode = @mode,
    PaymentStatus = CASE 
                       WHEN @balance=0 
                          THEN 'PAID' 
                              ELSE 'PENDING'
                                END,
      BillStatus='COMPLETED'
 WHERE BillId=@bid", con, tr);


                    finishCmd.Parameters.AddWithValue("@paid", Convert.ToDecimal(txtPaidAmount.Text));
                    finishCmd.Parameters.AddWithValue("@balance", Convert.ToDecimal(txtBalanceAmount.Text));
                    finishCmd.Parameters.AddWithValue("@mode", cmbPaymentMode.Text);
                    finishCmd.Parameters.AddWithValue("@bid", billId);

                    finishCmd.ExecuteNonQuery();

                    // 45 REDUCE INVENTORY STOCK
                    foreach (DataGridViewRow row in dgvItems.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["colProductId"].Value == null) continue;
                        int productId = Convert.ToInt32(row.Cells["colProductId"].Value);

                        // 🔹 ENTERED QTY (UI)
                        decimal enteredQty = Convert.ToDecimal(row.Cells["colQty"].Value);

                        // 🔹 BILLING UNIT (GRAM / KG / ML / etc)
                        string unit = row.Cells["colUnit"].Value.ToString();

                        // 🔁 CONVERT TO BASE UNIT (KG / LITER / PIECE)
                        decimal baseQty = ConvertToBaseQty(enteredQty, unit);

                        // 🔻 UPDATE INVENTORY USING BASE UNIT ONLY
                        SqlCommand stockCmd = new SqlCommand(@"
UPDATE Inventory
SET AvailableStock = AvailableStock - @qty
WHERE ProductId = @pid", con, tr);

                        stockCmd.Parameters.AddWithValue("@pid", productId);
                        stockCmd.Parameters.AddWithValue("@qty", baseQty);   // ✅ BASE UNIT QTY

                        stockCmd.ExecuteNonQuery();
                    }



                    tr.Commit();
                    GenerateBillPDF(billId);
                    

                    DialogResult dr = MessageBox.Show(
    "Bill saved successfully.\nDo you want to share bill?",
    "Share Bill",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

                    if (dr == DialogResult.Yes)
                    {
                        


                        ShareBillForm frm = new ShareBillForm();
                        frm.SetBillDetails(billId,
                           txtMobile.Text.Trim(),
                           txtEmail.Text.Trim()
                           

                           );


                        frm.ShowDialog();
                    }


                   if(chkSubscribe.Checked)
                    {
                        SubscriptionForm subform = new SubscriptionForm();
                        subform.ShowDialog();
                    }
                    
                    // ==============================
                    // 5️⃣ CLEAR FORM
                    // ==============================
                    ClearEntryFieldsOnly();
                    ClearProduct();
                    pnlCustomer.Visible = false;
                    pnlPayment.Visible = false;
                    btnNextToCustomer.Visible = false;
                    btnNextToPayment.Visible = false;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    MessageBox.Show(ex.Message);
                }
            }
           // CheckAndSendReminders();
        }


       


        private void ClearBillForm()
        {
            txtMobile.Clear();
            txtCustomerName.Clear();
            txtCustomerType.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            txtTotal.Clear();
            txtEmail.Clear();
            

            cmbPaymentMode.SelectedIndex = -1;
            cmbPaymentStatus.SelectedIndex = -1;

            dgvItems.Rows.Clear();
            currentCustomerId = 0;
            grandTotal = 0;
            discountAmount = 0;
            finalPayable = 0;
            txtDiscount.Text = " 0.00";
            txtFinalPayAmount.Text = "0.00";
            txtPaidAmount.Text = "0.00";
            txtBalanceAmount.Text = "0.00";


        }


        void ClearProduct()
        {
            txtBarcode.Clear();
            txtProductName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            cmbUnit.SelectedIndex = -1;
            txtBarcode.Focus();
          

        }

        bool CheckStock(int productId, decimal billQty)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
SELECT AvailableStock, LowStockLimit 
FROM Inventory 
WHERE ProductId=@pid", con);

                cmd.Parameters.AddWithValue("@pid", productId);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (!dr.Read())
                {
                    MessageBox.Show("Inventory not set for THIS Products");
                    return false;
                }

                decimal available = Convert.ToDecimal(dr["AvailableStock"]);
                decimal low = Convert.ToDecimal(dr["LowStockLimit"]);

                // ❌ NO STOCK
                if (available <= 0)
                {
                    MessageBox.Show("❌ Stock not available for this product");

                    return false;
                }

                // ❌ BILL QTY > STOCK
                if (billQty > available)
                {
                    MessageBox.Show(
                        $"Entered quantity exceeds stock!\nAvailable (Base Unit) : {available}", "Stock Error",
                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;

                }
                // ⚠ LOW STOCK WARNING
                if ((available - billQty) <= low)
                {
                    MessageBox.Show(
                        $"⚠ Low stock warning!\nAvailable Stock : {available - billQty}",
                        "Low Stock Alert",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                return true;
            }
        }





        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (txtMobile.Text.Trim().Length != 10)
            {
                MessageBox.Show("Enter valid mobile number");
                return;
            }

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                // 1️⃣ CHECK CUSTOMER
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT CustomerId, CustomerName,Email FROM Customers WHERE Mobile=@mobile",
                    con);

                checkCmd.Parameters.AddWithValue("@mobile", txtMobile.Text.Trim());

                SqlDataReader dr = checkCmd.ExecuteReader();

                if (dr.Read())
                {
                    // ✅ EXISTING CUSTOMER
                    currentCustomerId = Convert.ToInt32(dr["CustomerId"]);
                    txtCustomerName.Text = dr["CustomerName"].ToString();
                    txtEmail.Text = dr["Email"] == DBNull.Value ? "" : dr["Email"].ToString();
                    txtCustomerType.Text = "Regular Customer";
                    RecalculateFinalPayable();
                    dr.Close();

                    //update visit
                    SqlCommand VisitCmd = new SqlCommand(@"
                                  UPDATE Customers 
                       SET VisitCount=ISNULL(VisitCount,0)+1,LastVisit=GETDATE() WHERE CustomerID=@id", con);
                    VisitCmd.Parameters.AddWithValue("@id", currentCustomerId);
                    VisitCmd.ExecuteNonQuery();
                }
                else
                {
                    dr.Close();
                    // ❌ NEW CUSTOMER
                    currentCustomerId = 0;
                    txtCustomerName.Clear();
                    txtEmail.Clear();
                    txtCustomerType.Text = "New Customer";
                    RecalculateFinalPayable();
                    MessageBox.Show("New Customer Please enter name and email");
                    if (!string.IsNullOrWhiteSpace(txtCustomerName.Text.Trim()) && !string.IsNullOrWhiteSpace(txtEmail.Text.Trim()))
                    {
                        btnNextToPayment.Visible = true;
                    }


                }

            }

        }

        decimal CalculateAmount(decimal basePrice, string baseUnit, string billUnit, decimal qty)
        {
            decimal convertedQty = qty;

            // 🔹 WEIGHT UNITS
            if (baseUnit == "KG")
            {
                if (billUnit == "GRAM")
                    convertedQty = qty / 1000m;
                else if (billUnit == "KG")
                    convertedQty = qty;
            }

            // 🔹 LIQUID UNITS
            else if (baseUnit == "LITER")
            {
                if (billUnit == "ML")
                    convertedQty = qty / 1000m;
                else if (billUnit == "LITER")
                    convertedQty = qty;
            }

            // 🔹 COUNT UNITS
            else if (baseUnit == "PIECE" ||
                     baseUnit == "PACK" ||
                     baseUnit == "BUNDLE")
            {
                convertedQty = qty; // no conversion
            }

            return basePrice * convertedQty;
        }


        private void dgvItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Check Generate button column
            if (dgvItems.Columns[e.ColumnIndex].Name == "btnGenerateLabel")
            {
                // 🔹 Fetch row values
                string productName = dgvItems.Rows[e.RowIndex].Cells["colProductName"].Value.ToString();
                string barcode = dgvItems.Rows[e.RowIndex].Cells["colBarcode"].Value.ToString();
                string unit = dgvItems.Rows[e.RowIndex].Cells["colUnit"].Value.ToString();
                decimal quantity = Convert.ToDecimal(dgvItems.Rows[e.RowIndex].Cells["colQty"].Value);
                decimal rate = Convert.ToDecimal(dgvItems.Rows[e.RowIndex].Cells["colPrice"].Value);
                decimal amount = Convert.ToDecimal(dgvItems.Rows[e.RowIndex].Cells["colAmount"].Value);

                // 🔹 Temporary check (testing)
                MessageBox.Show(
                    $"Product : {productName}\n" +
                    $"Barcode : {barcode}\n" +
                    $"Unit    : {unit}\n" +
                    $"Rate    : {rate}\n" +
                     $"Qty     : {quantity}\n" +
                    $"Amount  : {amount}",
                    "Label Data"
                );

                GenerateSmallBillPDF(productName, barcode, unit, quantity, rate, amount);

                // 👉 NEXT STEP-la indha data vechu PDF generate pannuvom
            }
        }

        private void dgvItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvItems.Columns[e.ColumnIndex].Name == "colQty" ||
                dgvItems.Columns[e.ColumnIndex].Name == "colPrice")
            {
                var row = dgvItems.Rows[e.RowIndex];

                if (row.Cells["colQty"].Value == null ||
                    row.Cells["colPrice"].Value == null)
                    return;

                if (!decimal.TryParse(row.Cells["colQty"].Value.ToString(), out decimal qty))
                    return;

                if (!decimal.TryParse(row.Cells["colPrice"].Value.ToString(), out decimal price))
                    return;

                decimal gstPercent = row.Cells["colGstPercent"].Value == null
                    ? 0
                    : Convert.ToDecimal(row.Cells["colGstPercent"].Value);

                decimal baseAmount = Round2(qty * price);
                decimal gstAmount = Round2((baseAmount * gstPercent) / 100);

                row.Cells["colGstAmount"].Value = gstAmount;
                row.Cells["colAmount"].Value = Round2(baseAmount + gstAmount);

                CalculateTotal();
            }
        }
        

        private void cmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        { 
            // 🔹 Quantity calculation (only if qty entered)
            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
                return;

            if (!decimal.TryParse(txtQuantity.Text, out decimal qty))
                return;

            decimal amount = CalculateAmount(
                basePrice,
                baseUnit,
                cmbUnit.Text,
                qty);

            txtPrice.Text = basePrice.ToString("0.00");

            RecalculateFinalPayable();
        

    }


        public class ComboboxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }


        private void cmbPaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableSaveButton();

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }

            if (txtMobile.Text.Length >= 10 && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;

            }

        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {

            // 🔴 No row selected
            if (!dgvItems.Focused && dgvItems.SelectedRows.Count == 0)
            {
                // MessageBox.Show("Select an item to delete");
                return;
            }

            // Confirmation
            DialogResult dr = MessageBox.Show(
                "Are you sure you want to delete this item?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dr == DialogResult.No)
                return;

            // Delete selected row
            dgvItems.Rows.Remove(dgvItems.SelectedRows[0]);

            // Recalculate total
            CalculateTotal();
        }



        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }


        private void txtPaidAmount_TextChanged(object sender, EventArgs e)
        {
            if (isUpdatingPaid) return;

            if (finalPayable <= 0)
                RecalculateFinalPayable();

            if (string.IsNullOrWhiteSpace(txtPaidAmount.Text))
            {
                txtBalanceAmount.Text = finalPayable.ToString("0.00");
                return;
            }

            decimal paid;
            if (!decimal.TryParse(txtPaidAmount.Text, out paid))
                return;

            if (paid > finalPayable)
            {
                isUpdatingPaid = true;
                MessageBox.Show("Paid amount cannot exceed payable amount");
                txtPaidAmount.Text = finalPayable.ToString("0.00");
                txtPaidAmount.SelectionStart = txtPaidAmount.Text.Length;
                isUpdatingPaid = false;
                return;
            }

            decimal balance = Round2(finalPayable - paid);
            if (balance < 0 && balance > -0.05m)
                balance = 0;

            isUpdatingPaid = true;
            txtBalanceAmount.Text = balance.ToString("0.00");
            isUpdatingPaid = false;
        }


        private void txtBalanceAmount_TextChanged(object sender, EventArgs e)
        {


        }
      


        void GenerateSmallBillPDF(
    string product,
    string barcode,
    string unit,
    decimal qty,
    decimal rate,
    decimal amount
)
        {
            try
            {
                string folderPath = @"C:\ProductLabels";
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string filePath = folderPath +
                    $"\\{product}_{DateTime.Now.Ticks}.pdf";

                // 🔹 SMALL RECEIPT SIZE
                iTextSharp.text.Rectangle pageSize = new iTextSharp.text.Rectangle(230, 160);

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    Document doc = new Document(pageSize, 10, 10, 10, 10);
                    PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    var titleFont =
                        FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9);
                    var normalFont =
                        FontFactory.GetFont(FontFactory.HELVETICA, 8);

                    // 🔹 STORE NAME
                    Paragraph store =
                        new Paragraph("Organic Products Store\n", titleFont);
                    store.Alignment = Element.ALIGN_CENTER;
                    doc.Add(store);

                    doc.Add(new Paragraph(product, titleFont));
                    doc.Add(new Paragraph($"Rate : ₹{rate}/Kg", normalFont));
                    doc.Add(new Paragraph($"Qty  : {qty} {unit}", normalFont));
                    doc.Add(new Paragraph($"Amount : ₹{amount}", titleFont));
                    doc.Add(new Paragraph("\n"));

                    // 🔹 BARCODE TEXT (Simple)

                    Barcode128 barcode128 = new Barcode128();
                    barcode128.Code = barcode;
                    barcode128.CodeType = Barcode.CODE128;
                    barcode128.BarHeight = 35f;
                    barcode128.X = 1.2f;

                    iTextSharp.text.Image barcodeImg =
                        barcode128.CreateImageWithBarcode(
                            writer.DirectContent,
                            BaseColor.Black,
                            BaseColor.Black
                        );

                    barcodeImg.Alignment = Element.ALIGN_CENTER;
                    barcodeImg.ScalePercent(100);
                    doc.Add(barcodeImg);
                    doc.Close();
                }

                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Small Bill Error : " + ex.Message);
            }
        }


        private string FormatUnit(string unit)
        {
            switch (unit)
            {
                case "GRAM": return "g";
                case "KG": return "kg";
                case "ML": return "ml";
                case "LITER": return "L";
                case "PIECE": return "pcs";
                case "BUNDLE": return "bundle";
                default: return unit;
              }
        }

        private void GenerateBillPDF(int billId)
        {
            try
            {
                string folderPath = @"C:\Bills";
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string filePath = folderPath + "\\Bill_" + billId + ".pdf";
                currentBillpdfpath = filePath;

                // 🔹 THERMAL BILL SIZE (58mm)
                PDFRectangle pageSize = new PDFRectangle(220, 900);

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                using (Document doc = new Document(pageSize,8, 8, 8, 8))
                {
                    PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    PDFFont bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9);
                    PDFFont normal = FontFactory.GetFont(FontFactory.HELVETICA, 6);


                    // 🔹 HEADER
                    doc.Add(new Paragraph("ROOT IT ORGANIC PRODUCTS", bold)
                    { Alignment = Element.ALIGN_CENTER });

                    doc.Add(new Paragraph($" BILL NO : {billId}  ", bold)
                    { Alignment = Element.ALIGN_CENTER });

                    doc.Add(new Paragraph("--------------------------------------------------"));

                    // 🔹 CUSTOMER DETAILS
                    string customerName = string.IsNullOrWhiteSpace(txtCustomerName.Text) ? "New Customer" : txtCustomerName.Text;
                    string mobile = string.IsNullOrWhiteSpace(txtMobile.Text) ? "-" : txtMobile.Text;

                    doc.Add(new Paragraph($"Customer Name   : {customerName}", bold));
                    doc.Add(new Paragraph($"Mobile Number   : {mobile}", bold));
                    doc.Add(new Paragraph($"Date     : {DateTime.Now:dd-MMM-yyyy}", bold));
                    doc.Add(new Paragraph($"Time     : {DateTime.Now:hh:mm tt}", bold));

                    doc.Add(new Paragraph("--------------------------------------------------"));

                    // 🔹 ITEM TABLE (WITH UNIT, GST%)
                    PdfPTable table = new PdfPTable(6);
                    float[] columnWidths = { 15f, 25f, 12f, 15f, 18f, 17f };
                   // float[] columnWidths = { 9f, 30f, 11f, 12f, 10f, 13f };
                    table.WidthPercentage = 100;
                    table.SetWidths(columnWidths);



                    void AddCell(string text, PDFFont font, int align)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(text, font));
                        cell.Border = PDFRectangle.NO_BORDER;
                        cell.HorizontalAlignment = align;
                        cell.PaddingBottom = 4;
                        cell.NoWrap = false;
                        table.AddCell(cell);
                    }

                    // 🔹 TABLE HEADER
                    AddCell("SNO", bold, Element.ALIGN_LEFT);
                    AddCell("PRODUCT", bold, Element.ALIGN_LEFT);
                    AddCell("QTY", bold, Element.ALIGN_RIGHT);
                    AddCell("RATE", bold, Element.ALIGN_CENTER);
                    AddCell("GST%", bold, Element.ALIGN_RIGHT);
                    AddCell("AMT", bold, Element.ALIGN_RIGHT);

                    int sno = 1;


                    foreach (DataGridViewRow row in dgvItems.Rows)
                    {
                        if (row.IsNewRow) continue;

                        AddCell(sno.ToString(), normal, Element.ALIGN_LEFT);
                        AddCell(row.Cells["colProductName"].Value?.ToString() ?? "", normal, Element.ALIGN_LEFT);
                       
                        string qty = row.Cells["colQty"].Value.ToString() ?? "0";
                        string unit = FormatUnit(row.Cells["colUnit"].Value.ToString() ?? " ");
                        AddCell(/*$"{qty} {unit}"*/ qty + unit, normal, Element.ALIGN_RIGHT);
                     
                        AddCell(row.Cells["colPrice"].Value?.ToString() ?? "0", normal, Element.ALIGN_RIGHT);
                        AddCell(row.Cells["colGstPercent"].Value?.ToString() ?? "0", normal, Element.ALIGN_RIGHT);
                        AddCell(row.Cells["colAmount"].Value?.ToString() ?? "0", normal, Element.ALIGN_RIGHT);

                        sno++;
                    }

                    doc.Add(table);

                    doc.Add(new Paragraph("--------------------------------------------------"));

                    // 🔹 TOTAL SECTION (UNCHANGED LOGIC)
                    decimal total = 0, paid = 0, balance = 0;
                    decimal.TryParse(txtTotal.Text, out total);
                    decimal.TryParse(txtPaidAmount.Text, out paid);
                    decimal.TryParse(txtBalanceAmount.Text, out balance);


                    doc.Add(new Paragraph($"Total Amount : {total:0.00}", bold));
                    doc.Add(new Paragraph("--------------------------------------------------"));
                    doc.Add(new Paragraph("GST Included", bold));
                    doc.Add(new Paragraph($"Discount     : {discountAmount}", bold));
                    doc.Add(new Paragraph("--------------------------------------------------"));
                    doc.Add(new Paragraph($"Pay Final Amount :{Round2(finalPayable):0.00}", bold));
                    doc.Add(new Paragraph("--------------------------------------------------"));
                    doc.Add(new Paragraph("THANK YOU", bold)
                    { Alignment = Element.ALIGN_CENTER });

                    doc.Close();
                }

                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF Error : " + ex.Message);
            }
        }



        // 🔁 Convert entered qty to base unit
        private decimal ConvertToBaseQty(decimal qty, string unit)
        {
            switch (unit.ToUpper())
            {
                case "GRAM": return qty / 1000m;
                case "KG": return qty;

                case "ML": return qty / 1000m;
                case "LITER": return qty;

                case "PIECE":
                case "PACK":
                case "BUNDLE": return qty;

                default: return qty;
            }
        }

        // 💰 Amount calculation (base-unit safe)
        private decimal CalculateBaseAmount(
            decimal pricePerBaseUnit,
            decimal enteredQty,
            string billingUnit)
        {
            decimal baseQty = ConvertToBaseQty(enteredQty, billingUnit);
            return baseQty * pricePerBaseUnit;
        }


        decimal Round2(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            if (currentBillId == 0)
            {
                MessageBox.Show("Save Bill Before Delivery");
               
            }

            DeliveryForm frm = new DeliveryForm();
            frm.OpenFromBilling(currentBillId);
           //rm.TempCustomerName = txtCustomerName.Text;
           //rm.TempMobile = txtMobile.Text;
            
            frm.ShowDialog();
        }

        private void btnNewBill_Click(object sender, EventArgs e)
        {
            ClearBillForm();
            txtMobile.Focus();
            currentBillId = GetNextBillNo();
            lblCurrentBillNo.Text = "Bill No : " + currentBillId;
        }

        void ClearEntryFieldsOnly()
        {
            txtProductName.Clear();
            txtBarcode.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();

            dgvItems.Rows.Clear();

            txtPaidAmount.Text = "0";
            txtBalanceAmount.Text = "0";

        }

        private void BillForm_Load_1(object sender, EventArgs e)
        {

        }

        private void txtMobile_TextChanged(object sender, EventArgs e)
        {
            if(txtMobile.Text.Length>10)
            {
                txtMobile.Text = txtMobile.Text.Substring(0, 10);
                txtMobile.SelectionStart = txtMobile.Text.Length;
            }
            CheckCustomerStepCompleted();
        }

        private void txtCustomerName_TextChanged(object sender, EventArgs e)
        {
            CheckCustomerStepCompleted();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void BillForm_Load_2(object sender, EventArgs e)
        {

        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void chkSubscribe_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSubscribe.Checked)
            {
                if (currentCustomerId == 0)
                {
                    MessageBox.Show("Please select customer first.");
                    chkSubscribe.Checked = false;
                    return;
                }

                SubscriptionForm frm = new SubscriptionForm();
                frm.CustomerId = currentCustomerId;
                frm.CustomerName = txtCustomerName.Text.Trim();
                frm.Email = txtEmail.Text.Trim();
                frm.ShowDialog();
            }
        }


        void UpdateCustomerProductCycle(int customerId, int productId, DateTime billDate)
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                con.Open();

                SqlCommand checkCmd = new SqlCommand(@"
        SELECT Id, LastPurchaseDate 
        FROM CustomerProductCycle
        WHERE CustomerId=@cid AND ProductId=@pid", con);

                checkCmd.Parameters.AddWithValue("@cid", customerId);
                checkCmd.Parameters.AddWithValue("@pid", productId);

                SqlDataReader dr = checkCmd.ExecuteReader();

                if (dr.Read())
                {
                    int id = Convert.ToInt32(dr["Id"]);
                    DateTime lastDate = Convert.ToDateTime(dr["LastPurchaseDate"]);
                    dr.Close();

                    int gapDays = (billDate.Date - lastDate.Date).Days;

                    // 🔴 VERY IMPORTANT
                    if (gapDays > 0)
                    {
                        DateTime nextReminder = billDate.Date.AddDays(gapDays);

                        SqlCommand updateCmd = new SqlCommand(@"
                UPDATE CustomerProductCycle
                SET PreviousPurchaseDate=@prev,
                    LastPurchaseDate=@last,
                    DaysGap=@gap,
                    NextReminderDate=@next,
                    ReminderSent=0
                WHERE Id=@id", con);

                        updateCmd.Parameters.AddWithValue("@prev", lastDate.Date);
                        updateCmd.Parameters.AddWithValue("@last", billDate.Date);
                        updateCmd.Parameters.AddWithValue("@gap", gapDays);
                        updateCmd.Parameters.AddWithValue("@next", nextReminder);
                        updateCmd.Parameters.AddWithValue("@id", id);

                        updateCmd.ExecuteNonQuery();
                    }
                    // If gapDays == 0 → Do nothing (same day purchase)
                }
                else
                {
                    dr.Close();

                    // 🔹 First Purchase → No reminder yet
                    SqlCommand insertCmd = new SqlCommand(@"
            INSERT INTO CustomerProductCycle
            (CustomerId, ProductId, LastPurchaseDate, ReminderSent)
            VALUES (@cid, @pid, @last, 0)", con);

                    insertCmd.Parameters.AddWithValue("@cid", customerId);
                    insertCmd.Parameters.AddWithValue("@pid", productId);
                    insertCmd.Parameters.AddWithValue("@last", billDate.Date);

                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public decimal Price { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

       

        private void pnlVarients_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            int cursor = txtEmail.SelectionStart;
            txtEmail.Text.ToLower();
            txtEmail.SelectionStart = cursor;
            ValidateEmailLive();
            CheckCustomerStepCompleted();
        }

        private void txtMobile_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.Control && e.KeyCode==Keys.V)
            {
                e.SuppressKeyPress = true;
            }

        }

        void LoadProductListPanel()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
            SELECT 
                Barcode,
                ProductName,
                Price
            FROM Products
            ORDER BY ProductName", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProductList.DataSource = dt;
            }
        }

        private void btnViewProduct_Click(object sender, EventArgs e)
        {
            LoadProductListPanel();
            pnlProductList.Visible = true;
            pnlProductList.BringToFront();
        }

        private void btnCloseProductPanel_Click(object sender, EventArgs e)
        {
            pnlProductList.Visible = false;
        }

        private void dgvProductList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvProductList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
         
            try
            {
                if (e.RowIndex < 0) return; // header click avoid

                DataGridViewRow row = dgvProductList.Rows[e.RowIndex];

                if (row.Cells["Barcode"].Value != null)
                {
                    txtBarcode.Text = row.Cells["Barcode"].Value.ToString();
                    txtBarcode.Focus(); // cursor back to barcode box
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting product: " + ex.Message);
            }
        }

        private void txtCustomerType_TextChanged(object sender, EventArgs e)
        {
            CheckCustomerStepCompleted();
        }

        private void btnNextToCustomer_Click(object sender, EventArgs e)
        {
            if(dgvItems.Rows.Count==0)
            {
                MessageBox.Show("Add at least one product");
                return;
            }
            pnlCustomer.Visible = true;
            btnNextToCustomer.Visible = false;
        }

        private void btnNextToPayment_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Fill Customer Details");
                return;
            }
            if(string.IsNullOrWhiteSpace(txtCustomerType.Text))
            {
                return;
            }
            if(string.IsNullOrWhiteSpace(txtMobile.Text))
            {
                return;
            }
            if(string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                return;
            }
            pnlPayment.Visible = true;
            btnNextToPayment.Visible = false;
        }

        void EnableSaveButton()
        {
            if (cmbPaymentMode.SelectedIndex != -1 &&
                cmbPaymentStatus.SelectedIndex != -1)
            {
                btnSaveBill.Enabled = true;
            }
        }

        private void cmbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableSaveButton();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlCustomer.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlPayment.Visible = false;
        }
    }
    }
    
    
    
    
    
    
