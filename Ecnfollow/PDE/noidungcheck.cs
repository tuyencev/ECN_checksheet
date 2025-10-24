using Ecnfollow.DTO;
using Ecnfollow.ECN;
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
    public partial class noidungcheck : UserControl
    {
        public noidungcheck()
        {
            InitializeComponent();
        }

        int i,j;
        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            i++;

            tangheight();
            var childControl = new nguoinhan();
            AddChildControl(childControl);
        }
        public void AddChildControl(nguoinhan childControl)
        {
            // Đăng ký sự kiện khi yêu cầu xóa
            childControl.RemoveRequested += ChildControl_RemoveRequested;

            // Thêm ChildUserControl vào FlowLayoutPanel
            flowLayoutPanel1.Controls.Add(childControl);
        }
        private void ChildControl_RemoveRequested(object sender, EventArgs e)
        {
            // Xóa ChildUserControl khỏi FlowLayoutPanel
            var childControl = sender as nguoinhan;
            if (childControl != null)
            {
                flowLayoutPanel1.Controls.Remove(childControl);
                childControl.Dispose();
            }
        }



        // noidung
        public void Addnoidung(nd_check childControl)
        {
            // Đăng ký sự kiện khi yêu cầu xóa
            childControl.Removenoidung += ChildControl_Removenoidung;

            // Thêm ChildUserControl vào FlowLayoutPanel
            Flow_noidung.Controls.Add(childControl);
        }
        private void ChildControl_Removenoidung(object sender, EventArgs e)
        {
            // Xóa ChildUserControl khỏi FlowLayoutPanel
            var childControl = sender as nd_check;
            if (childControl != null)
            {
                Flow_noidung.Controls.Remove(childControl);
                childControl.Dispose();
            }
        }
        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void noidungcheck_Load(object sender, EventArgs e)
        {
            var childControl = new nguoinhan();
            AddChildControl(childControl);

            var childControl2 = new nd_check();
            Addnoidung(childControl2);
        }

        private void uiImageButton2_Click(object sender, EventArgs e)
        {
            j++;
           
            tangheight();
            var childControl = new nd_check();
            Addnoidung(childControl);
        }

        void tangheight()
        {
            if (i >= j)
            {
                this.Height =78+ 35*i;
                flowLayoutPanel1.Height = 30 + 33*i;
                Flow_noidung.Height = 30 + 35 * i;
            }
            else
            {
                this.Height = 78 + 35 * j;
                flowLayoutPanel1.Height = 30 + 33 * i;
                Flow_noidung.Height = 30 + 35 * j;
            }
           
        }


        public noidung_vs_nguoinhan Getnoidungvanguoinhan()
        {
            var partInfo = new noidung_vs_nguoinhan()
            {
                kyhan = ngayhoanthanh.Value.ToString("yyyy-MM-dd")
            };
            
            foreach (nguoinhan childControl in flowLayoutPanel1.Controls)
            {
                partInfo.nguoi.Add(childControl.Getnguoinhan());
            }

            foreach (nd_check noidungcheck in Flow_noidung.Controls)
            {
                partInfo.noidung_check.Add(noidungcheck.Getnoidung());
            }    
            return partInfo;
        }
    }
}
