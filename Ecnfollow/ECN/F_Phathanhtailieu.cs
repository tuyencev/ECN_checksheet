using Ecnfollow.Dao;
using Ecnfollow.DTO;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Forms;

namespace Ecnfollow.ECN
{
    public partial class F_Phathanhtailieu : UIPage
    {
        public F_Phathanhtailieu()
        {
            InitializeComponent();
        }

        public static List<ds_part> ds_Parts = new List<ds_part>();
        private void uiGroupBox1_Click(object sender, EventArgs e)
        {

        }



        public void ShowSuccessTip(string text, int delay = 2000, bool floating = true)
        {
            UIMessageTip.ShowOk(text, delay, floating);
        }

        public void ShowWarningTip(string text, int delay = 1000, bool floating = true)
        {
            UIMessageTip.ShowWarning(text, delay, floating);
        }

        public void ShowErrorTip(string text, int delay = 1000, bool floating = true)
        {
            UIMessageTip.ShowError(text, delay, floating);
        }

        private void F_Phathanhtailieu_Load(object sender, EventArgs e)
        {


            List<Dept> list = ECN_dao.Instance.danhsachphongban();
            foreach (var item in list)
            {
                CheckBox uICheckBox = new CheckBox() { Width = 170 };
                uICheckBox.Tag = item.Phongban;
                uICheckBox.Text = item.Phongban.ToString();
                
                ds_dept.Controls.Add(uICheckBox);
            }
            // load model
            cb_model.DataSource = ECN_dao.Instance.Loadmodel();
            cb_model.DisplayMember = "Model";
            cb_model.SelectedIndex = 0;

            cb_loaitl.DataSource = ECN_dao.Instance.Loadtailieu();
            cb_loaitl.DisplayMember = "tailieu";


            foreach (CheckBox item in ds_dept.Controls)
            {

                if ((item.Text.ToLower().Contains("pe")
                    || item.Text.ToLower().Contains("assy-control") || item.Text.ToLower().Contains("pur")
                    || item.Text.ToLower().Contains("pdc1") || item.Text.ToLower().Contains("pdc2")
                    || item.Text.ToLower().Contains("p-qa") || item.Text.ToLower().Contains(".qa")))

                {
                    item.Checked = true;
                   
                }
            }
         }

        string a;
      
        private void btn_addpart_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Add(new Partno());
        }
        int soluong, soluongthitruong;
        private void uiImageButton3_Click(object sender, EventArgs e)
        {


            bool dantp, danlk, ghi_body, caidatjig, suawsd, submitfa,typepart=true;
            if (mochi.Checked==true)
            {
                typepart =true ;

            }
            if (shikyu.Checked==true)
            {
                typepart = false;
            }
            string tailieu = "";
            if (cb_loaitl.Text.IndexOf("TVP")>0)
            {
                tailieu = "ECN";
            }
            else
            {
                tailieu = "ERI";
            }

            if (danthanhpham.Checked == true) { dantp = true; } else { dantp = false; }
            if (danlinhkien.Checked == true) { danlk = true; } else { danlk = false; }
            if (ghibody.Checked == true) { ghi_body = true; } else { ghi_body = false; }
            if (jig.Checked == true) { caidatjig = true; } else { caidatjig = false; }
            if (wsd.Checked == true) { suawsd = true; } else { suawsd = false; }
            if (fa.Checked == true) { submitfa = true; } else { submitfa = false; }

            foreach (CheckBox item in ds_dept.Controls)
            {

                if ((item.Text.ToLower().Contains("pe")
                    || item.Text.ToLower().Contains("assy-control") || item.Text.ToLower().Contains("pur")
                    || item.Text.ToLower().Contains("pdc1") || item.Text.ToLower().Contains("pdc2") 
                    || item.Text.ToLower().Contains("p-qa") || item.Text.ToLower().Contains(".qa")))

                {
                    item.Checked = true;
                }
                if (item.Checked == true)
                {
                   a = a + item.Text
                        + ";";
                }

            }

            // gui mail.
            string[] dsdept = a.Split(';');
            List<string> dsemail = new List<string>();
            HashSet<string> emailSet = new HashSet<string>(); // Dùng HashSet để kiểm tra nhanh

            foreach (var item in dsdept)
            {
                if (item != "")
                {
                    List<string> recipients = ECN_dao.Instance.danhsachemail(item); // Hàm lấy danh sách email
                    foreach (string recipient in recipients)
                    {
                        if (emailSet.Add(recipient)) // Nếu recipient chưa tồn tại, HashSet sẽ thêm và trả về true
                        {
                            dsemail.Add(recipient);
                        }
                    }
                }

            }


            var allParts = new List<ds_part>();

            foreach (Partno parentControl in flowLayoutPanel1.Controls)
            {
                allParts.Add(parentControl.GetPartInfo());
            }
            string ngayapdung = "";
            foreach (var item in allParts)
            {
                soluong++;
                soluongthitruong = 0;
                foreach (var item2 in item.MarketInfos)
                {
                    soluongthitruong++;
                    if (soluongthitruong == 1)
                    {
                        // insert bang thong tin ECN
                        ECN_dao.Instance.InsertthongtinECN(txt_maql.Text + "_" + soluong, txt_matl.Text, cb_model.Text, item.PartNo, item.PartName, "0", txt_noidung.Text, date_nhan.Value.ToString("yyyyMMdd"), dantp, danlk, ghi_body, caidatjig, suawsd, submitfa, true, F_Login.tenhienthi, DateTime.Now.ToString("yyyyMMdd"), tenfile, ds_file, item.MarketInfos[0].NgayApDung, a, "Pending");
                        // insert bang xác nhận ECN
                        ECN_dao.Instance.insertecn_tobangxacnhan(txt_maql.Text + "_" + soluong, txt_matl.Text, a, tailieu, typepart);
                        ngayapdung = item.MarketInfos[0].NgayApDung;
                        DataProvider.Instance.sendmail("" + txt_matl.Text + "_" + cb_model.Text + "", "You received a document " + txt_matl.Text + " - " + txt_noidung.Text + Environment.NewLine + "The document needs to be approved before " + ngayapdung + Environment.NewLine + "Please check and approved", dsemail.ToArray());

                    }

                    else
                    {
                        ECN_dao.Instance.Insertbangxacnhan_thitruong(txt_maql.Text + "_" + soluong, txt_matl.Text, cb_model.Text, item.PartNo, item.PartName, txt_noidung.Text, ds_file, item2.ThiTruong, DateTime.Now.ToString("yyyyMMdd"), item2.NgayApDung);

                    }
                }
            }
          
           


              
            
            ShowSuccessTip("Phát hành thành công");


            flowLayoutPanel1.Controls.Clear();

        }
        string filename, tenfile, duongdanluufile, ds_file;
        string[] attachmentFilePaths;

        private void cb_loaitl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_loaitl.Text=="ERI"||cb_loaitl.Text=="AWI")
            {
                txt_maql.Text = "A" + DateTime.Now.ToString("yyMMddHHmmss");
                txt_maql.Enabled = false;
                danlinhkien.Text = "Chỉ thị về linh kiện 部品の指示";
                ghibody.Text = "Chỉ thị thao tác 作業指示";
                wsd.Text = "Gia công 加工 ";
                danthanhpham.Text = "Sửa chữa 手直し";
                jig.Text = "Lắp ráp 組立";
                fa.Text = "Kiểm tra 検査";
            }
            if(cb_loaitl.Text == "ECN" || cb_loaitl.Text == "TVP")
            {
                txt_maql.Text = "B" + DateTime.Now.ToString("yyMMddHHmmss");
                txt_maql.Enabled = false;
                danlinhkien.Text = "Có cần dán phiếu phân biệt linh kiện không?";
                ghibody.Text = "Có cần ghi body không?";
                wsd.Text = "Có cần sửa WSD không?";
                danthanhpham.Text = "Có cần dán phiếu phân biệt thành phẩm không?";
                jig.Text = "Có cần cài đặt jig/tool không?";
                fa.Text = "Có cần submit FA không?";
            }
        }

        public static string model;

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cb_model_Click(object sender, EventArgs e)
        {
            if (cb_model.SelectedIndex >= 0)
            {
                model = cb_model.Text;
                flowLayoutPanel1.Controls.Clear();

                flowLayoutPanel1.Controls.Add(new Partno());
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
                long maxFileSize = 1 * 1024 * 1024; // 1MB

                FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
                if (fileInfo.Exists)
                {
                    if (fileInfo.Length > maxFileSize)
                    {
                        MessageBox.Show("File >1Mb Không thể đính kèm.");
                    }
                    else
                    {
                        duongdanluufile = DataProvider.Path_Save + "\\" + txt_matl.Text + "\\";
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
                duongdanluufile = DataProvider.Path_Save + "\\" + txt_matl.Text + "\\";


                long maxFileSize = 1 * 1024 * 1024; // 1MB

                FileInfo fileInfo = new FileInfo(filename);
                if (fileInfo.Exists)
                {
                    if (fileInfo.Length > maxFileSize)
                    {
                        MessageBox.Show("File >1Mb Không thể đính kèm.");
                    }
                    else
                    {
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
            }
        }
    }
}
