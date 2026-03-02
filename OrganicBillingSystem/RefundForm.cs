using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrganicBillingSystem
{
    public partial class RefundForm : Form
    {public decimal RefundAmount { get; set; }
        public RefundForm()
        {
          
            InitializeComponent();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtRefundAmount.Text, out decimal amt))
            {
                MessageBox.Show("Enter valid amount");
                return;
            }

            if (amt <= 0)
            {
                MessageBox.Show("Amount must be greater than zero");
                return;
            }

            RefundAmount = amt;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


    }
    }

