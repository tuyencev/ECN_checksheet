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
    public partial class F_hinhanh : Form
    {
        public F_hinhanh(string hinhanh)
        {
            
            InitializeComponent();
            pictureBox1.Image=Image.FromFile(hinhanh);
        }

        private void hinhanh_Load(object sender, EventArgs e)
        {

        }
    }
}
