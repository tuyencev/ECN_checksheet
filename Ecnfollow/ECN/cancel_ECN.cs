using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecnfollow.ECN
{
  
        public partial class cancel_ECN : Form
        {
            public string InputValue { get; private set; }

            public cancel_ECN(string maECN)
            {
                InitializeComponent();
              
                lblMessage.Text = "Số ECN: " + maECN;
        }

            private void btnOK_Click(object sender, EventArgs e)
            {
                InputValue = txtInput.Text;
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