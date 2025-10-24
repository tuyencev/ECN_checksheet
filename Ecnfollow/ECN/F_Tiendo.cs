using Ecnfollow.Dao;
using Ecnfollow.DTO;
using Ecnfollow.ECN;
using Ecnfollow.Home;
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

namespace Ecnfollow
{
    public partial class F_Tiendo : UIPage
    {
        private F_Main _mainForm;
        public F_Tiendo(F_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }
       
        private void uiImageButton1_Click(object sender, EventArgs e)
        { 
        
        }

        private void btn_createECN_Click(object sender, EventArgs e)
        {
            _mainForm.SelectPage(2002);
        }

        private void F_Tiendo_Initialize(object sender, EventArgs e)
        {
           
            if (Dashboard.select==1)
            {
                check_inweek.Checked=true;
            }
            else if (Dashboard.select==2)
            {
                check_pending.Checked = true;
            }
            else if (Dashboard.select == 3)
            {
                check_approved.Checked = true;
            }
            else if (Dashboard.select == 4)
            {
                check_send.Checked = true;
            }
            if (Convert.ToInt16(F_Login.level) >=6)
            {
                check_pending.Visible = false;
            }
            loaddata();

        }

        void loaddata()
        {
            List<danhsachtailieu_dto> danhsachtailieu_ = new List<danhsachtailieu_dto>();
            List<danhsachtailieu_dto> danhsachtailieu2_ = new List<danhsachtailieu_dto>();
            if (check_inweek.Checked == true)
            {
                if (Convert.ToInt16(F_Login.level)<6)
                {
                    string date = DateTime.Now.ToString("2025-01-01");
                    string nextweek = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
                    danhsachtailieu_ = ECN_dao.Instance.danhsachtailieu(date, nextweek, F_Login.dept);
                    flowLayoutPanel1.Controls.Clear();
                    foreach (var item in danhsachtailieu_)
                    {
                        flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                    }

                    if (Convert.ToInt16(F_Login.level) <= 7 && (F_Login.dept.ToLower().Contains("p-qa") || F_Login.dept.ToLower().Contains("assy-line") || F_Login.dept.ToLower().Contains("pdc1")))
                    {
                        DataTable dt = ECN_dao.Instance.thitruongcanxacnhan(nextweek);

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string id = dt.Rows[i]["id"].ToString();
                            string maql = dt.Rows[i]["maquanly"].ToString();
                            string maecn = dt.Rows[i]["soECN"].ToString();
                            string model = dt.Rows[i]["model"].ToString();
                            string partno = dt.Rows[i]["partno"].ToString();
                            string partname = dt.Rows[i]["partname"].ToString();
                            string noidung = dt.Rows[i]["noidung"].ToString();
                            string filedinhkem = dt.Rows[i]["filedinhkem"].ToString();
                            string thitrong = dt.Rows[i]["thitruong"].ToString();
                            string ngayphathanh = dt.Rows[i]["ngayphathanh"].ToString();
                            string ngayapdung = dt.Rows[i]["ngaydukienapdung"].ToString();

                            flowLayoutPanel1.Controls.Add(new ds_des(id, maql, maecn, model, partno, partname, noidung, thitrong, ngayphathanh, ngayapdung.Substring(0, 10), filedinhkem));
                        }
                    }
                }
                else
                {
                    string date = DateTime.Now.ToString("2025-01-01");
                    string nextweek = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
                    danhsachtailieu_ = ECN_dao.Instance.danhsachtailieu_mg_step1(F_Login.dept);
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

               
            }



            if (check_pending.Checked == true)
            {
                string date = DateTime.Now.ToString("2025-01-01");
                string nextweek = DateTime.Now.AddDays(1000).ToString("yyyy-MM-dd");
                danhsachtailieu_ = ECN_dao.Instance.danhsachtailieu(date, nextweek, F_Login.dept);
                flowLayoutPanel1.Controls.Clear();
                foreach (var item in danhsachtailieu_)
                {
                    flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                }

                if (Convert.ToInt16(F_Login.level) <= 7 && (F_Login.dept.ToLower().Contains("p-qa") || F_Login.dept.ToLower().Contains("assy-line") || F_Login.dept.ToLower().Contains("pdc1")))
                {
                    DataTable dt = ECN_dao.Instance.thitruongcanxacnhan(nextweek);

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string id = dt.Rows[i]["id"].ToString();
                        string maql = dt.Rows[i]["maquanly"].ToString();
                        string maecn = dt.Rows[i]["soECN"].ToString();
                        string model = dt.Rows[i]["model"].ToString();
                        string partno = dt.Rows[i]["partno"].ToString();
                        string partname = dt.Rows[i]["partname"].ToString();
                        string noidung = dt.Rows[i]["noidung"].ToString();
                        string filedinhkem = dt.Rows[i]["filedinhkem"].ToString();
                        string thitrong = dt.Rows[i]["thitruong"].ToString();
                        string ngayphathanh = dt.Rows[i]["ngayphathanh"].ToString();
                        string ngayapdung = dt.Rows[i]["ngaydukienapdung"].ToString();

                        flowLayoutPanel1.Controls.Add(new ds_des(id, maql, maecn, model, partno, partname, noidung, thitrong, ngayphathanh, ngayapdung.Substring(0, 10), filedinhkem));
                    }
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

            if (alltailieu.Checked==true)
            {
                danhsachtailieu_ = ECN_dao.Instance.danhsachtailieuall();
                flowLayoutPanel1.Controls.Clear();
                foreach (var item in danhsachtailieu_)
                {
                    flowLayoutPanel1.Controls.Add(new ds_tailieu(item.Maquanly, item.Soecn, item.Model, item.Part, item.Noidung, "", item.Ngayphathanh, item.Ngayapdung));
                }
            }
        }

        private void uiImageButton3_Click(object sender, EventArgs e)
        {
            _mainForm.SelectPage(2002);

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

        private void uiImageButton1_Click_1(object sender, EventArgs e)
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
    }
}
