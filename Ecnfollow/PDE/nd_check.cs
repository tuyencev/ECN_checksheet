using Ecnfollow.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ecnfollow.PDE
{
    public partial class nd_check : UserControl
    {
        public nd_check()
        {
            InitializeComponent();
        }
        public event EventHandler Removenoidung;
        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            Removenoidung?.Invoke(this, EventArgs.Empty);
        }

        public noidung_check Getnoidung()
        {

            return new noidung_check
            {
                cacnoidungcheck = uiTextBox1.Text,
            };


        }

    }
}
