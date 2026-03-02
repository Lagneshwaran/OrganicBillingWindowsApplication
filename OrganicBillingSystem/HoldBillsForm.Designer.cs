namespace OrganicBillingSystem
{
    partial class HoldBillsForm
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
            this.dgvHoldBills = new System.Windows.Forms.DataGridView();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnDeleteHold = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoldBills)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvHoldBills
            // 
            this.dgvHoldBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoldBills.Location = new System.Drawing.Point(12, 29);
            this.dgvHoldBills.Name = "dgvHoldBills";
            this.dgvHoldBills.RowHeadersWidth = 62;
            this.dgvHoldBills.RowTemplate.Height = 28;
            this.dgvHoldBills.Size = new System.Drawing.Size(1015, 272);
            this.dgvHoldBills.TabIndex = 0;
            this.dgvHoldBills.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
           // this.dgvHoldBills.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoldBills_CellDoubleClick);
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(112, 333);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(107, 56);
            this.btnOpen.TabIndex = 1;
            this.btnOpen.Text = "Open Bill";
            this.btnOpen.UseVisualStyleBackColor = true;
           // this.btnOpen.Click += new System.EventHandler(this.btnOpenBill_Click);
            // 
            // btnDeleteHold
            // 
            this.btnDeleteHold.Location = new System.Drawing.Point(296, 333);
            this.btnDeleteHold.Name = "btnDeleteHold";
            this.btnDeleteHold.Size = new System.Drawing.Size(97, 56);
            this.btnDeleteHold.TabIndex = 2;
            this.btnDeleteHold.Text = "Delete Bill";
            this.btnDeleteHold.UseVisualStyleBackColor = true;
          //  this.btnDeleteHold.Click += new System.EventHandler(this.btnDeleteHold_Click);
            // 
            // HoldBillsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1064, 465);
            this.Controls.Add(this.btnDeleteHold);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.dgvHoldBills);
            this.Name = "HoldBillsForm";
            this.Text = "HoldBillsForm";
            this.Load += new System.EventHandler(this.HoldBillsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoldBills)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHoldBills;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnDeleteHold;
    }
}