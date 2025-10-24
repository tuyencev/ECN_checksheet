using Ecnfollow.Dao;
using Sunny.UI;
using System.Data;
using System;
using Ecnfollow.DTO;
using Ecnfollow.ECN;
using System.Collections.Generic;

namespace Ecnfollow.Home
{
    public partial class Dashboard_MGup : UIPage
    {
        private F_Main _mainForm;

        public Dashboard_MGup()
        {
            InitializeComponent();

        }

        private void Dashboard_MGup_Initialize(object sender, System.EventArgs e)
        {
            DataTable step1 = ECN_dao.Instance.soluongpendingtrongtuan_mg_step1(F_Login.dept);

            DataTable step3 = ECN_dao.Instance.soluongpendingtrongtuan_mg_step3(F_Login.dept);


            inweek.Text = (step1.Rows.Count +step3.Rows.Count).ToString();

            approved.Text = ECN_dao.Instance.soluongdaky_mg(F_Login.tenhienthi).ToString();

            send.Text = ECN_dao.Instance.soluonggui(F_Login.tenhienthi).ToString();
            loaddata();
        }

        void loaddata()
        {
            List<danhsachtailieu_dto> danhsachtailieu_ = new List<danhsachtailieu_dto>();
            List<danhsachtailieu_dto> danhsachtailieu2_ = new List<danhsachtailieu_dto>();
            if (check_inweek.Checked == true)
            {
               
                    string date = DateTime.Now.ToString("2025-01-01");
                    string nextweek = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
                    danhsachtailieu_ = ECN_dao.Instance.danhsachtailieu_mg_step1( F_Login.dept);
                    danhsachtailieu2_ = ECN_dao.Instance.danhsachtailieu_mg_step3(F_Login.dept);

                flowLayoutPanel1.Controls.Clear();
                    foreach (var item in danhsachtailieu_)
                    {
                        flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                    }
                    foreach (var item in danhsachtailieu2_)
                    {
                        flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                    }

            }

            if (check_send.Checked == true)
            {

                danhsachtailieu_ = ECN_dao.Instance.danhsachtailieudagui(F_Login.tenhienthi);
                flowLayoutPanel1.Controls.Clear();
                foreach (var item in danhsachtailieu_)
                {
                    flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                }

            }

            if (check_approved.Checked == true)
            {
                danhsachtailieu_ = ECN_dao.Instance.danhsachtailieudaky(F_Login.tenhienthi);
                flowLayoutPanel1.Controls.Clear();
                foreach (var item in danhsachtailieu_)
                {
                    flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                }

            }

            if (alltailieu.Checked == true)
            {
                danhsachtailieu_ = ECN_dao.Instance.danhsachtailieuall();
                flowLayoutPanel1.Controls.Clear();
                foreach (var item in danhsachtailieu_)
                {
                    flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                }
            }
        }

        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            List<danhsachtailieu_dto> danhsachtailieu_ = new List<danhsachtailieu_dto>();
            danhsachtailieu_ = ECN_dao.Instance.danhsachtailieutim(txtmaecn.Text);
            flowLayoutPanel1.Controls.Clear();
            foreach (var item in danhsachtailieu_)
            {
                flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
            }
            label1.Text = "List Document: " + danhsachtailieu_.Count;

        }

        private void check_pending_CheckedChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void check_approved_CheckedChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void check_send_CheckedChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void check_inweek_CheckedChanged(object sender, EventArgs e)
        {
            loaddata();
        }


        private void alltailieu_CheckedChanged(object sender, EventArgs e)
        {
            loaddata();
        }

        private void inweek_Click(object sender, EventArgs e)
        { 
          List<danhsachtailieu_dto> danhsachtailieu_ = new List<danhsachtailieu_dto>();
            List<danhsachtailieu_dto> danhsachtailieu2_ = new List<danhsachtailieu_dto>();
            string date = DateTime.Now.ToString("2025-01-01");
            string nextweek = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
            danhsachtailieu_ = ECN_dao.Instance.danhsachtailieu_mg_step1( F_Login.dept);
            danhsachtailieu2_ = ECN_dao.Instance.danhsachtailieu_mg_step3(F_Login.dept);
            flowLayoutPanel1.Controls.Clear();
            foreach (var item in danhsachtailieu_)
            {
                flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
            }
            foreach (var item in danhsachtailieu2_)
            {
                flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
            }
        }

        private void approved_Click(object sender, EventArgs e)
        {
            List<danhsachtailieu_dto> danhsachtailieu_ = new List<danhsachtailieu_dto>();
            danhsachtailieu_ = ECN_dao.Instance.danhsachtailieudaky(F_Login.tenhienthi);
            flowLayoutPanel1.Controls.Clear();
            foreach (var item in danhsachtailieu_)
            {
                flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
            }
        }

        private void send_Click(object sender, EventArgs e)
        {
            List<danhsachtailieu_dto> danhsachtailieu_ = new List<danhsachtailieu_dto>();
            danhsachtailieu_ = ECN_dao.Instance.danhsachtailieudagui(F_Login.tenhienthi);
            flowLayoutPanel1.Controls.Clear();
            foreach (var item in danhsachtailieu_)
            {
                flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
            }
        }
    }
}
