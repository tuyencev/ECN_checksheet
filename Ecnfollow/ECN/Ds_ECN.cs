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
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ecnfollow.ECN
{
    public partial class Ds_ECN : UserControl
    {
        public Ds_ECN(int stt,   string id, string maquanly,string ruleky,string tiendo,string noidung, string level,string nguoiky,string ngay,string comment,string file_kem,string yes,string maecn,string partno,int tiendohoanthanh)
        {
            InitializeComponent();
            this.id = id;
            this.maql = maquanly;
            this.ruleky = ruleky;
            this.tiendo = tiendo;
            this.noidung = noidung;
            this.level = level;
            this.nguoiky = nguoiky;
            this.comment = comment;
            this.ngayky = ngay;
            this.file_kem =file_kem;
            this.yes = yes;
            this.maecn = maecn;
            this.part = partno;
            this.tiendo_hoanthanh=tiendohoanthanh;

            so.Text = stt.ToString();
            lbl_noidung.Text = noidung.ToString();
            rule_ky.Text = ruleky.ToString(); 
            lbl_nguoiky.Text = nguoiky;
            label2.Text = ngay;
        }


        private string id;
        public string Id

        {
            get { return id; }
            set { id = value; }
        }

        private string maql;
        public string Maql
        {
            get { return maql; }
            set { maql = value; }
        }

        private string nguoiky;
        public string Nguoiky
        {
            get { return nguoiky; }

            set { nguoiky = value; }
        }
        private string comment;
        public string Comment
        {
            get { return comment; }
            set { comment = value; }
        }

        private string yes;
        public string Yes
        {
            get { return yes; }

            set { yes = value; }
        }
        private string level;
        public string Level
        {
            get { return level; }
            set { level = value; }
        }


        private string ruleky;
        public string Ruleky
        {
            get { return ruleky; }

            set { ruleky = value; }
        }
        private string tiendo;
        public string Tiendo
        {
            get { return tiendo; }
            set { tiendo = value; }
        }

        private string noidung;
        public string Noidung
        {
            get { return noidung; }

            set { noidung = value; }
        }
        private string file_kem;
        public string File_kem
        {
            get { return file_kem; }
            set { file_kem = value; }
        }

        private string ngayky;
        public string Ngayky
        {

            get { return ngayky; }
            set { ngayky = value; }
        }
        private string maecn;
        public string Maecn

        {
            get { return maecn; }
            set { maecn = value; }
        }

        private string part;
        public string Part
        {
            get { return part; }
            set { part = value; }
        }
        private int tiendo_hoanthanh;
        public int Tiendo_hoanthanh
        {
            get { return tiendo_hoanthanh; }
            set { tiendo_hoanthanh = value; }
        }

        public noidungxacnhan_dto GetInfo()
        {
            return new noidungxacnhan_dto
            {
                st = so.Text,
                noidung=Noidung,
                comment=Comment,
                yes=Yes,
                dept=ruleky,
                date=Ngayky,
                pic=Nguoiky,
                tien_do=tiendo
            };
        }


        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }
        int viewfile = 0;
        private void Ds_ECN_Load(object sender, EventArgs e)
        {
            btn_xacnhan.Hide();
            cb_chon.SelectedIndex = 1;
           

            Size maxSize = new Size(270, int.MaxValue);
            Graphics g = CreateGraphics();
            SizeF size = g.MeasureString(lbl_noidung.Text, lbl_noidung.Font, lbl_noidung.Width);
            lbl_noidung.Height = int.Parse(Math.Round(size.Height + 20, 0).ToString());
            // thoigian.Top = label1.Bottom+10;
            this.Height = lbl_noidung.Height +10;
            if (tiendo=="1")
            {
                btn_xacnhan.Show();
                check();
            }
            if (tiendo=="2"&&tiendo_hoanthanh>=2)
            {
                btn_xacnhan.Show();
                check();
            }
            
            if (tiendo=="3"&&tiendo_hoanthanh>=3)
            {
                btn_xacnhan.Show();
                check();
            }
          
            if (tiendo == "4" && tiendo_hoanthanh >= 4)
            {
                btn_xacnhan.Show();
                check();
            }
            if (tiendo_hoanthanh==31||tiendo_hoanthanh==11 || tiendo_hoanthanh == 5 || tiendo_hoanthanh == 6)
            {
                check();
            }
            if (comment != "" || lbl_nguoiky.Text != "")
            {
                txt_comment.Text = comment;
                txt_comment.BackColor = Color.Transparent;
                txt_comment.Enabled = false;
                btn_xacnhan.Hide();
                pictureBox1.Image = Properties.Resources.ok_30px;
            }

            if (lbl_nguoiky.Text=="")
            {
                pictureBox1.Image = Properties.Resources.wait_30px;
            }
            if (yes != "")
            {
                cb_chon.Text = yes;
                cb_chon.Enabled = false;
            }
            if (file_kem != "")
            {
                btn_load.Text = "View File";
                btn_load.Image = Properties.Resources.eye_30px;
                viewfile = 1;
            }
            if (comment != "" && file_kem == "") { btn_load.Hide(); } else { btn_load.Show(); }



        }

         void check()
        {             // nếu ông có trong dept ký
            if (F_Login.dept.IndexOf(ruleky) >= 0 && comment == "")
            {

                if (F_Login.level=="9")
                {
                    if(Convert.ToInt16(F_Login.level)== Convert.ToInt16(level))
                    {
                        btn_xacnhan.Show();
                    }
                    else
                    {
                        btn_xacnhan.Hide();
                    }
                }
                if (F_Login.level == "8"|| F_Login.level == "7" || F_Login.level == "6")
                {
                    if (Convert.ToInt16(level) >5 && Convert.ToInt16(level)<9)
                    {
                        btn_xacnhan.Show();
                    }
                    else
                    {
                        btn_xacnhan.Hide();
                    }
                }

                if(Convert.ToInt16(F_Login.level)<=5)
                {
                    if (Convert.ToInt16(level) <= 5)
                    {
                        btn_xacnhan.Show();
                    }
                    else
                    {
                        btn_xacnhan.Hide();
                    }
                  
                }

                // nếu ông cấp cao hơn bằng yêu cầu cấp độ và ông nhỏ hơn MG
                //  if (Convert.ToInt16(F_Login.level) >= Convert.ToInt16(level) && Convert.ToInt16(F_Login.level) < 6)
                //  {
                //      btn_xacnhan.Show();
                //  }
                //  // nếu ông là MG hoăc nhỏ hơn cấp yêu cầu
                //
                //  else
                //  {
                //      if (Convert.ToInt16(F_Login.level) >= Convert.ToInt16(level)&&Convert.ToInt16(level) >= 6)
                //      {
                //          btn_xacnhan.Show();
                //          btn_load.Show();
                //
                //      }
                //      else
                //      {
                //          btn_xacnhan.Hide();
                //         // btn_load.Hide();
                //      }
                //
                //  }
            }
            else
            {
                btn_xacnhan.Hide();
                if (file_kem != "")
                {
                    btn_load.Hide();
                }
            }
        }
        int step=0;
        private void btn_xacnhan_Click(object sender, EventArgs e)
        {

            if (txt_comment.Text!="")
            {


                if (MessageBox.Show("Bạn muốn xác nhận nội dung này đã hoàn thành", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    ECN_dao.Instance.updateketqua(id, txt_comment.Text, cb_chon.Text, ds_file, DateTime.Now.ToString("yyyy-MM-dd"), F_Login.tenhienthi);
                    ShowSuccessTip("Xác nhận thành công");
                    txt_comment.Text = txt_comment.Text;
                    txt_comment.Enabled = false;
                    cb_chon.Text = cb_chon.Text;
                    cb_chon.Enabled = false;
                    lbl_nguoiky.Text = F_Login.tenhienthi;
                    label2.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    pictureBox1.Image = Properties.Resources.ok_30px;
                    btn_xacnhan.Hide();
                    // btn_load.Hide();
                    viewfile = 1;


                    // check xem da ky xong het step chua
                    if (tiendo == "1")
                    {
                        if (ECN_dao.Instance.tyle("1", maql) >= 98)
                        {
                            string[] dsmail = laydsmail("2", maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + " Step 1 has been completed", "Step 1 has been completed. Pls check and approved step 2", dsmail);
                        }
                        if (F_Login.dept.IndexOf("P-QA") >= 0)
                        {
                            if (noidung.ToLower().Contains("phân biệt thành phẩm không"))
                            {
                                if (comment.ToLower().Contains("no") || cb_chon.Text == "No")
                                {
                                    ECN_dao.Instance.updateketqua_allstep("5", "No Need", "N/A", DateTime.Now.ToString("yyyy-MM-dd"), "PQA No Need", maql);
                                    step = 1;
                                }
                            }
                        }
                    }

                    if (tiendo == "2")
                    {
                        if (ECN_dao.Instance.tyle("2", maql) >= 98)
                        {
                            string[] dsmail = laydsmail("3", maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + " step 2 has been completed", "Step 2 has been completed. Pls check and approved step 3", dsmail);
                        }
                    }
                    if (tiendo == "3")
                    {
                        if (ECN_dao.Instance.tyle("3", maql) >= 98)
                        {
                            string[] dsmail = laydsmail("4", maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + " Step 3 has been completed", "Step 3 has been completed. Pls check and approved step 4", dsmail);
                        }
                    }

                    if (tiendo == "4" && step == 0) // co step 5
                    {
                        if (ECN_dao.Instance.tyle("4", maql) >= 98)
                        {
                            string[] dsmail = laydsmail("5", maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + " Step 4 has been completed", "Step 5 has been completed. Pls check and approved step 5", dsmail);
                        }
                    }
                    if (tiendo == "4" && step == 1) // khong co step 5
                    {
                        if (ECN_dao.Instance.tyle("4", maql) >= 98)
                        {
                            string[] dsmail = laymail_all(maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + "  has been completed", maql + "_" + maecn + " has been completed", dsmail);
                        }
                    }
                    if (tiendo == "5" && step == 0) // ket thuc
                    {
                        if (ECN_dao.Instance.tyle("5", maql) >= 98)
                        {
                            string[] dsmail = laymail_all(maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + "  has been completed", maql + "_" + maecn + " has been completed", dsmail);
                        }
                    }

                    if (tiendo == "11")
                    {
                        if (ECN_dao.Instance.tyle("11", maql) >= 98)
                        {
                            string[] dsmail = laydsmail("2", maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + " GM_Approved", "GM has been approved. Pls check and approved step 2", dsmail);
                        }
                    }
                    if (tiendo == "31")
                    {
                        if (ECN_dao.Instance.tyle("31", maql) >= 98)
                        {
                            string[] dsmail = laydsmail("4", maql).ToArray();
                            DataProvider.Instance.sendmail(maql + "_" + maecn + " GM_Approved", "GM has been approved to apply part. Pls check and change part", dsmail);
                        }
                    }
                }

            }
            else
            {
                MessageBox.Show("Bạn bắt buộc phải nhập commnent");
            }


        }

          public List<string> laydsmail(string id_tien_do, string maql)
        {

            string[] dsdept = ECN_dao.Instance.deptpending(id_tien_do,maql).Split(';');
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
            return dsemail;
        }


        public List<string> laymail_all(string maql)
        {

            string[] dsdept = ECN_dao.Instance.ds_phongbantheoma(maql).Rows[0][0].ToString().Split(';');
            List<string> dsemail = new List<string>();
            HashSet<string> emailSet = new HashSet<string>();

            foreach (var item in dsdept)
            {
                if (item != "")
                {
                    List<string> recipients = ECN_dao.Instance.danhsachemail(item); 
                    foreach (string recipient in recipients)
                    {
                        if (emailSet.Add(recipient)) 
                        {
                            dsemail.Add(recipient);
                        }
                    }
                }

            }
            return dsemail;
        }


        string[] attachmentFilePaths;
        string duongdanluufile,ds_file;
        private void btn_load_Click(object sender, EventArgs e)
        {
            if (viewfile==0) {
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

                            duongdanluufile = DataProvider.Path_Save + "\\" + maecn + "\\" + part.Substring(0, 11) + "\\" + ruleky + "\\";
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
            }
            }
            else
            {
                string[] file = file_kem.Split(new char[] { ';' });
                try
                {
                    if (file.Length > 2)
                    {

                        Process.Start(file[0]);

                    }
                    else
                    {
                        if (File.Exists(file[0]))
                        {
                            Process.Start("explorer.exe", "/select, " + file[0]);

                        }
                    }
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

        public void ShowWarningTip(string text, int delay = 1000, bool floating = true)
        {
            UIMessageTip.ShowWarning(text, delay, floating);
        }

        public void ShowErrorTip(string text, int delay = 1000, bool floating = true)
        {
            UIMessageTip.ShowError(text, delay, floating);
        }

        private void lbl_noidung_Resize(object sender, EventArgs e)
        {
            Size maxSize = new Size(270, int.MaxValue);
            Graphics g = CreateGraphics();
            SizeF size = g.MeasureString(lbl_noidung.Text, lbl_noidung.Font, lbl_noidung.Width);
            lbl_noidung.Height = int.Parse(Math.Round(size.Height + 20, 0).ToString());
            // thoigian.Top = label1.Bottom+10;
        
            this.Height = lbl_noidung.Height + 10;
        }

        private void phảnHổiThôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            F_phanhoithongtin phanhoi=new F_phanhoithongtin(maql,id,noidung,ruleky);
            phanhoi.Show();
        }

        void tinhtoantile(string idtiendo, string maquanly)
        {
            

        }
    }
}
