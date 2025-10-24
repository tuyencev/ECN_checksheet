using Ecnfollow.Dao;
using Ecnfollow.DTO;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Ecnfollow.ECN
{
    public partial class F_Dangky : Form
    {
        public F_Dangky()
        {
            InitializeComponent();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void F_Dangky_Load(object sender, EventArgs e)
        {
            List<Dept> list = ECN_dao.Instance.danhsachphongban();
            foreach (var item in list)
            {
                UICheckBox uICheckBox = new UICheckBox() { Width = 223 };
                uICheckBox.Tag = item.Phongban;
                uICheckBox.Text = item.Phongban.ToString();
                flowLayoutPanel1.Controls.Add(uICheckBox);
            }

          
      
        }
     
        string a,b="";
      

        private void btn_Dangky_Click(object sender, EventArgs e)
        {


            foreach (UICheckBox item in flowLayoutPanel1.Controls)
            {
                if (item.Checked == true)
                {
                    b = b + item.Text
                        + ";";
                }

            }

            if (txttenhienthi.Text == "" || txttendangnhap.Text=="" || txtpass.Text==""||txtmail.Text==""||uiComboBox1.Text==""||b=="")
            {
                MessageBox.Show("Bạn chưa nhập đầy đủ thông tin");
            }
            else
            {
                DataTable dt = DataProvider.Instance.ExecuteQuery("select [Displayname] FROM [Checksheet_Elec].[dbo].[User] where displayname=N'" + txttenhienthi.Text + "'");
                DataTable dt2 = DataProvider.Instance.ExecuteQuery("select [username] FROM [Checksheet_Elec].[dbo].[User] where [username]=N'" + txttendangnhap.Text + "'");
                // check ten hien thi da co chua
                if (dt.Rows.Count>=1)
                {
                    MessageBox.Show("Tên hiển thị trùng, Hãy nhập tên khác");
                }
                else
                {
                    if (dt.Rows.Count>=1)
                    {
                        MessageBox.Show("Tên đăng nhập trùng, Hãy nhập tên khác");
                    }
                    else
                    {
                        /// insert vào database
                        /// 
                        if (ECN_dao.Instance.dangky(txttenhienthi.Text, txttendangnhap.Text, txtpass.Text, level,b,txtmail.Text))
                        {
                            string[] email = new string[] { txtmail.Text };
                            DataProvider.Instance.sendmail("Registration Successful", "Bạn đã đăng ký thành công tài khoản" + Environment.NewLine + "Tên đăng nhập:" + txttendangnhap.Text + "" + Environment.NewLine + "Mật Khẩu: " + txtpass.Text, email);
                            MessageBox.Show("đăng ký thành công");
                        }
                        else
                        {
                            MessageBox.Show("Có lỗi khi đăng ký, hãy đăng ký lại");
                        }
                    }
                }
            }
        }
        string level;

        private void txttenhienthi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Enter)
            {
                txttendangnhap.Focus();
            }
        }

        private void txttendangnhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtpass.Focus();
            }
        }

        private void txtpass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                uiComboBox1.Focus();
            }
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void uiComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (uiComboBox1.SelectedIndex==0)
            {
                level = "1";
            }
            if (uiComboBox1.SelectedIndex == 1)
            {
                level = "2";
            }
            if (uiComboBox1.SelectedIndex == 2)
            {
                level = "3";
            }
            if (uiComboBox1.SelectedIndex == 3)
            {
                level = "4";
            }
            if (uiComboBox1.SelectedIndex == 4)
            {
                level = "5";
            }
            if (uiComboBox1.SelectedIndex == 5)
            {
                level = "6";
            }
            if (uiComboBox1.SelectedIndex == 6)
            {
                level = "7";
            }
            if (uiComboBox1.SelectedIndex == 7)
            {
                level = "8";
            }
            if (uiComboBox1.SelectedIndex == 8)
            {
                level ="9";
            }
            if (uiComboBox1.SelectedIndex == 9)
            {
                level = "10";
            }
        }
    }
}
