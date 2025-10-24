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

namespace Ecnfollow.PDE
{
    public partial class view_file : Form
    { string maql,nguoigui;
        public view_file(string ma)
        {
            maql = ma;
            InitializeComponent();
        }

        private void view_file_Load(object sender, EventArgs e)
        {
            DataTable dt = checksheet_dao.Instance.thongtinfile(maql);

            lbl_loaitl.Text="Loại tài liệu: " + dt.Rows[0]["Loaitailieu"].ToString();
            lbl_ma.Text = "Mã tài liệu: " + maql;
            nguoigui= dt.Rows[0]["nguoigui"].ToString();
            lbl_nguoigui.Text = "Người gửi: " + nguoigui;
            lbl_ngaygui.Text= "Ngày gửi: "+ dt.Rows[0]["ngaygui"].ToString();



            if (dt.Rows[0]["hinhanh"].ToString()!="")
            {
                pictureBox1.Image = Image.FromFile(dt.Rows[0]["hinhanh"].ToString());
            }
          

            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                string noidung = dt.Rows[i]["noidung"].ToString();
                string nguoinhan = dt.Rows[i]["nguoinhan"].ToString();
                string ngayhoanthanh = dt.Rows[i]["ngayhoanthanh"].ToString() ;
                string comment = dt.Rows[i]["comment"].ToString();
                string filedinhkem = dt.Rows[i]["filedinhkem"].ToString();
                string date = dt.Rows[i]["date"].ToString();
                string nguoiky = dt.Rows[i]["nguoiky"].ToString();
                string id = dt.Rows[i]["id"].ToString();
                string ketqua = dt.Rows[i]["ketqua"].ToString();

                flowLayoutPanel1.Controls.Add(new tinhtrangxuly(maql,id,noidung,nguoinhan,ngayhoanthanh,comment,filedinhkem,date,nguoiky,ketqua, nguoigui));

            }


        }
    }
}
