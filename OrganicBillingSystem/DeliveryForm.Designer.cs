using System.Drawing;
namespace OrganicBillingSystem
  
{
    partial class DeliveryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvDeliveryStatus = new System.Windows.Forms.DataGridView();
            this.btnSaveDelivery = new System.Windows.Forms.Button();
            this.btnOutForDelivery = new System.Windows.Forms.Button();
            this.btnMarkDelivered = new System.Windows.Forms.Button();
            this.btnFailDelivery = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlOTP = new System.Windows.Forms.Panel();
            this.btnCloseOTP = new System.Windows.Forms.Button();
            this.lblOTPTitle = new System.Windows.Forms.Label();
            this.lblOTP = new System.Windows.Forms.Label();
            this.txtOTP = new System.Windows.Forms.TextBox();
            this.btnVerifyOTP = new System.Windows.Forms.Button();
            this.pnlProof = new System.Windows.Forms.Panel();
            this.btnCloseProof = new System.Windows.Forms.Button();
            this.lblProofTitle = new System.Windows.Forms.Label();
            this.cmbProofType = new System.Windows.Forms.ComboBox();
            this.txtProofPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.pictureBoxProof = new System.Windows.Forms.PictureBox();
            this.btnSaveProof = new System.Windows.Forms.Button();
            this.pnlFailDelivery = new System.Windows.Forms.Panel();
            this.btnCloseFail = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtFailReason = new System.Windows.Forms.TextBox();
            this.btnConfirmFail = new System.Windows.Forms.Button();
            this.btnResumeOTP = new System.Windows.Forms.Button();
            this.lblCurrentOTP = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbDeliveryBoy = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbDeliveryType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDeliveryCharge = new System.Windows.Forms.TextBox();
            this.dtpExpectedDate = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbBillNo = new System.Windows.Forms.ComboBox();
            this.lblBillNo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryStatus)).BeginInit();
            this.pnlOTP.SuspendLayout();
            this.pnlProof.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProof)).BeginInit();
            this.pnlFailDelivery.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDeliveryStatus
            // 
            this.dgvDeliveryStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeliveryStatus.ColumnHeadersHeight = 34;
            this.dgvDeliveryStatus.Location = new System.Drawing.Point(417, 12);
            this.dgvDeliveryStatus.Name = "dgvDeliveryStatus";
            this.dgvDeliveryStatus.ReadOnly = true;
            this.dgvDeliveryStatus.RowHeadersWidth = 62;
            this.dgvDeliveryStatus.Size = new System.Drawing.Size(763, 200);
            this.dgvDeliveryStatus.TabIndex = 16;
            this.dgvDeliveryStatus.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDeliveryStatus_CellClick);
            // 
            // btnSaveDelivery
            // 
            this.btnSaveDelivery.BackColor = System.Drawing.Color.Green;
            this.btnSaveDelivery.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDelivery.ForeColor = System.Drawing.SystemColors.Info;
            this.btnSaveDelivery.Location = new System.Drawing.Point(417, 302);
            this.btnSaveDelivery.Name = "btnSaveDelivery";
            this.btnSaveDelivery.Size = new System.Drawing.Size(171, 78);
            this.btnSaveDelivery.TabIndex = 17;
            this.btnSaveDelivery.Text = "Save Delivery";
            this.btnSaveDelivery.UseVisualStyleBackColor = false;
            this.btnSaveDelivery.Click += new System.EventHandler(this.btnSaveDelivery_Click);
            // 
            // btnOutForDelivery
            // 
            this.btnOutForDelivery.BackColor = System.Drawing.Color.Green;
            this.btnOutForDelivery.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOutForDelivery.ForeColor = System.Drawing.SystemColors.Info;
            this.btnOutForDelivery.Location = new System.Drawing.Point(631, 302);
            this.btnOutForDelivery.Name = "btnOutForDelivery";
            this.btnOutForDelivery.Size = new System.Drawing.Size(203, 79);
            this.btnOutForDelivery.TabIndex = 18;
            this.btnOutForDelivery.Text = "Out For Delivery";
            this.btnOutForDelivery.UseVisualStyleBackColor = false;
            this.btnOutForDelivery.Click += new System.EventHandler(this.btnOutForDelivery_Click);
            // 
            // btnMarkDelivered
            // 
            this.btnMarkDelivered.BackColor = System.Drawing.Color.Green;
            this.btnMarkDelivered.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkDelivered.ForeColor = System.Drawing.SystemColors.Info;
            this.btnMarkDelivered.Location = new System.Drawing.Point(882, 302);
            this.btnMarkDelivered.Name = "btnMarkDelivered";
            this.btnMarkDelivered.Size = new System.Drawing.Size(193, 79);
            this.btnMarkDelivered.TabIndex = 19;
            this.btnMarkDelivered.Text = "Mark Delivered";
            this.btnMarkDelivered.UseVisualStyleBackColor = false;
            this.btnMarkDelivered.Click += new System.EventHandler(this.btnMarkDelivered_Click);
            // 
            // btnFailDelivery
            // 
            this.btnFailDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnFailDelivery.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFailDelivery.ForeColor = System.Drawing.SystemColors.Info;
            this.btnFailDelivery.Location = new System.Drawing.Point(459, 225);
            this.btnFailDelivery.Name = "btnFailDelivery";
            this.btnFailDelivery.Size = new System.Drawing.Size(186, 71);
            this.btnFailDelivery.TabIndex = 20;
            this.btnFailDelivery.Text = "Fail Delivery";
            this.btnFailDelivery.UseVisualStyleBackColor = false;
            this.btnFailDelivery.Click += new System.EventHandler(this.btnFailDelivery_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnClose.Location = new System.Drawing.Point(560, 592);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(85, 51);
            this.btnClose.TabIndex = 22;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlOTP
            // 
            this.pnlOTP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOTP.Controls.Add(this.btnCloseOTP);
            this.pnlOTP.Controls.Add(this.lblOTPTitle);
            this.pnlOTP.Controls.Add(this.lblOTP);
            this.pnlOTP.Controls.Add(this.txtOTP);
            this.pnlOTP.Controls.Add(this.btnVerifyOTP);
            this.pnlOTP.Location = new System.Drawing.Point(740, 388);
            this.pnlOTP.Name = "pnlOTP";
            this.pnlOTP.Size = new System.Drawing.Size(380, 197);
            this.pnlOTP.TabIndex = 23;
            // 
            // btnCloseOTP
            // 
            this.btnCloseOTP.BackColor = System.Drawing.Color.Red;
            this.btnCloseOTP.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseOTP.ForeColor = System.Drawing.SystemColors.Info;
            this.btnCloseOTP.Location = new System.Drawing.Point(218, 151);
            this.btnCloseOTP.Name = "btnCloseOTP";
            this.btnCloseOTP.Size = new System.Drawing.Size(75, 44);
            this.btnCloseOTP.TabIndex = 1;
            this.btnCloseOTP.Text = "Close";
            this.btnCloseOTP.UseVisualStyleBackColor = false;
            this.btnCloseOTP.Click += new System.EventHandler(this.btnCloseOTP_Click);
            // 
            // lblOTPTitle
            // 
            this.lblOTPTitle.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOTPTitle.Location = new System.Drawing.Point(83, 3);
            this.lblOTPTitle.Name = "lblOTPTitle";
            this.lblOTPTitle.Size = new System.Drawing.Size(200, 25);
            this.lblOTPTitle.TabIndex = 0;
            this.lblOTPTitle.Text = "OTP Verification";
            // 
            // lblOTP
            // 
            this.lblOTP.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOTP.ForeColor = System.Drawing.SystemColors.InfoText;
            this.lblOTP.Location = new System.Drawing.Point(3, 56);
            this.lblOTP.Name = "lblOTP";
            this.lblOTP.Size = new System.Drawing.Size(136, 26);
            this.lblOTP.TabIndex = 0;
            this.lblOTP.Text = "Enter OTP";
            // 
            // txtOTP
            // 
            this.txtOTP.Location = new System.Drawing.Point(42, 89);
            this.txtOTP.Name = "txtOTP";
            this.txtOTP.Size = new System.Drawing.Size(200, 26);
            this.txtOTP.TabIndex = 0;
            // 
            // btnVerifyOTP
            // 
            this.btnVerifyOTP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnVerifyOTP.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerifyOTP.ForeColor = System.Drawing.SystemColors.Info;
            this.btnVerifyOTP.Location = new System.Drawing.Point(34, 155);
            this.btnVerifyOTP.Name = "btnVerifyOTP";
            this.btnVerifyOTP.Size = new System.Drawing.Size(144, 40);
            this.btnVerifyOTP.TabIndex = 0;
            this.btnVerifyOTP.Text = "Verify OTP";
            this.btnVerifyOTP.UseVisualStyleBackColor = false;
            this.btnVerifyOTP.Click += new System.EventHandler(this.btnVerifyOTP_Click);
            // 
            // pnlProof
            // 
            this.pnlProof.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProof.Controls.Add(this.btnCloseProof);
            this.pnlProof.Controls.Add(this.lblProofTitle);
            this.pnlProof.Controls.Add(this.cmbProofType);
            this.pnlProof.Controls.Add(this.txtProofPath);
            this.pnlProof.Controls.Add(this.btnBrowse);
            this.pnlProof.Controls.Add(this.pictureBoxProof);
            this.pnlProof.Controls.Add(this.btnSaveProof);
            this.pnlProof.Location = new System.Drawing.Point(706, 388);
            this.pnlProof.Name = "pnlProof";
            this.pnlProof.Size = new System.Drawing.Size(350, 261);
            this.pnlProof.TabIndex = 0;
            // 
            // btnCloseProof
            // 
            this.btnCloseProof.BackColor = System.Drawing.Color.Red;
            this.btnCloseProof.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseProof.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCloseProof.Location = new System.Drawing.Point(195, 208);
            this.btnCloseProof.Name = "btnCloseProof";
            this.btnCloseProof.Size = new System.Drawing.Size(75, 38);
            this.btnCloseProof.TabIndex = 1;
            this.btnCloseProof.Text = "Close";
            this.btnCloseProof.UseVisualStyleBackColor = false;
            this.btnCloseProof.Click += new System.EventHandler(this.btnCloseProof_Click);
            // 
            // lblProofTitle
            // 
            this.lblProofTitle.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProofTitle.Location = new System.Drawing.Point(76, 0);
            this.lblProofTitle.Name = "lblProofTitle";
            this.lblProofTitle.Size = new System.Drawing.Size(174, 25);
            this.lblProofTitle.TabIndex = 0;
            this.lblProofTitle.Text = "Delivery Proof";
            // 
            // cmbProofType
            // 
            this.cmbProofType.Items.AddRange(new object[] {
            "Photo",
            "Signature"});
            this.cmbProofType.Location = new System.Drawing.Point(10, 40);
            this.cmbProofType.Name = "cmbProofType";
            this.cmbProofType.Size = new System.Drawing.Size(150, 28);
            this.cmbProofType.TabIndex = 0;
            // 
            // txtProofPath
            // 
            this.txtProofPath.Location = new System.Drawing.Point(10, 75);
            this.txtProofPath.Name = "txtProofPath";
            this.txtProofPath.Size = new System.Drawing.Size(230, 26);
            this.txtProofPath.TabIndex = 0;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBrowse.Font = new System.Drawing.Font("Cooper Black", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnBrowse.Location = new System.Drawing.Point(250, 75);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(85, 26);
            this.btnBrowse.TabIndex = 0;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // pictureBoxProof
            // 
            this.pictureBoxProof.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxProof.Location = new System.Drawing.Point(10, 110);
            this.pictureBoxProof.Name = "pictureBoxProof";
            this.pictureBoxProof.Size = new System.Drawing.Size(120, 80);
            this.pictureBoxProof.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProof.TabIndex = 0;
            this.pictureBoxProof.TabStop = false;
            // 
            // btnSaveProof
            // 
            this.btnSaveProof.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSaveProof.Font = new System.Drawing.Font("Cooper Black", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveProof.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSaveProof.Location = new System.Drawing.Point(22, 208);
            this.btnSaveProof.Name = "btnSaveProof";
            this.btnSaveProof.Size = new System.Drawing.Size(120, 38);
            this.btnSaveProof.TabIndex = 0;
            this.btnSaveProof.Text = "Save Proof";
            this.btnSaveProof.UseVisualStyleBackColor = false;
            this.btnSaveProof.Click += new System.EventHandler(this.btnSaveProof_Click);
            // 
            // pnlFailDelivery
            // 
            this.pnlFailDelivery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFailDelivery.Controls.Add(this.btnCloseFail);
            this.pnlFailDelivery.Controls.Add(this.label9);
            this.pnlFailDelivery.Controls.Add(this.txtFailReason);
            this.pnlFailDelivery.Controls.Add(this.btnConfirmFail);
            this.pnlFailDelivery.Location = new System.Drawing.Point(830, 64);
            this.pnlFailDelivery.Name = "pnlFailDelivery";
            this.pnlFailDelivery.Size = new System.Drawing.Size(350, 213);
            this.pnlFailDelivery.TabIndex = 0;
            // 
            // btnCloseFail
            // 
            this.btnCloseFail.BackColor = System.Drawing.Color.Red;
            this.btnCloseFail.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseFail.ForeColor = System.Drawing.SystemColors.Info;
            this.btnCloseFail.Location = new System.Drawing.Point(198, 141);
            this.btnCloseFail.Name = "btnCloseFail";
            this.btnCloseFail.Size = new System.Drawing.Size(75, 45);
            this.btnCloseFail.TabIndex = 1;
            this.btnCloseFail.Text = "Close";
            this.btnCloseFail.UseVisualStyleBackColor = false;
            this.btnCloseFail.Click += new System.EventHandler(this.btnCloseFail_Click);
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(26, 6);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(284, 31);
            this.label9.TabIndex = 0;
            this.label9.Text = "Reason For Failed Delivery";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // txtFailReason
            // 
            this.txtFailReason.Location = new System.Drawing.Point(20, 66);
            this.txtFailReason.Name = "txtFailReason";
            this.txtFailReason.Size = new System.Drawing.Size(300, 26);
            this.txtFailReason.TabIndex = 0;
            // 
            // btnConfirmFail
            // 
            this.btnConfirmFail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnConfirmFail.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmFail.ForeColor = System.Drawing.SystemColors.Info;
            this.btnConfirmFail.Location = new System.Drawing.Point(20, 142);
            this.btnConfirmFail.Name = "btnConfirmFail";
            this.btnConfirmFail.Size = new System.Drawing.Size(120, 44);
            this.btnConfirmFail.TabIndex = 0;
            this.btnConfirmFail.Text = "Confirm";
            this.btnConfirmFail.UseVisualStyleBackColor = false;
            this.btnConfirmFail.Click += new System.EventHandler(this.btnConfirmFail_Click);
            // 
            // btnResumeOTP
            // 
            this.btnResumeOTP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnResumeOTP.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResumeOTP.ForeColor = System.Drawing.SystemColors.Info;
            this.btnResumeOTP.Location = new System.Drawing.Point(651, 225);
            this.btnResumeOTP.Name = "btnResumeOTP";
            this.btnResumeOTP.Size = new System.Drawing.Size(167, 71);
            this.btnResumeOTP.TabIndex = 24;
            this.btnResumeOTP.Text = "Resume OTP";
            this.btnResumeOTP.UseVisualStyleBackColor = false;
            this.btnResumeOTP.Click += new System.EventHandler(this.btnResumeOTP_Click);
            // 
            // lblCurrentOTP
            // 
            this.lblCurrentOTP.AutoSize = true;
            this.lblCurrentOTP.Font = new System.Drawing.Font("Cooper Black", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentOTP.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblCurrentOTP.Location = new System.Drawing.Point(520, 477);
            this.lblCurrentOTP.Name = "lblCurrentOTP";
            this.lblCurrentOTP.Size = new System.Drawing.Size(92, 25);
            this.lblCurrentOTP.TabIndex = 26;
            this.lblCurrentOTP.Text = "label11";
            this.lblCurrentOTP.Click += new System.EventHandler(this.lblCurrentOTP_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 168);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "Mobile No";
            // 
            // txtMobile
            // 
            this.txtMobile.Font = new System.Drawing.Font("Verdana Pro Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMobile.Location = new System.Drawing.Point(230, 167);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.ReadOnly = true;
            this.txtMobile.Size = new System.Drawing.Size(100, 32);
            this.txtMobile.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 23);
            this.label3.TabIndex = 6;
            this.label3.Text = "Address";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Font = new System.Drawing.Font("Verdana Pro Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarks.Location = new System.Drawing.Point(228, 606);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(200, 40);
            this.txtRemarks.TabIndex = 0;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Verdana Pro Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(228, 218);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(200, 50);
            this.txtAddress.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(35, 606);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(100, 25);
            this.label8.TabIndex = 0;
            this.label8.Text = "Remarks";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 302);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 23);
            this.label4.TabIndex = 8;
            this.label4.Text = "Delivery Boy";
            // 
            // cmbDeliveryBoy
            // 
            this.cmbDeliveryBoy.Font = new System.Drawing.Font("Verdana Pro Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeliveryBoy.Location = new System.Drawing.Point(230, 303);
            this.cmbDeliveryBoy.Name = "cmbDeliveryBoy";
            this.cmbDeliveryBoy.Size = new System.Drawing.Size(121, 33);
            this.cmbDeliveryBoy.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(35, 388);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(153, 23);
            this.label5.TabIndex = 10;
            this.label5.Text = "Delivery Type";
            // 
            // cmbDeliveryType
            // 
            this.cmbDeliveryType.Font = new System.Drawing.Font("Verdana Pro Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeliveryType.Items.AddRange(new object[] {
            "Normal",
            "Express",
            "Same Day"});
            this.cmbDeliveryType.Location = new System.Drawing.Point(230, 373);
            this.cmbDeliveryType.Name = "cmbDeliveryType";
            this.cmbDeliveryType.Size = new System.Drawing.Size(121, 33);
            this.cmbDeliveryType.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(35, 460);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(156, 23);
            this.label6.TabIndex = 12;
            this.label6.Text = "Expected Date";
            // 
            // txtDeliveryCharge
            // 
            this.txtDeliveryCharge.Font = new System.Drawing.Font("Verdana Pro Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeliveryCharge.Location = new System.Drawing.Point(228, 540);
            this.txtDeliveryCharge.Name = "txtDeliveryCharge";
            this.txtDeliveryCharge.Size = new System.Drawing.Size(100, 32);
            this.txtDeliveryCharge.TabIndex = 15;
            // 
            // dtpExpectedDate
            // 
            this.dtpExpectedDate.Location = new System.Drawing.Point(230, 459);
            this.dtpExpectedDate.Name = "dtpExpectedDate";
            this.dtpExpectedDate.Size = new System.Drawing.Size(200, 26);
            this.dtpExpectedDate.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(35, 539);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(176, 23);
            this.label7.TabIndex = 14;
            this.label7.Text = "Delivery Charge";
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(230, 102);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.ReadOnly = true;
            this.txtCustomerName.Size = new System.Drawing.Size(100, 26);
            this.txtCustomerName.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 103);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(173, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Customer Name";
            // 
            // cmbBillNo
            // 
            this.cmbBillNo.Font = new System.Drawing.Font("Verdana Pro Cond", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBillNo.Location = new System.Drawing.Point(230, 42);
            this.cmbBillNo.Name = "cmbBillNo";
            this.cmbBillNo.Size = new System.Drawing.Size(150, 33);
            this.cmbBillNo.TabIndex = 1;
            this.cmbBillNo.SelectedIndexChanged += new System.EventHandler(this.cmbBillNo_SelectedIndexChanged);
            // 
            // lblBillNo
            // 
            this.lblBillNo.AutoSize = true;
            this.lblBillNo.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillNo.Location = new System.Drawing.Point(35, 41);
            this.lblBillNo.Name = "lblBillNo";
            this.lblBillNo.Size = new System.Drawing.Size(79, 23);
            this.lblBillNo.TabIndex = 0;
            this.lblBillNo.Text = "Bill No";
            // 
            // DeliveryForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1454, 776);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtDeliveryCharge);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.pnlProof);
            this.Controls.Add(this.dtpExpectedDate);
            this.Controls.Add(this.pnlFailDelivery);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbBillNo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblBillNo);
            this.Controls.Add(this.cmbDeliveryType);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblCurrentOTP);
            this.Controls.Add(this.cmbDeliveryBoy);
            this.Controls.Add(this.dgvDeliveryStatus);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnResumeOTP);
            this.Controls.Add(this.btnSaveDelivery);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.btnOutForDelivery);
            this.Controls.Add(this.btnMarkDelivered);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnFailDelivery);
            this.Controls.Add(this.txtMobile);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlOTP);
            this.Name = "DeliveryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DeliveryForm";
            this.Load += new System.EventHandler(this.DeliveryForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryStatus)).EndInit();
            this.pnlOTP.ResumeLayout(false);
            this.pnlOTP.PerformLayout();
            this.pnlProof.ResumeLayout(false);
            this.pnlProof.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProof)).EndInit();
            this.pnlFailDelivery.ResumeLayout(false);
            this.pnlFailDelivery.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        

        

        #endregion
        private System.Windows.Forms.DataGridView dgvDeliveryStatus;
        private System.Windows.Forms.Button btnSaveDelivery;
        private System.Windows.Forms.Button btnOutForDelivery;
        private System.Windows.Forms.Button btnMarkDelivered;
        private System.Windows.Forms.Button btnFailDelivery;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlOTP;
        private System.Windows.Forms.TextBox txtOTP;
        private System.Windows.Forms.Label lblOTP;
        private System.Windows.Forms.Label lblOTPTitle;
        private System.Windows.Forms.Button btnVerifyOTP;
        private System.Windows.Forms.Panel pnlProof;
        private System.Windows.Forms.ComboBox cmbProofType;
        private System.Windows.Forms.Label lblProofTitle;
        private System.Windows.Forms.Button btnSaveProof;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtProofPath;
        private System.Windows.Forms.PictureBox pictureBoxProof;
        private System.Windows.Forms.Panel pnlFailDelivery;
        private System.Windows.Forms.Button btnConfirmFail;
        private System.Windows.Forms.TextBox txtFailReason;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnResumeOTP;
        private System.Windows.Forms.Button btnCloseOTP;
        private System.Windows.Forms.Button btnCloseProof;
        private System.Windows.Forms.Button btnCloseFail;
        private System.Windows.Forms.Label lblCurrentOTP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbDeliveryBoy;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbDeliveryType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDeliveryCharge;
        private System.Windows.Forms.DateTimePicker dtpExpectedDate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbBillNo;
        private System.Windows.Forms.Label lblBillNo;
    }
}