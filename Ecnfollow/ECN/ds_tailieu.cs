using Ecnfollow.Dao;
using Sunny.UI;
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
    public partial class ds_tailieu : UserControl
    {
        public ds_tailieu(string maquanly,string maECN,string model, string part,string noidung,string deptpending,string ngayphathanh,string ngayapdung)
        {
            InitializeComponent();
            this.maquanly=maquanly;
            this.soECN=maECN;
            this.model_ = model;
            this.part = part;
            this.noidung=noidung;
            this.deptpending=deptpending;
            this.ngayphathanh=ngayphathanh;
            this.ngayapdung=ngayapdung;

            lblmaECN.Text = maECN+"\n"+maquanly;
            lbl_model.Text = model;
            lbl_part.Text = part;   
            lbl_noidung.Text = noidung;
            lbl_deptpending.Text = deptpending;
            lbl_ngayphathanh.Text = ngayphathanh.Substring(0,10);
            lbl_ngayapdung.Text = ngayapdung.Substring(0, 10);

            var dept = ECN_dao.Instance.danhsachdeptpending(maquanly);
            for (int i = 0; dept.Rows.Count > i; i++)
            {
                lbl_deptpending.Text += dept.Rows[i][0].ToString()+";";
            }
            if (dept.Rows.Count==0)
            {
                pictureBox1.Image = Properties.Resources.ok_30px;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.wait_30px;
            }

          


        }

        private string maquanly;
        public string Maquanly

        {
            get { return maquanly; }
            set { maquanly = value; }
        }

        private string soECN;
        public string SoECN
        {
            get { return soECN; }
            set { soECN = value; }
        }

        private string model_;
        public string Model_
        { get { return model_; }
        
            set { model_=value; }
        }
        private string part;
        public string Part
        {
            get { return part; }
            set { part = value; }
        }

        private string noidung;
        public string Noidung
        {
            get { return noidung; }
            set { noidung = value; }
        }


        private string deptpending;
        public string Deptpending
        {
            get { return deptpending; }
            set { deptpending = value; }
        }

        private string ngayphathanh;
        public string Ngayphathanh

        {
            get { return ngayphathanh; }
            set { ngayphathanh = value; }
        }
        private string ngayapdung;
        public string Ngayapdung

        {
            get { return ngayapdung; }
            set { ngayapdung = value; }
        }


        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void ds_tailieu_Load(object sender, EventArgs e)
        {

        }

        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            view_file_ecn view_File_Ecn = new view_file_ecn(maquanly);
            view_File_Ecn.ShowDialog(); 
        }

        private void sửaNgàyDựKiếnÁpDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (F_Login.dept.ToLower().Contains("pdc1") || F_Login.dept.ToLower().Contains("pe"))
            {
                suangaydukienapdung suangaydukienapdung = new suangaydukienapdung(maquanly,soECN,part, ngayapdung);
                suangaydukienapdung.ShowDialog();
            }
            else { MessageBox.Show("Bạn không có quyền sửa ngày áp dụng"); }
           
        }

        private void cancelECNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (F_Login.dept.ToLower().Contains("pe")&& Convert.ToInt16(F_Login.level) >=6)
            {
                cancel_ECN dialog = new cancel_ECN(soECN);
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string userInput = dialog.InputValue;

                    ECN_dao.Instance.Inserlog("Cancel ECN ma " + maquanly + " lý do " + userInput, F_Login.tenhienthi, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    ECN_dao.Instance.xoadulieu_ecn(maquanly);
                    ECN_dao.Instance.xoadulieu_bangxacnhan(maquanly);
                    ECN_dao.Instance.xoadulieu_bangthitruong(maquanly);
                    MessageBox.Show("Xóa thành công");
                }

            }
            else { MessageBox.Show("Bạn không có quyền sửa ngày áp dụng"); }
        }

        private void uiPanel1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
