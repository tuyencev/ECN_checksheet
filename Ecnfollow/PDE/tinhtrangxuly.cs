using Ecnfollow.Dao;
using Ecnfollow.DTO;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecnfollow.PDE
{
    public partial class tinhtrangxuly : UserControl
    {
        string id_, nd, ng_nhan, ngayhoan_thanh, com_ment, file, ngay, nguoi_ky,ket_qua,maql,nguoi_gui;
       

        public tinhtrangxuly(string ma, string id, string noidung, string nguoinhan, string ngayhoanthanh, string comment, string filedinhkem, string date, string nguoiky, string ketqua,string nguoigui)
        {
            InitializeComponent();
            id_ = id;
            nd = noidung;
            ng_nhan = nguoinhan;
            ngayhoan_thanh = ngayhoanthanh;
            com_ment = comment;
            file = filedinhkem;
            ngay = date;
            nguoi_ky = nguoiky;
            ket_qua = ketqua;
            maql = ma;
            lbl_noidung.Text = nd;
            lbl_kyhan.Text = ngayhoanthanh;
            txt_comment.Text = comment;
            nguoi_gui = nguoigui;

            if (file != "")
            {
                btn_load.Text = "View File";
                btn_load.Image = Properties.Resources.eye_30px;
                viewfile = 1;
            }
            lbl_nguoiky.Text = nguoinhan;
            label2.Text = ngay;


            if (ng_nhan==F_Login.tenhienthi&&ket_qua=="0")
            {
                btn_xacnhan.Show();
            }
            else
            {
                btn_xacnhan.Hide();
                if (ket_qua == "0" || ket_qua == string.Empty)
                {
                    pictureBox1.Image = Properties.Resources.wait_30px;
                }
                else
                {
                    pictureBox1.Image = Properties.Resources.ok_30px;
                }
            }
           

        
        }
        string[] attachmentFilePaths;
        string duongdanluufile, ds_file;
        private void btn_load_Click(object sender, EventArgs e)
        {
            if (viewfile == 0)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Multiselect = true,
                    Filter = "All Files (*.*)|*.*"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    attachmentFilePaths = openFileDialog.FileNames;
                    duongdanluufile = DataProvider.Path_Save + "\\" + maql + "\\" + ng_nhan + "\\";
                    if (!Directory.Exists(duongdanluufile))
                    {
                        Directory.CreateDirectory(duongdanluufile);
                    }
                    // coppyfile excel len he thong
                    foreach (string filePath in attachmentFilePaths)
                    {
                        string tenfiledinhkem = duongdanluufile + RenameFile(filePath);
                        File.Copy(filePath, tenfiledinhkem, true);
                        ds_file = ds_file + (";" + RenameFile(filePath));
                    }
                    ds_file = duongdanluufile + ds_file;
                    ShowSuccessTip("Load file đính kèm thành công");
                }
            }
            else
            {
                string[] file_ = file.Split(new char[] { ';' });
                try
                {
                    if (file_.Length > 2)
                    {

                        Process.Start(file_[0]);

                    }
                    else { Process.Start(file_[0] + file_[1]); }
                }
                catch (Exception)
                {

                    MessageBox.Show("Đường dẫn không tồn tại");
                }


            }
        }
        public string RenameFile(string filePath)
        {
            string strExt = Path.GetExtension(filePath);
            string fileName = Path.GetFileNameWithoutExtension(filePath) + strExt;
            return fileName;
        }
        public void ShowSuccessTip(string text, int delay = 2000, bool floating = true)
        {
            UIMessageTip.ShowOk(text, delay, floating);
        }


        private void btn_xacnhan_Click(object sender, EventArgs e)
        {
            checksheet_dao.Instance.updatexacnhan(id_,txt_comment.Text, ds_file, DateTime.Now.ToString("yyyy-MM-dd"), F_Login.tenhienthi,"1");
            ShowSuccessTip("Xác nhận thành công");
            txt_comment.Text = txt_comment.Text;
            txt_comment.Enabled = false;

            lbl_nguoiky.Text = F_Login.tenhienthi;
            label2.Text = DateTime.Now.ToString("yyyy-MM-dd");
            btn_xacnhan.Hide();
            btn_load.Hide();
            viewfile = 1;

            if (checksheet_dao.Instance.kiemtrahoanthanh(maql,F_Login.tenhienthi).Rows.Count==0) // neu hoan thanh thi gui mail
            {
                string[] ds_nguoinhan;
                List<string> nguoigui = new List<string>();
               

                nguoigui.Add(ECN_dao.Instance.danhsachemailtheonguoi(nguoi_gui));
                nguoigui.Add(ECN_dao.Instance.danhsachemailtheonguoi(ng_nhan));

              //ds_nguoinhan=nguoigui.ToArray();

                ds_nguoinhan=nguoigui.ToArray();

                DataProvider.Instance.sendmail(maql, F_Login.tenhienthi + " đã hoàn thành file " + maql + ".Hãy check lại", ds_nguoinhan);
            }

        }
        int viewfile = 0;
        private void lbl_noidung_Resize(object sender, EventArgs e)
        {
            Size maxSize = new Size(270, int.MaxValue);
            Graphics g = CreateGraphics();
            SizeF size = g.MeasureString(lbl_noidung.Text, lbl_noidung.Font, lbl_noidung.Width);
            lbl_noidung.Height = int.Parse(Math.Round(size.Height + 50, 0).ToString());
            // thoigian.Top = label1.Bottom+10;

            this.Height = lbl_noidung.Height + 30;
        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void tinhtrangxuly_Load(object sender, EventArgs e)
        {





            Size maxSize = new Size(270, int.MaxValue);
            Graphics g = CreateGraphics();
            SizeF size = g.MeasureString(lbl_noidung.Text, lbl_noidung.Font, lbl_noidung.Width);
            lbl_noidung.Height = int.Parse(Math.Round(size.Height + 50, 0).ToString());
            // thoigian.Top = label1.Bottom+10;

            this.Height = lbl_noidung.Height + 30;
        }
    }
}
