using Ecnfollow.Dao;
using Ecnfollow.DTO;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Ecnfollow.PDE
{
    public partial class Taochecksheet : UIPage
    {
        public Taochecksheet()
        {
            InitializeComponent();
        }

        private void Taochecksheet_Initialize(object sender, EventArgs e)
        {

            var noidung = new noidungcheck();
            flowLayoutPanel1.Controls.Add(noidung);
            txt_maql.Text = "CEV" + "" + DateTime.Now.ToString("yyMMddHHmmss");
        }

        private void btn_addpart_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Add(new noidungcheck());
        }

        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn xác nhận đã nhập đầy đủ thông tin","Thông báo",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                var allParts = new List<noidung_vs_nguoinhan>();

                foreach (noidungcheck parentControl in flowLayoutPanel1.Controls)
                {
                    allParts.Add(parentControl.Getnoidungvanguoinhan());
                }
                foreach (var item in allParts)
                {
                    string nguoi = "";
                    foreach (var item2 in item.nguoi)
                    {
                        foreach (var item3 in item.noidung_check)
                        {
                            checksheet_dao.Instance.Insertchecksheet(cb_loaitl.Text, txt_maql.Text, item3.cacnoidungcheck, ds_file, tenfile, F_Login.tenhienthi, DateTime.Now.ToString("yyyy-MM-dd"), item2.danhsachnguoinhan, item.kyhan,"0");
                            nguoi = nguoi + item2.danhsachnguoinhan.ToString() + ";";
                         } 
                    }
                    string[] dsnguoi = nguoi.Split(';');
                    List<string> dsemail = new List<string>();

                    foreach (var item4 in dsnguoi)
                    {
                        if (item4!="")
                        {
                            string recipients = ECN_dao.Instance.danhsachemailtheonguoi(item4); // Hàm lấy danh sách email

                            dsemail.Add(recipients);
                        }
                    }
                    DataProvider.Instance.sendmail("" + txt_maql.Text + "_" + cb_loaitl.Text + "", "You received a document " + cb_loaitl.Text + " - " + "The document needs to be approved before " + item.kyhan + Environment.NewLine + "Please check and approved", dsemail.ToArray());

                }
                // gui mail.
                ShowSuccessTip("Phát hành thành công");
                flowLayoutPanel1.Controls.Clear();

            }
            
        }

        private void cb_loaitl_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_maql.Text="CEV"+""+DateTime.Now.ToString("yyMMddHHmmss");
            txt_maql.Enabled=false;
        }
        string filename, tenfile, duongdanluufile, ds_file;
        string[] attachmentFilePaths;

        private void cb_loaitl_TextChanged(object sender, EventArgs e)
        {
            txt_maql.Text = "CEV" + "" + DateTime.Now.ToString("yyMMddHHmmss");
        }

        public string RenameFile(string filePath)
        {
            string strExt = Path.GetExtension(filePath);
            string fileName = Path.GetFileNameWithoutExtension(filePath) + strExt;
            return fileName;
        }
        private void btn_image_Click(object sender, EventArgs e)
        {
          
                var dlg = new OpenFileDialog();
                dlg.Filter = "Image files (*.JPG)|*.Jpg|PNG (*.*)|*.PNG";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    //   Workbook workbook = new Workbook(dlg.FileName);
                    filename = dlg.FileName;
                    duongdanluufile = DataProvider.Path_Save + "\\" + txt_maql.Text + "\\";
                    tenfile = duongdanluufile + RenameFile(filename);

                    if (!Directory.Exists(duongdanluufile))
                    {
                        Directory.CreateDirectory(duongdanluufile);
                    }
                    // coppyfile excel len he thong
                    File.Copy(filename, tenfile, true);
                    ShowSuccessTip("Load thành công file " + RenameFile(filename) + "");
                    file.Text = RenameFile(filename);
                }  
        }
        private void btn_file_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "All Files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                attachmentFilePaths = openFileDialog.FileNames;
                duongdanluufile = DataProvider.Path_Save + "\\" + txt_maql.Text + "\\";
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
                    file.Text = file.Text + " - " + RenameFile(filePath);
                }
                ShowSuccessTip("Load file đính kèm thành công");
            }
        }
    }
}
