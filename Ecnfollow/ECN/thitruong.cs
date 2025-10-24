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

namespace Ecnfollow.ECN
{
    public partial class thitruong : UserControl
    {
        string tenthitruong; string ngayapdung;
        public thitruong()
        {
            InitializeComponent();


        }
        public event EventHandler RemoveRequested;
        public ds_thitruong GetMarketInfo()
        {
           
            return new ds_thitruong
            {
               
                ThiTruong = textBox1.Text,
                NgayApDung = dateTimePicker1.Value.ToString("yyyyMMdd") 
            };

           
        }

        // xóa usercontrol
        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            RemoveRequested?.Invoke(this, EventArgs.Empty);
        }

        private void thitruong_Load(object sender, EventArgs e)
        {
            textBox1.DataSource = DataProvider.Instance.ExecuteQuery("select thitruong FROM [Checksheet_Elec].[dbo].[thitruong] where model='" + F_Phathanhtailieu.model + "'");
            textBox1.DisplayMember= "thitruong";
        }
    }
}
