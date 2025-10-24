using Ecnfollow.Dao;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecnfollow.ECN
{
    public partial class xn_thitruong : Form
    {
        string maquanly,ma_ecn,id;
        public xn_thitruong(string i_d,  string maql, string maecn, string model, string partno, string partname, string noidung, string thitruong, string ngayphathanh, string ngayapdung,string filedinhkem)
        {
            InitializeComponent();
            lbl_maecn.Text ="Mã ECN: "+ maecn;
            ma_ecn = maecn;
            lbl_thiturong.Text = "Thị trường: " + model + " - " + thitruong;
            lbl_part.Text ="Part: "+ partno+" - "+ partname;
            lbl_noidung.Text ="Nội dung: "+ noidung;
            lbl_ngayphathanh.Text ="Ngày phát hành: "+ ngayphathanh;
            lbl_ngaapdung.Text ="Ngày áp dụng: "+ ngayapdung;
            id = i_d;

            maquanly = maql;
            string[] file=filedinhkem.Split(';');

            for (int i = 0; i < file.Length; i++)
            {
                listView1.Items.Add(file[i]);
            }

         }

        private void uiTreeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void xn_thitruong_Load(object sender, EventArgs e)
        {
            DataTable dt = ECN_dao.Instance.thongtinthitruong(maquanly);

            txt_body.Text = dt.Rows[0]["body"].ToString();
            lbl_assy.Text = dt.Rows[0]["Assy_pic"].ToString();
            txt_comment_assy.Text = dt.Rows[0]["assy_comment"].ToString();
            lbl_pqa.Text = dt.Rows[0]["qa_pic"].ToString();
            txt_comment_pqa.Text = dt.Rows[0]["QA_comment"].ToString();
            lbl_pdc.Text = dt.Rows[0]["pdc_pic"].ToString();
            txt_comment_pqa.Text = dt.Rows[0]["Pdc_comment"].ToString();


            if (lbl_assy.Text!="")
            {
                txt_body.Enabled = false;
                txt_comment_assy.Enabled = false;
            }

            if (lbl_pqa.Text != "")
            { 
                txt_comment_pqa.Enabled = false;
            }
            if (lbl_pdc.Text != "")
            {
            
                txt_comment_pdc.Enabled = false;
            }

            if (F_Login.dept.Contains("P-QA"))
            {
                panel1.Enabled = false;
                panel2.Enabled = true;
                panel3.Enabled = false;
            }
           else if (F_Login.dept.ToLower().Contains("assy-line"))
            {
                panel1.Enabled = true;
                panel2.Enabled = false;
                panel3.Enabled = false;
            }
           else if (F_Login.dept.ToLower().Contains("pdc1"))
            {
                panel1.Enabled = false;
                panel2.Enabled = false;
                panel3.Enabled = true;
            }
            else
            {
                panel1.Enabled = false;
                panel2.Enabled = false;
                panel3.Enabled = false;
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
        public void ShowSuccessTip(string text, int delay = 2000, bool floating = true)
        {
            UIMessageTip.ShowOk(text, delay, floating);
        }

        private void btn_pqa_Click(object sender, EventArgs e)
        {
            ECN_dao.Instance.updatethitruong_pqa(id, F_Login.tenhienthi + " " + DateTime.Now.ToString("yyyy-MM-dd"), txt_comment_pqa.Text);
            ShowSuccessTip("Nhập thành công");
        }

        private void btn_pdc_Click(object sender, EventArgs e)
        {
            ECN_dao.Instance.updatethitruong_pdc(id, F_Login.tenhienthi + " " + DateTime.Now.ToString("yyyy-MM-dd"), txt_comment_pdc.Text);
            ShowSuccessTip("Nhập thành công");
        }

        private void btn_assy_Click(object sender, EventArgs e)
        {
            if (txt_body.Text !="")
            {
                ECN_dao.Instance.updatethitruong_assy(id, txt_body.Text, F_Login.tenhienthi +" "+ DateTime.Now.ToString("yyyy-MM-dd"),txt_comment_assy.Text);

                ShowSuccessTip("Nhập thành công");
            }
            else { MessageBox.Show("Bạn chưa nhập body"); }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0]; // Lấy dòng đầu tiên được chọn
                string value = selectedItem.Text; // Giá trị của cột đầu tiên
                string file = DataProvider.Path_Save + ma_ecn + "\\" + value;
                Process.Start(file);
            }
        }
    }
}
