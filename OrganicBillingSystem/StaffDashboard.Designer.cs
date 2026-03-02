using System;
using System.Drawing;
using System.Windows.Forms;

namespace OrganicBillingSystem
{
    partial class StaffDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlSalesCard;
        private Panel pnlDeliveryCard;
        private Panel pnlTodaySales;

        private Label lblLogo;
        private Label lblWelcome;

        private Label lblSalesTitle;
        private Label lblSalesVal;
        private Label lblDeliveryTitle;
        private Label lblDeliveryVal;
        private Label lblTodayTitle;
        private Label lblTodayVal;

        private Button btnBill;
        private Button btnDelivery;
        private Button btnLogout;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.btnBill = new System.Windows.Forms.Button();
            this.btnDelivery = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlSalesCard = new System.Windows.Forms.Panel();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.lblSalesVal = new System.Windows.Forms.Label();
            this.pnlDeliveryCard = new System.Windows.Forms.Panel();
            this.lblDeliveryTitle = new System.Windows.Forms.Label();
            this.lblDeliveryVal = new System.Windows.Forms.Label();
            this.pnlTodaySales = new System.Windows.Forms.Panel();
            this.lblTodayTitle = new System.Windows.Forms.Label();
            this.lblTodayVal = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlSalesCard.SuspendLayout();
            this.pnlDeliveryCard.SuspendLayout();
            this.pnlTodaySales.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.pnlSidebar.Controls.Add(this.btnChangePassword);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Controls.Add(this.btnBill);
            this.pnlSidebar.Controls.Add(this.btnDelivery);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 728);
            this.pnlSidebar.TabIndex = 4;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.Gold;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Cooper Black", 12F);
            this.btnChangePassword.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnChangePassword.Location = new System.Drawing.Point(20, 438);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(172, 68);
            this.btnChangePassword.TabIndex = 4;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click_1);
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Cooper Black", 26F);
            this.lblLogo.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblLogo.Location = new System.Drawing.Point(2, 9);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(233, 60);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Organic";
            this.lblLogo.Click += new System.EventHandler(this.lblLogo_Click);
            // 
            // btnBill
            // 
            this.btnBill.BackColor = System.Drawing.Color.White;
            this.btnBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBill.Font = new System.Drawing.Font("Cooper Black", 12F);
            this.btnBill.Location = new System.Drawing.Point(12, 120);
            this.btnBill.Name = "btnBill";
            this.btnBill.Size = new System.Drawing.Size(180, 74);
            this.btnBill.TabIndex = 1;
            this.btnBill.Text = "🧾  Billing";
            this.btnBill.UseVisualStyleBackColor = false;
            this.btnBill.Click += new System.EventHandler(this.btnNewBill_Click);
            // 
            // btnDelivery
            // 
            this.btnDelivery.BackColor = System.Drawing.Color.White;
            this.btnDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelivery.Font = new System.Drawing.Font("Cooper Black", 12F);
            this.btnDelivery.Location = new System.Drawing.Point(12, 252);
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.Size = new System.Drawing.Size(180, 72);
            this.btnDelivery.TabIndex = 2;
            this.btnDelivery.Text = "🚚  Delivery";
            this.btnDelivery.UseVisualStyleBackColor = false;
            this.btnDelivery.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Cooper Black", 12F);
            this.btnLogout.ForeColor = System.Drawing.Color.Crimson;
            this.btnLogout.Location = new System.Drawing.Point(20, 618);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 64);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "🚪  Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(230, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(977, 80);
            this.pnlHeader.TabIndex = 3;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Cooper Black", 22F);
            this.lblWelcome.Location = new System.Drawing.Point(250, 25);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(455, 50);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = " Staff Dashboard 👋";
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Cooper Black", 14F);
            this.btnClose.Location = new System.Drawing.Point(20, 600);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(45, 35);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "X";
            // 
            // pnlSalesCard
            // 
            this.pnlSalesCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.pnlSalesCard.Controls.Add(this.lblSalesTitle);
            this.pnlSalesCard.Controls.Add(this.lblSalesVal);
            this.pnlSalesCard.Location = new System.Drawing.Point(263, 120);
            this.pnlSalesCard.Name = "pnlSalesCard";
            this.pnlSalesCard.Size = new System.Drawing.Size(294, 140);
            this.pnlSalesCard.TabIndex = 2;
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.Font = new System.Drawing.Font("Cooper Black", 12F);
            this.lblSalesTitle.Location = new System.Drawing.Point(30, 5);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(223, 40);
            this.lblSalesTitle.TabIndex = 0;
            this.lblSalesTitle.Text = "Today Total Bills";
            // 
            // lblSalesVal
            // 
            this.lblSalesVal.Font = new System.Drawing.Font("Cooper Black", 22F);
            this.lblSalesVal.Location = new System.Drawing.Point(90, 67);
            this.lblSalesVal.Name = "lblSalesVal";
            this.lblSalesVal.Size = new System.Drawing.Size(79, 51);
            this.lblSalesVal.TabIndex = 1;
            this.lblSalesVal.Text = "45";
            this.lblSalesVal.Click += new System.EventHandler(this.lblSalesVal_Click);
            // 
            // pnlDeliveryCard
            // 
            this.pnlDeliveryCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(245)))), ((int)(((byte)(230)))));
            this.pnlDeliveryCard.Controls.Add(this.lblDeliveryTitle);
            this.pnlDeliveryCard.Controls.Add(this.lblDeliveryVal);
            this.pnlDeliveryCard.Location = new System.Drawing.Point(826, 120);
            this.pnlDeliveryCard.Name = "pnlDeliveryCard";
            this.pnlDeliveryCard.Size = new System.Drawing.Size(327, 125);
            this.pnlDeliveryCard.TabIndex = 1;
            // 
            // lblDeliveryTitle
            // 
            this.lblDeliveryTitle.Font = new System.Drawing.Font("Cooper Black", 12F);
            this.lblDeliveryTitle.Location = new System.Drawing.Point(32, 5);
            this.lblDeliveryTitle.Name = "lblDeliveryTitle";
            this.lblDeliveryTitle.Size = new System.Drawing.Size(281, 40);
            this.lblDeliveryTitle.TabIndex = 0;
            this.lblDeliveryTitle.Text = "Todat Total Delivery";
            // 
            // lblDeliveryVal
            // 
            this.lblDeliveryVal.Font = new System.Drawing.Font("Cooper Black", 22F);
            this.lblDeliveryVal.Location = new System.Drawing.Point(95, 55);
            this.lblDeliveryVal.Name = "lblDeliveryVal";
            this.lblDeliveryVal.Size = new System.Drawing.Size(100, 63);
            this.lblDeliveryVal.TabIndex = 1;
            this.lblDeliveryVal.Text = "45 Orders";
            this.lblDeliveryVal.Click += new System.EventHandler(this.lblDeliveryVal_Click);
            // 
            // pnlTodaySales
            // 
            this.pnlTodaySales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(225)))), ((int)(((byte)(235)))));
            this.pnlTodaySales.Controls.Add(this.lblTodayTitle);
            this.pnlTodaySales.Controls.Add(this.lblTodayVal);
            this.pnlTodaySales.Location = new System.Drawing.Point(557, 357);
            this.pnlTodaySales.Name = "pnlTodaySales";
            this.pnlTodaySales.Size = new System.Drawing.Size(278, 140);
            this.pnlTodaySales.TabIndex = 0;
            // 
            // lblTodayTitle
            // 
            this.lblTodayTitle.Font = new System.Drawing.Font("Cooper Black", 12F);
            this.lblTodayTitle.Location = new System.Drawing.Point(32, 15);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(176, 40);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "Today Sales";
            // 
            // lblTodayVal
            // 
            this.lblTodayVal.Font = new System.Drawing.Font("Cooper Black", 22F);
            this.lblTodayVal.Location = new System.Drawing.Point(15, 67);
            this.lblTodayVal.Name = "lblTodayVal";
            this.lblTodayVal.Size = new System.Drawing.Size(208, 48);
            this.lblTodayVal.TabIndex = 1;
            this.lblTodayVal.Text = "₹ 12,000";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRefresh.Font = new System.Drawing.Font("Cooper Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(594, 618);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(104, 51);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // StaffDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1207, 728);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.pnlTodaySales);
            this.Controls.Add(this.pnlDeliveryCard);
            this.Controls.Add(this.pnlSalesCard);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StaffDashboard";
            this.Text = "Staff Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.StaffDashboard_Load_1);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSalesCard.ResumeLayout(false);
            this.pnlDeliveryCard.ResumeLayout(false);
            this.pnlTodaySales.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Button btnChangePassword;
        private Button btnRefresh;
    }
}