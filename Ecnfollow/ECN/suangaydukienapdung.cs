using Ecnfollow.Dao;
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
    public partial class suangaydukienapdung : Form
    { string maql;
        public suangaydukienapdung(string maquanly,string maecn,string part,string ngayapdungcu)
        {
            InitializeComponent();
            label1.Text = "Số ECN: " + maecn+" - "+part;
            dateold.Text = ngayapdungcu;
            maql = maquanly;
        }

        private void suangaydukienapdung_Load(object sender, EventArgs e)
        {

        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            if (ECN_dao.Instance.updatengayapdung(maql, dateTimePicker2.Value.ToString("yyyy-MM-dd")))
            {
                ECN_dao.Instance.Inserlog("Sửa ngày áp dụng số ecn " + maql + " thành ngày " + dateTimePicker2.Value, F_Login.tenhienthi, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                MessageBox.Show("Cập nhật thành công ngày dự kiến áp dụng");
              this.Close();
            }    
        }
    }
}
