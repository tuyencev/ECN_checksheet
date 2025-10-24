using Ecnfollow.Dao;
using Ecnfollow.Home;
using OfficeOpenXml.ConditionalFormatting.Contracts;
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

namespace Ecnfollow.PDE
{
    public partial class F_CanxulyPDE : UIPage
    {
        public F_CanxulyPDE()
        {
            InitializeComponent();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void F_CanxulyPDE_Initialize(object sender, EventArgs e)
        {
            if (Dashboard.select==5)
            {
                check_send.Checked = true;
            }
            else if (Dashboard.select==6)
            {
                check_approved.Checked = true;
            }
            else
            {
                check_pending.Checked = true;
            }


            DataTable dt =new DataTable();
            if (check_send.Checked==true)
            {
                dt = checksheet_dao.Instance.Loadallfile(F_Login.tenhienthi);

                flowLayoutPanel1.Controls.Clear();
                for (int i = 0; i < dt.Rows.Count; i++) { flowLayoutPanel1.Controls.Add(new ds_tailieuphathanh(dt.Rows[i]["Loaitailieu"].ToString(), dt.Rows[i]["matailieu"].ToString(), dt.Rows[i]["status"].ToString())); }

            }
            if (check_pending.Checked==true)
            {
                dt = checksheet_dao.Instance.Loadallfile_choky(F_Login.tenhienthi);

                flowLayoutPanel1.Controls.Clear();
                for (int i = 0; i < dt.Rows.Count; i++) { flowLayoutPanel1.Controls.Add(new ds_tailieuphathanh(dt.Rows[i]["Loaitailieu"].ToString(), dt.Rows[i]["matailieu"].ToString(), dt.Rows[i]["status"].ToString())); }
            }
            if (check_approved.Checked==true)
            {
                dt = checksheet_dao.Instance.Loadallfile_daky(F_Login.tenhienthi);

                flowLayoutPanel1.Controls.Clear();
                for (int i = 0; i < dt.Rows.Count; i++) { flowLayoutPanel1.Controls.Add(new ds_tailieuphathanh(dt.Rows[i]["Loaitailieu"].ToString(), dt.Rows[i]["matailieu"].ToString(), dt.Rows[i]["status"].ToString())); }
            }


        }
        DataTable dt = new DataTable();
        private void check_send_CheckedChanged(object sender, EventArgs e)
        {
            dt = checksheet_dao.Instance.Loadallfile(F_Login.tenhienthi);

            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++) { flowLayoutPanel1.Controls.Add(new ds_tailieuphathanh(dt.Rows[i]["Loaitailieu"].ToString(), dt.Rows[i]["matailieu"].ToString(), dt.Rows[i]["status"].ToString())); }

        }

        private void check_pending_CheckedChanged(object sender, EventArgs e)
        {
            dt = checksheet_dao.Instance.Loadallfile_choky(F_Login.tenhienthi);

            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++) { flowLayoutPanel1.Controls.Add(new ds_tailieuphathanh(dt.Rows[i]["Loaitailieu"].ToString(), dt.Rows[i]["matailieu"].ToString(), dt.Rows[i]["status"].ToString())); }

        }

        private void check_approved_CheckedChanged(object sender, EventArgs e)
        {
            dt = checksheet_dao.Instance.Loadallfile_daky(F_Login.tenhienthi);

            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++) { flowLayoutPanel1.Controls.Add(new ds_tailieuphathanh(dt.Rows[i]["Loaitailieu"].ToString(), dt.Rows[i]["matailieu"].ToString(), dt.Rows[i]["status"].ToString())); }

        }

        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            dt = checksheet_dao.Instance.Loadallfiletheoma(txtmaecn.Text);
         
            flowLayoutPanel1.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++) { flowLayoutPanel1.Controls.Add(new ds_tailieuphathanh(dt.Rows[i]["Loaitailieu"].ToString(), dt.Rows[i]["matailieu"].ToString(), dt.Rows[i]["status"].ToString())); }

        }
    }
}
