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

namespace Ecnfollow.ECN
{
    public partial class Partno : UserControl
    {
        public Partno()
        {
            InitializeComponent();
            flowLayoutPanel1.Controls.Clear();
        }
        int i=1;
       
        public void AddChildControl(thitruong childControl)
        {
            // Đăng ký sự kiện khi yêu cầu xóa
            childControl.RemoveRequested += ChildControl_RemoveRequested;

            // Thêm ChildUserControl vào FlowLayoutPanel
            flowLayoutPanel1.Controls.Add(childControl);
        }

        private void ChildControl_RemoveRequested(object sender, EventArgs e)
        {
            // Xóa ChildUserControl khỏi FlowLayoutPanel
            var childControl = sender as thitruong;
            if (childControl != null)
            {
                flowLayoutPanel1.Controls.Remove(childControl);
                childControl.Dispose();
            }
        }
        int load_xong = 0;
        private void Partno_Load(object sender, EventArgs e)
        {
           

            var childControl = new thitruong();
            AddChildControl(childControl);
            comboBox1.DataSource = DataProvider.Instance.ExecuteQuery("select partno,partname fROM [Checksheet_Elec].[dbo].[Model_partno] where model='" + F_Phathanhtailieu.model + "'");
            comboBox1.DisplayMember = "partno";
            load_xong = 1;
        }



        private void uiImageButton1_Click_1(object sender, EventArgs e)
        {
            this.Height = this.Height + 35;
            flowLayoutPanel1.Height = flowLayoutPanel1.Height + 33;

            var childControl = new thitruong();
            AddChildControl(childControl);

        }

        private void uiImageButton2_Click(object sender, EventArgs e)
        {
          
        }

        //
        public ds_part GetPartInfo()
        {
            var partInfo = new ds_part
            {
                PartNo = comboBox1.Text, // TextBox chứa PartNo
                PartName = label3.Text, // TextBox chứa PartName
            };
            foreach (thitruong childControl in flowLayoutPanel1.Controls)
            {
                partInfo.MarketInfos.Add(childControl.GetMarketInfo());
            }
            return partInfo;
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           if (load_xong == 1){
                if (comboBox1.SelectedIndex >= 0)
                {
                    label3.Text = DataProvider.Instance.ExecuteQuery("select partname fROM [Checksheet_Elec].[dbo].[Model_partno] where partno=N'" + comboBox1.Text + "'").Rows[0][0].ToString();
                 
                }
            }

        }  
    }
    }
