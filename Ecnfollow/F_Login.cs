using Ecnfollow.Dao;
using Ecnfollow.ECN;
using Ecnfollow.Properties;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecnfollow
{
    public partial class F_Login : Form
    {
        public F_Login()
        {
            InitializeComponent();

            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);
            // AutoUpdater.CheckForUpdateEvent += AutoUpdaterOnCheckForUpdateEvent;
            string version = fvi.FileVersion;
            label3.Text = "Version" + version;
        }

        public static string tenhienthi, dept, level, email;
        private void txtuser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Enter)
            {
                txtpass.Focus();
            }
           
        }

        private void btn_login_Click(object sender, EventArgs e)
        {

          DataTable data=  ECN_dao.Instance.kemtradangnhap(txtuser.Text, txtpass.Text);
            if (data.Rows.Count>0)
            {
                tenhienthi = data.Rows[0]["Displayname"].ToString();
                dept = data.Rows[0]["dept"].ToString() ;
                level = data.Rows[0]["level"].ToString();
                email = data.Rows[0]["email"].ToString();
                this.Hide();
                F_Main f_Main = new F_Main();
                    f_Main.ShowDialog();
              
                if (uiCheckBox1.Checked==true)
                {
                    Settings.Default.user=txtuser.Text;
                    Settings.Default.pass=txtpass.Text;
                    Settings.Default.remember=true;
                    Settings.Default.Save();
                }
              
            }
        else { MessageBox.Show("Tên đăng nhập hoặc password không đúng"); }
                   
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (Settings.Default.remember)
            {
                txtuser.Text=Settings.Default.user;
                txtpass.Text=Settings.Default.pass;
                uiCheckBox1.Checked=Settings.Default.remember;

            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            F_Dangky f_Dangky = new F_Dangky();
            f_Dangky.ShowDialog();
            
        }

        int i = 0;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
            i++;
            if (i==1)
            {
                pictureBox1.Image = Properties.Resources.eye_50px;
                txtpass.PasswordChar = '\0';
            }
            if (i==2)
            {
                pictureBox1.Image = Properties.Resources.invisible_50px;
                i = 0;
                txtpass.PasswordChar = '*';
            }

        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
