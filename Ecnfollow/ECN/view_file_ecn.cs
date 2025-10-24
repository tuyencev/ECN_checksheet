using Ecnfollow.Dao;
using Ecnfollow.DTO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace Ecnfollow.ECN
{
    public partial class view_file_ecn : Form
    {
        public view_file_ecn(string maquanly)
        {
            maql = maquanly;
            InitializeComponent();
            ExcelPackage.LicenseContext = LicenseContext.Commercial;
        }
        string id, tiendo, ruleky, noi_dungxacnhan, level,nguoi_ky,ngay_ky,comment,filedinhkem,yes_no;

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            var noidungcheck = new List<noidungxacnhan_dto>();
            foreach (Ds_ECN item in noidungxacnhan.Controls)
            {
                noidungcheck.Add(item.GetInfo());
            }
            string newFilePath = "";
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog()==DialogResult.OK)
            {
                string folderPath = saveFileDialog.FileName; // Đường dẫn thư mục được chọn
                newFilePath = Path.Combine(folderPath, "Export_file.xlsx");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                if (maql.StartsWith("B"))  // ECN  TVP
                {
                  string filePath = DataProvider.file_export_ECN; // Đường dẫn file Excel
                    // Mở file Excel có sẵn
                    FileInfo file = new FileInfo(filePath);
                    FileInfo newFile = new FileInfo(newFilePath);

                    using (ExcelPackage package = new ExcelPackage(file))
                    {
                        // Lấy sheet đầu tiên
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        worksheet.Cells["C6"].Value = model;
                        worksheet.Cells["A8"].Value = maecn;
                        worksheet.Cells["C8"].Value = part;
                        worksheet.Cells["F8"].Value = noidung;
                        worksheet.Cells["G8"].Value = submitfa;
                        worksheet.Cells["J8"].Value = ngayapdung;
                        int i=0; int merge1=0; int merge2=0; int merge3=0; int merge4=0;
                        foreach (var item in noidungcheck)
                        {
                            i++;
                            if (item.tien_do=="1")
                            {
                                merge1++;
                            }
                            if (item.tien_do=="2")
                            { merge2++; }
                            if (item.tien_do == "3") {  merge3++; }
                            if (item.tien_do == "4") {  merge4++; }
                  

                            worksheet.Cells[12 + i, 2].Value = item.st;
                            worksheet.Cells[12 + i, 3].Value = item.noidung;
                            worksheet.Cells[12 + i,6].Value = item.comment;
                            worksheet.Cells[12 + i, 7].Value = item.yes;
                            worksheet.Cells[12 + i, 9].Value = item.dept;
                            worksheet.Cells[12 + i, 10].Value = item.date;
                            worksheet.Cells[12 + i, 11].Value = item.pic;
                        }

                        worksheet.Cells["A13:A" + (12 + merge1) + ""].Merge = true;
                        worksheet.Cells["A13"].Value = "ECN/TVP 通知会議\r\n/ Họp triển khai ECN/TVP";
                        var range = worksheet.Cells["A13:K" + (12 + merge1) + ""];
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;



                        worksheet.Cells["A" + (12 + merge1+1) +":A" + (12 + merge1+merge2) + ""].Merge = true;
                        worksheet.Cells["A" + (12 + merge1 + 1)].Value = "ECN/TVP部品届く/ Nhận linh kiện mới ";
                        var range2 = worksheet.Cells["A" + (12 + merge1 + 1) + ":K" + (12 + merge1 + merge2) + ""];
                        range2.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Diagonal.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        worksheet.Cells["A" + (12 + merge1 +merge2+ 1) + ":A" + (12 + merge1 + merge2+merge3) + ""].Merge = true;
                        worksheet.Cells["A" + (12 + merge1 +merge2+ 1)].Value = "切り替える/ Tiến hành thay đổi ";
                        var range3 = worksheet.Cells["A" + (12 + merge1 + merge2 + 1) + ":K" + (12 + merge1 + merge2 + merge3) + ""];
                        range3.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Diagonal.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        worksheet.Cells["A" + (12 + merge1 + merge2+merge3 + 1) + ":A" + (12 + merge1 + merge2 + merge3+merge4) + ""].Merge = true;
                        worksheet.Cells["A" + (12 + merge1 + merge2 +merge3+ 1)].Value = "出荷会議/ Họp xuất hàng ";
                        var range4 = worksheet.Cells["A" + (12 + merge1 + merge2 + merge3 + 1) + ":K" + (12 + merge1 + merge2 + merge3 + merge4) + ""];
                        range4.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Diagonal.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        package.SaveAs(newFile);

                    }
                }
                if (maql.StartsWith("A"))//AWI ERI
                {
                    string filePath = DataProvider.file_export_ERI; // Đường dẫn file Excel
                    // Mở file Excel có sẵn
                    FileInfo file = new FileInfo(filePath);
                    FileInfo newFile = new FileInfo(newFilePath);

                    using (ExcelPackage package = new ExcelPackage(file))
                    {
                        // Lấy sheet đầu tiên
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        worksheet.Cells["C6"].Value = model;
                        worksheet.Cells["A8"].Value = maecn;
                        worksheet.Cells["C8"].Value = part;
                        worksheet.Cells["F8"].Value = noidung;
                        worksheet.Cells["O8"].Value = submitfa;
                        worksheet.Cells["N8"].Value = ngayapdung;
                        int i = 0; int merge1 = 0; int merge2 = 0; int merge3 = 0; int merge4 = 0;
                        foreach (var item in noidungcheck)
                        {
                            i++;
                            if (item.tien_do == "1")
                            {
                                merge1++;
                            }
                            if (item.tien_do == "2")
                            { merge2++; }
                            if (item.tien_do == "3") { merge3++; }
                            if (item.tien_do == "4") { merge4++; }


                            worksheet.Cells[13 + i, 2].Value = item.st;
                            worksheet.Cells[13 + i, 3].Value = item.noidung;
                            worksheet.Cells[13 + i, 9].Value = item.comment;
            
                            worksheet.Cells[13 + i, 15].Value = item.dept;
                            worksheet.Cells[13 + i, 16].Value = item.dept;
                            worksheet.Cells[13 + i, 13].Value = item.date;
                            worksheet.Cells[13 + i, 17].Value = item.pic;
                        }

                        worksheet.Cells["A13:A" + (13 + merge1) + ""].Merge = true;
                        worksheet.Cells["A13"].Value = "通知会議\r\n/ Họp triển khai";
                        var range = worksheet.Cells["A13:K" + (13 + merge1) + ""];
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;



                        worksheet.Cells["A" + (13 + merge1 + 1) + ":A" + (13 + merge1 + merge2) + ""].Merge = true;
                        worksheet.Cells["A" + (13 + merge1 + 1)].Value = "部品届く/ Nhận linh kiện mới ";
                        var range2 = worksheet.Cells["A" + (13 + merge1 + 1) + ":K" + (13 + merge1 + merge2) + ""];
                        range2.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Diagonal.Style = ExcelBorderStyle.Thin;
                        range2.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        worksheet.Cells["A" + (13 + merge1 + merge2 + 1) + ":A" + (13 + merge1 + merge2 + merge3) + ""].Merge = true;
                        worksheet.Cells["A" + (13 + merge1 + merge2 + 1)].Value = "切り替える/ Tiến hành thay đổi ";
                        var range3 = worksheet.Cells["A" + (13 + merge1 + merge2 + 1) + ":K" + (13 + merge1 + merge2 + merge3) + ""];
                        range3.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Diagonal.Style = ExcelBorderStyle.Thin;
                        range3.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        worksheet.Cells["A" + (13 + merge1 + merge2 + merge3 + 1) + ":A" + (13 + merge1 + merge2 + merge3 + merge4) + ""].Merge = true;
                        worksheet.Cells["A" + (13 + merge1 + merge2 + merge3 + 1)].Value = "出荷会議/ Họp xuất hàng ";
                        var range4 = worksheet.Cells["A" + (12 + merge1 + merge2 + merge3 + 1) + ":K" + (13 + merge1 + merge2 + merge3 + merge4) + ""];
                        range4.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Diagonal.Style = ExcelBorderStyle.Thin;
                        range4.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        package.SaveAs(newFile);

                    }
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            DataTable dt = ECN_dao.Instance.laynoidungxacnhan(maql, "1", "ASSY-Line;ASSY-Control;ASSY-WH;PE;PDE;M-QA;PDC1;PDC2;P-QA;.QA;PUR");
            noidungxacnhan.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string id = dt.Rows[i]["id"].ToString();
                string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                string level = dt.Rows[i]["level"].ToString();
                string ruleky = dt.Rows[i]["ruleky"].ToString();
                string comment = dt.Rows[i]["comment"].ToString();
                string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                string ngay_ky = dt.Rows[i]["date"].ToString();
                string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();
                noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part, 1));
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            DataTable dt = ECN_dao.Instance.laynoidungxacnhan(maql, "2", "ASSY-Line;ASSY-Control;ASSY-WH;PE;PDE;M-QA;PDC1;PDC2;P-QA;.QA;PUR");
            noidungxacnhan.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string id = dt.Rows[i]["id"].ToString();
                string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                string level = dt.Rows[i]["level"].ToString();
                string ruleky = dt.Rows[i]["ruleky"].ToString();
                string comment = dt.Rows[i]["comment"].ToString();
                string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                string ngay_ky = dt.Rows[i]["date"].ToString();
                string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();
                noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part, 2));
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            DataTable dt = ECN_dao.Instance.laynoidungxacnhan(maql, "3", "ASSY-Line;ASSY-Control;ASSY-WH;PE;PDE;M-QA;PDC1;PDC2;P-QA;.QA;PUR");
            noidungxacnhan.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string id = dt.Rows[i]["id"].ToString();
                string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                string level = dt.Rows[i]["level"].ToString();
                string ruleky = dt.Rows[i]["ruleky"].ToString();
                string comment = dt.Rows[i]["comment"].ToString();
                string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                string ngay_ky = dt.Rows[i]["date"].ToString();
                string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();
                noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part, 3));
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            DataTable dt = ECN_dao.Instance.laynoidungxacnhan(maql, "4", "ASSY-Line;ASSY-Control;ASSY-WH;PE;PDE;M-QA;PDC1;PDC2;P-QA;.QA;PUR");
            noidungxacnhan.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string id = dt.Rows[i]["id"].ToString();
                string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                string level = dt.Rows[i]["level"].ToString();
                string ruleky = dt.Rows[i]["ruleky"].ToString();
                string comment = dt.Rows[i]["comment"].ToString();
                string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                string ngay_ky = dt.Rows[i]["date"].ToString();
                string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();
                noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part, 4));
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            DataTable dt = ECN_dao.Instance.laynoidungxacnhan(maql, "5", "ASSY-Line;ASSY-Control;ASSY-WH;PE;PDE;M-QA;PDC1;PDC2;P-QA;.QA;PUR");
            noidungxacnhan.Controls.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string id = dt.Rows[i]["id"].ToString();
                string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                string level = dt.Rows[i]["level"].ToString();
                string ruleky = dt.Rows[i]["ruleky"].ToString();
                string comment = dt.Rows[i]["comment"].ToString();
                string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                string ngay_ky = dt.Rows[i]["date"].ToString();
                string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();
                noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part, 5));
            }
        }

        private void view_file_ecn_Load(object sender, EventArgs e)
        {
            laythongtin_ecn();

            uiProcessBar1.Value = ECN_dao.Instance.tyle("1", maql); 
          

            par1.Text = uiProcessBar1.Value.ToString() + "%";
           

            deptpending1.Text = ECN_dao.Instance.deptpending("1",maql);
            string ds_deptpending = deptpending1.Text;

            laydsdeptvacheckdeptpending("1", ds_deptpending);

            if (maql.StartsWith("A"))//AWI ERI
            {
                 dantp.Text = "Sửa chữa 手直し";
                check_dan_lk.Text= "Chỉ thị về linh kiện 部品の指示";
                check_body.Text= "Chỉ thị thao tác 作業指示";
                check_jig.Text = "Lắp ráp 組立";
                check_wsd.Text = "Gia công 加工 ";
                check_Fa.Text = "Kiểm tra 検査";
            }
            if (maql.StartsWith("B"))  // ECN  TVP
            {
                dantp.Text = "Dán PPB thành phẩm không?";
                check_dan_lk.Text = "Dán PPB linh kiện không?";
                check_body.Text = "Có ghi body không?";
                check_jig.Text = "Có cài đặt jig/tool không?";
                check_wsd.Text = "Có sửa WSD không?";
                check_Fa.Text = "Có Submit FA không ?";
            }

            int tiendohoanthanh=1;
            int GM_Approved = 0;
            if (uiProcessBar1.Value>=98)
            {
                if (maql.StartsWith("A"))//AWI ERI
                {
                    GM_Approved = ECN_dao.Instance.tyle("11", maql);
                    tiendohoanthanh = 11;

                    if (GM_Approved>98)
                    {
                        step.Text = "Step: Bạn đang xác nhận ở giai đoạn nhận linh kiện";
                        uiProcessBar2.Value = ECN_dao.Instance.tyle("2", maql);
                        par2.Text = uiProcessBar2.Value.ToString() + "%";
                        deptpending2.Text = ECN_dao.Instance.deptpending("2", maql);
                        ds_deptpending = deptpending2.Text;
                        laydsdeptvacheckdeptpending("2", ds_deptpending);
                        tiendohoanthanh = 2;
                    }
                }
                else
                {
                    tiendohoanthanh = 2;
                    step.Text = "Step: Bạn đang xác nhận ở giai đoạn nhận linh kiện";
                    uiProcessBar2.Value = ECN_dao.Instance.tyle("2", maql);
                    par2.Text = uiProcessBar2.Value.ToString() + "%";
                    deptpending2.Text = ECN_dao.Instance.deptpending("2", maql);
                    ds_deptpending = deptpending2.Text;
                    laydsdeptvacheckdeptpending("2", ds_deptpending);
                }
               
            }


            if (uiProcessBar1.Value >= 98&&uiProcessBar2.Value>=98) // nếu xong step2
            {
                tiendohoanthanh = 3;
                step.Text = "Step: Bạn đang xác nhận ở giai đoạn mở linh kiện";
                uiProcessBar3.Value = ECN_dao.Instance.tyle("3", maql);
             
                par3.Text = uiProcessBar3.Value.ToString() + "%";
               
                deptpending3.Text = ECN_dao.Instance.deptpending("3", maql);

                ds_deptpending = deptpending3.Text;
                laydsdeptvacheckdeptpending("3", ds_deptpending);

            }
         
            if (uiProcessBar3.Value >= 98) // nếu các xong step3
            {
                GM_Approved = ECN_dao.Instance.tyle("31", maql);
                tiendohoanthanh = 31;
            }    


            if (uiProcessBar1.Value >= 98 && uiProcessBar2.Value >= 98 && uiProcessBar3.Value >= 98&& GM_Approved >= 98) // nếu các GM ký xong
            {
                tiendohoanthanh = 4;
                step.Text = "Step: Bạn đang xác nhận ở giai tiến hành thay đổi";
                uiProcessBar4.Value = ECN_dao.Instance.tyle("4", maql);
                par4.Text = uiProcessBar4.Value.ToString() + "%";
                deptpending4.Text = ECN_dao.Instance.deptpending("4", maql);
                deptpending5.Text = ECN_dao.Instance.deptpending("5", maql);
                ds_deptpending = deptpending4.Text;
                laydsdeptvacheckdeptpending("4", ds_deptpending);


            }
            if (uiProcessBar1.Value >= 98 && uiProcessBar2.Value >= 98 && uiProcessBar3.Value >= 98 && uiProcessBar4.Value >= 98)
            {
                tiendohoanthanh = 5;
                step.Text = "Step: Bạn đang xác nhận ở giai xuất hàng";

                uiProcessBar5.Value = ECN_dao.Instance.tyle("5", maql);
                par5.Text = uiProcessBar5.Value.ToString() + "%";
                deptpending5.Text = ECN_dao.Instance.deptpending("5", maql);
                ds_deptpending = deptpending5.Text;
                laydsdeptvacheckdeptpending("5", ds_deptpending);
            }
            if (uiProcessBar5.Value >= 98)
            {
                tiendohoanthanh = 6;
            }

            if (tiendohoanthanh!=31)
            {
                DataTable dt = ECN_dao.Instance.laynoidungxacnhan(maql, tiendohoanthanh.ToString(), F_Login.dept);

                noidungxacnhan.Controls.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string id = dt.Rows[i]["id"].ToString();
                    string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                    string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                    string level = dt.Rows[i]["level"].ToString();
                    string ruleky = dt.Rows[i]["ruleky"].ToString();
                    string comment = dt.Rows[i]["comment"].ToString();
                    string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                    string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                    string ngay_ky = dt.Rows[i]["date"].ToString();
                    string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();

                    noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part, tiendohoanthanh));
                }
            }
            if (tiendohoanthanh==31)
            {
                step.Text = "Step4 : Confrim to apply part to product";
                DataTable dt = ECN_dao.Instance.laynoidungxacnhan_MG(maql, 31);

                noidungxacnhan.Controls.Clear();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string id = dt.Rows[i]["id"].ToString();
                    string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                    string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                    string level = dt.Rows[i]["level"].ToString();
                    string ruleky = dt.Rows[i]["ruleky"].ToString();
                    string comment = dt.Rows[i]["comment"].ToString();
                    string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                    string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                    string ngay_ky = dt.Rows[i]["date"].ToString();
                    string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();

                    noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part, tiendohoanthanh));
                }
            }
           


              DataTable dt2 = ECN_dao.Instance.thongtinphanhoi(maql);
            for (int a = 0; a < dt2.Rows.Count; a++)

            {
                richTextBox1.Text = richTextBox1.Text + dt2.Rows[a][3].ToString()+"->"+ dt2.Rows[a][4].ToString()+" :"+ dt2.Rows[a][2].ToString()+"\n";
            } 
        }


        void laydsdeptvacheckdeptpending(string step,  string dept_pending)
        {
            string ds_detp = ECN_dao.Instance.dept_step(step, maql);

            string[] dept=ds_detp.Split(';');

            var pendingList = dept_pending.Split(';', ',').Select(s => s.Trim()).ToList();
            btn_ds_dept.Controls.Clear();
            foreach (var item in dept)
            {
                if (item!="")
                {
                    UIButton btn = new UIButton() { Width = 90, Height = 30 };
                    btn.Text = item.ToString();
                    btn.ForeColor = UIColor.Black;
                    btn.TextAlign = ContentAlignment.MiddleCenter;

                    btn.Font = new Font("Bahnschrift", 10);
                    btn.Tag = item+";"+step;
                    btn_ds_dept.Controls.Add(btn);
                    if (pendingList.Contains(item))
                    {
                        btn.FillColor = Color.Red;
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.FillColor = Color.Green;
                        btn.ForeColor = Color.White;
                    }


                    btn.Click += btn1_Click;
                }
               
            }

        }
        void btn1_Click(object sender, EventArgs e)
        {

           string ten = (sender as UIButton).Tag.ToString();
            string[] dulieu=ten.Split(';');

            string bophan = dulieu[0];
            string step = dulieu[1];

            DataTable dt = ECN_dao.Instance.laynoidungxacnhan(maql, step, bophan);

            // Cập nhật UI từ luồng chính

            noidungxacnhan.Controls.Clear();


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string id = dt.Rows[i]["id"].ToString();
                string tiendo = dt.Rows[i]["id_tiendo"].ToString();
                string noi_dungxacnhan = dt.Rows[i]["noidung"].ToString();
                string level = dt.Rows[i]["level"].ToString();
                string ruleky = dt.Rows[i]["ruleky"].ToString();
                string comment = dt.Rows[i]["comment"].ToString();
                string yes_no = dt.Rows[i]["yes_no_na"].ToString();
                string filedinhkem = dt.Rows[i]["File_dinh_kem"].ToString();
                string ngay_ky = dt.Rows[i]["date"].ToString();
                string nguoi_ky = dt.Rows[i]["nguoiky"].ToString();

                noidungxacnhan.Controls.Add(new Ds_ECN(i, id, maql, ruleky, tiendo, noi_dungxacnhan, level, nguoi_ky, ngay_ky, comment, filedinhkem, yes_no, maecn, part,Convert.ToInt16(step)));
            }
        }


        string maql, maecn, noidung, model, part, hinhanh, ngayphathanh, ngayapdung, nguoigui;

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0]; // Lấy dòng đầu tiên được chọn
                string value = selectedItem.Text; // Giá trị của cột đầu tiên
                string file = DataProvider.Path_Save + maecn + "\\" + value;
                Process.Start(file);
            }
        
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            F_hinhanh hinh_anh = new F_hinhanh(hinhanh);
            hinh_anh.ShowDialog();
        }

        bool dan_tp, danlk, ghibody, caidatjig, suawsd, submitfa;
        void laythongtin_ecn()
        {
            DataTable dt = ECN_dao.Instance.laynoidungecn(maql);
            maecn = dt.Rows[0][2].ToString();
            model = dt.Rows[0][3].ToString();
            part = dt.Rows[0][4].ToString() +" - " +dt.Rows[0][5].ToString();
            noidung = dt.Rows[0][7].ToString();
            hinhanh = dt.Rows[0][8].ToString();
            filedinhkem = dt.Rows[0][9].ToString();
            ngayphathanh = dt.Rows[0][11].ToString();
            danlk = Convert.ToBoolean(dt.Rows[0][12].ToString());
            dan_tp = Convert.ToBoolean(dt.Rows[0][13].ToString());
            ghibody = Convert.ToBoolean(dt.Rows[0][14].ToString());
            caidatjig = Convert.ToBoolean(dt.Rows[0][15].ToString());
            suawsd = Convert.ToBoolean(dt.Rows[0][16].ToString());
               
            submitfa = Convert.ToBoolean(dt.Rows[0][17].ToString());

            ngayapdung= dt.Rows[0][19].ToString();
            nguoigui = dt.Rows[0][20].ToString();

            nguoi_gui.Text = nguoigui;
            lbl_model.Text = "Model: "+System.Environment.NewLine+ model;
            lbl_part.Text = "Part: " + System.Environment.NewLine + part;
            lbl_noidung.Text = "Content" + System.Environment.NewLine + noidung;
            lbl_ngayphathanh.Text ="Date Issue: " + System.Environment.NewLine+ ngayphathanh;
            lbl_ngayapdung.Text ="Date Apply: " + System.Environment.NewLine + ngayapdung;
            if (hinhanh!="")
            {
                pictureBox1.Image = Image.FromFile(hinhanh);
            }
          
            string[] ds_file = filedinhkem.Split(';');

            for (int i = 0; i < ds_file.Length; i++)
            { listView1.Items.Add(ds_file[i]); }

            if (danlk) { check_dan_lk.Checked = true; } else { check_dan_lk.Checked = false; }
            if (dan_tp) { dantp.Checked = true; }else { dantp.Checked=false; }
            if (ghibody) { check_body.Checked = true; } else { check_body.Checked=false; }
            if (caidatjig) { check_jig.Checked = true; } else { check_jig.Checked = false; }
            if (suawsd) { check_wsd.Checked = true; }
            else
            {
                check_wsd.Checked=false;
            }
            if (submitfa) { check_Fa.Checked = true; } else { check_Fa.Checked = false; }

        }
       
        void laynoidungxacnhan()
        {
           

        
        }
    }
}
