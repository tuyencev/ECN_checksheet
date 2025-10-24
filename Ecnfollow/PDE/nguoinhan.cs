using Ecnfollow.Dao;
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
    public partial class nguoinhan : UserControl
    {
        public nguoinhan()
        {
            InitializeComponent();
        }
        public event EventHandler RemoveRequested;
        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            RemoveRequested?.Invoke(this, EventArgs.Empty);
        }
        public nguoi_nhan Getnguoinhan()
        {

            return new nguoi_nhan
            {
                danhsachnguoinhan = comboBox2.Text,   
            };


        }
        int loadxong = 0;

        private void nguoinhan_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = ECN_dao.Instance.danhsachphongban();
            comboBox1.DisplayMember= "Phongban";

            loadxong = 1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loadxong==1)
            {
                comboBox2.DataSource = ECN_dao.Instance.layusertheodept(comboBox1.Text);
                comboBox2.DisplayMember = "Displayname";
            }

        }
    }
}
