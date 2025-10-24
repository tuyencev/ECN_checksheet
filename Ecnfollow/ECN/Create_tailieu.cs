using Ecnfollow.Dao;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace Ecnfollow.ECN
{
    public partial class Create_tailieu : UIPage
    {
        public Create_tailieu()
        {
            InitializeComponent();
            comboBox1.DataSource = ECN_dao.Instance.Loadtailieu();

            comboBox1.DisplayMember = "tailieu";
            ExcelPackage.LicenseContext = LicenseContext.Commercial;
            if (radioButton1.Checked==true)
            {
                type = 1;
            }
            if (radioButton2.Checked==true)
            {
                type = 0;
            }
        }
        int type;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = ECN_dao.Instance.noidungcheck(comboBox1.Text,type);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i=e.RowIndex;
            if (dataGridView1.Columns[e.ColumnIndex].Name== "Column1" && e.RowIndex >= 0)
            {
                if (ECN_dao.Instance.updatenoidungcheck(dataGridView1.Rows[i].Cells["id"].Value.ToString(),dataGridView1.Rows[i].Cells["noidung"].Value.ToString(), dataGridView1.Rows[i].Cells["tiendo"].Value.ToString(), dataGridView1.Rows[i].Cells["capdo"].Value.ToString(), dataGridView1.Rows[i].Cells["phong"].Value.ToString()))
                {
                    MessageBox.Show("Update thành công");
                }
                else { MessageBox.Show("Có lỗi khi update, Hãy thử lại"); }
            }
            if (dataGridView1.Columns[e.ColumnIndex].Name== "Column2" && e.RowIndex >= 0)
            {
               if( MessageBox.Show("Bạn chắc chắn muốn xóa?","Cảnh báo",MessageBoxButtons.YesNo,MessageBoxIcon.Stop)==DialogResult.Yes)
                {

                    if (ECN_dao.Instance.xoanoidungcheck(dataGridView1.Rows[i].Cells[0].Value.ToString()))
                    {
                        MessageBox.Show("Xóa thành công");
                    }
                    else
                    {
                        MessageBox.Show("Có lỗi khi xóa, hãy xóa lại sau");
                    }
                   
                }    


            }
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            ECN_dao.Instance.themloaitailieu(comboBox1.Text, F_Login.tenhienthi, DateTime.Now.ToString("yyyy-MM-dd"));
            MessageBox.Show("thêm thành công");
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {

            var dept = ECN_dao.Instance.danhsachphongban().ToList();
            var loaitailieu = ECN_dao.Instance.Loadtailieu();
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                Title = "Save Excel File",
                FileName = "SampleTemplate.xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Template");
                    worksheet.Cells[1, 1].Value = "*** Chú ý nội dung các cột theo hướng dẫn sau  *****";
                    worksheet.Cells[1, 1].Style.Font.Color.SetColor(System.Drawing.Color.Blue);


                    worksheet.Cells[2, 4].Value = "Nội Dung Check";
                    worksheet.Cells[2, 4].Style.Font.Color.SetColor(System.Drawing.Color.Black);
                    worksheet.Cells[2, 4].Style.Font.Bold = true;

                    // tiến độ
                    var validation = worksheet.DataValidations.AddListValidation("C4:C100");
                    validation.Formula.Values.Add("1");
                    validation.Formula.Values.Add("2");
                    validation.Formula.Values.Add("3");
                    validation.Formula.Values.Add("4");
                    validation.Formula.Values.Add("5");
                    // Thêm thông báo gợi ý
                    validation.PromptTitle = "Danh sách hợp lệ";
                    validation.Prompt = "Vui lòng chọn giá trị từ danh sách: 1-Họp triển khai, 2-Nhận linh kiện, 3-Tiến hành thay đổi, 4- Xuất hàng, 5-Thực hiện";
                    validation.ShowInputMessage = true;

                    // Thêm thông báo lỗi
                    validation.ErrorTitle = "Giá trị không hợp lệ";
                    validation.Error = "Chỉ được nhập các giá trị trong danh sách: 1,2,3,4,5";
                    validation.ShowErrorMessage = true;

                    // phòng ban
                    var validation2 = worksheet.DataValidations.AddListValidation("D4:D100");
                  //  foreach (var row in dept)
                  //  {
                  //      validation2.Formula.Values.Add(row.Phongban);
                  //  }
                  //  validation2.ErrorTitle = "Giá trị không hợp lệ";
                  //  validation2.Error = "Chỉ được nhập các giá trị trong danh sách";
                  //  validation2.ShowErrorMessage = true;

                    // cấp bậc check
                    var validation3 = worksheet.DataValidations.AddListValidation("E4:E100");
                    validation3.Formula.Values.Add("1");
                    validation3.Formula.Values.Add("2");
                    validation3.Formula.Values.Add("3");
                    validation3.Formula.Values.Add("4");
                    validation3.Formula.Values.Add("5");
                    validation3.Formula.Values.Add("6");
                    validation3.Formula.Values.Add("7");
                    validation3.Formula.Values.Add("8");
                    validation3.Formula.Values.Add("9");
                    validation3.ErrorTitle = "Giá trị không hợp lệ";
                    validation3.Error = "Chỉ được nhập các giá trị trong danh sách";
                    validation3.ShowErrorMessage = true;
                    validation3.PromptTitle = "Danh sách hợp lệ";
                    validation3.Prompt = "Vui lòng chọn giá trị từ danh sách:1-G1,2-G2,3-G3,4-G4,5-G5,6-MG,7-SMG,8-AGM,9-GM";
                    validation3.ShowInputMessage = true;

                    // loại tài liệu

                    var validation4 = worksheet.DataValidations.AddListValidation("F4:F100");
                    for (int i = 0; i < loaitailieu.Rows.Count; i++)
                    {
                        validation4.Formula.Values.Add(loaitailieu.Rows[i][0].ToString());
                    }
                    validation4.ErrorTitle = "Giá trị không hợp lệ";
                    validation4.Error = "Chỉ được nhập các giá trị trong danh sách";
                    validation4.ShowErrorMessage = true;

                    worksheet.Cells[3, 1].Value = "STT";
                    worksheet.Cells[3, 2].Value = "Nội Dung check";
                    worksheet.Cells[3, 3].Value = "ID tiến độ";
                    worksheet.Cells[3, 4].Value = "Phòng ban check";
                    worksheet.Cells[3, 5].Value = "Cấp bậc check";
                    worksheet.Cells[3, 6].Value = "Loại Tài Liệu";

                    worksheet.Column(1).Width = 5;
                    worksheet.Column(2).Width = 50;
                    worksheet.Column(3).Width = 20;
                    worksheet.Column(4).Width = 30;
                    worksheet.Column(5).Width = 20;
                    worksheet.Column(6).Width = 30;

                    using (var range = worksheet.Cells["A3:F40"])
                    {
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                        // Thiết lập màu đường viền (tuỳ chọn)
                        range.Style.Border.Top.Color.SetColor(Color.Blue);
                        range.Style.Border.Bottom.Color.SetColor(Color.Blue);
                        range.Style.Border.Left.Color.SetColor(Color.Blue);
                        range.Style.Border.Right.Color.SetColor(Color.Blue);
                    }
                    FileInfo file = new FileInfo(filePath);
                    package.SaveAs(file);
                }
                MessageBox.Show("download thành công");
            }
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (var package = new ExcelPackage(new FileInfo(openFileDialog.FileName)))
                {
                    var worksheet = package.Workbook.Worksheets[0]; // Lấy sheet đầu tiên
                    int rows = worksheet.Dimension.Rows;           // Số hàng
                    int columns = worksheet.Dimension.Columns;     // Số cột
                    for (int row = 4; row <= rows; row++) // Bắt đầu từ dòng 2 để bỏ qua tiêu đề
                    {
                        string noidung = worksheet.Cells[row, 2].Text;      // Cột 1
                        string tiendo = worksheet.Cells[row, 3].Text;    // Cột 2
                        string level = worksheet.Cells[row, 5].Text;     // Cột 3
                        string dept = worksheet.Cells[row, 4].Text;
                        string loaitailieu = worksheet.Cells[row, 6].Text;
                        ECN_dao.Instance.themnoidungcheck(noidung, tiendo, level, dept, loaitailieu);
                    }
                }
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            type = 1;
            dataGridView1.DataSource = ECN_dao.Instance.noidungcheck(comboBox1.Text, type);
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            type = 0;
            dataGridView1.DataSource = ECN_dao.Instance.noidungcheck(comboBox1.Text, type);
        }
    }
}
