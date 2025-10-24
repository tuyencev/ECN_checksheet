using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecnfollow.PDE
{
    public partial class ds_tailieuphathanh : UserControl
    {
        public ds_tailieuphathanh(string loaifile,string ma,string status)
        {
            InitializeComponent();
            lbl_loaifile.Text= loaifile;
            lblma.Text= "Mã: "+ma;
            Ma = ma;

            if(status =="1")
            { pictureBox2.Image=Properties.Resources.ok_30px; }
            if (status == "0")
            { pictureBox2.Image = Properties.Resources.wait_30px; }
        }

        private string loaifile;
        public string Loaifile

        {
            get { return loaifile; }
            set { loaifile = value; }
        }

        private string ma;
        public string Ma
        {
            get { return ma; }
            set { ma = value; }
        }

        private string status;
        public string Status
        {
            get { return status; }

            set { status = value; }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void xemFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            view_file view_File = new view_file(ma);
            view_File.ShowDialog();
        }
    }
}
