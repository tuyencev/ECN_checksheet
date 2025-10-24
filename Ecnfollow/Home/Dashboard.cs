using Ecnfollow.Dao;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Ecnfollow.Home
{
    public partial class Dashboard : UIPage
    {
        private F_Main _mainForm;
        public Dashboard(F_Main mainForm)
        {
            _mainForm = mainForm;
            InitializeComponent();
        }
        public static int select;
        private void uiButton1_Click(object sender, EventArgs e)
        {
            select = 1;
            _mainForm.SelectPage(2001);
           
        }

        private void Dashboard_Initialize(object sender, EventArgs e)
        {
            if (Convert.ToInt16(F_Login.level)<6)
            {
                DataTable dt = ECN_dao.Instance.soluongpendingtrongtuan(F_Login.dept, DateTime.Now.AddDays(7).ToString("yyyy-MM-dd"));
                DataTable choxyly = ECN_dao.Instance.soluongpendingtrongtuan(F_Login.dept, DateTime.Now.AddDays(100).ToString("yyyy-MM-dd"));


                if (F_Login.dept.ToLower().Contains("p-qa") || F_Login.dept.ToLower().Contains("assy-line") || F_Login.dept.ToLower().Contains("pdc1"))
                {
                    DataTable des1 = ECN_dao.Instance.soluongthitruong(DateTime.Now.AddDays(7).ToString("yyyy-MM-dd"));
                    DataTable des3 = ECN_dao.Instance.soluongthitruong(DateTime.Now.AddDays(100).ToString("yyyy-MM-dd"));
                    inweek.Text = (Convert.ToInt16(dt.Rows[0][0].ToString()) + Convert.ToInt16(des1.Rows[0][0].ToString())).ToString();
                    pending.Text = (Convert.ToInt16(dt.Rows[0][0].ToString()) + Convert.ToInt16(des3.Rows[0][0].ToString())).ToString();
                }
                else
                {
                    inweek.Text = dt.Rows[0][0].ToString();

                    pending.Text = choxyly.Rows[0][0].ToString();

                }

                approved.Text = ECN_dao.Instance.soluongdaky(F_Login.dept).ToString();

                send.Text = ECN_dao.Instance.soluonggui(F_Login.tenhienthi).ToString();


                check_sheetdagui.Text = checksheet_dao.Instance.Loadallfile(F_Login.tenhienthi).Rows.Count.ToString();

                check_sheetchoxuly.Text = checksheet_dao.Instance.Loadallfile_choky(F_Login.tenhienthi).Rows.Count.ToString();
                check_sheetdaxuly.Text = checksheet_dao.Instance.Loadallfile_daky(F_Login.tenhienthi).Rows.Count.ToString();
            }

            loadchart();
        }

        private void pending_Click(object sender, EventArgs e)
        {
            select = 2;
            _mainForm.SelectPage(2001);
          
        }

        private void approved_Click(object sender, EventArgs e)
        {
            select = 3;
            _mainForm.SelectPage(2001);
        
        }

        private void send_Click(object sender, EventArgs e)
        {
            select = 4;
            _mainForm.SelectPage(2001);
        }

        void loadchart()
        {
            var option = new UIPieOption();
            option.Title = new UITitle();
            option.Title.Text = "Tỷ lệ tài liệu approved chậm";
            option.Title.SubText = "%";
            option.Title.Left = UILeftAlignment.Right;

            //设置ToolTip
            option.ToolTip.Visible = true;

            //设置Legend
            option.Legend = new UILegend();
            option.Legend.Orient = UIOrient.Vertical;
            option.Legend.Top = UITopAlignment.Top;
            option.Legend.Left = UILeftAlignment.Left;

            option.Legend.AddData("Tỷ lệ đúng hạn");
            option.Legend.AddData("Tỷ lệ quá hạn");
         

            //设置Series
            var series = new UIPieSeries();
            series.Name = "StarCount";
            series.Center = new UICenter(50, 55);
            series.Radius = 70;
            series.Label.Show = true;
            series.AddData("Tỷ lệ đúng hạn", 95);
            series.AddData("Tỷ lệ quá hạn", 5);
            option.Series.Clear();
            option.Series.Add(series);

            //设置Option
            uiPieChart1.SetOption(option);


            // bar chart

            string connectionString = DataProvider.getconnectionstring();
            string query = @"
        SELECT 
    COALESCE(A.Year, B.Year) AS Year,
    COALESCE(A.Month, B.Month) AS Month,
    COALESCE(A.NumberOfIssuedManagementCodes, 0) + COALESCE(B.NumberOfIssuedManagementCodes, 0) AS TotalNumberOfIssuedManagementCodes
FROM 
    (SELECT 
        YEAR(ngaygui) AS Year,
        MONTH(ngaygui) AS Month,
        COUNT(DISTINCT matailieu) AS NumberOfIssuedManagementCodes
     FROM [Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet]
     GROUP BY YEAR(ngaygui), MONTH(ngaygui)
    ) A
FULL OUTER JOIN 
    (SELECT 
        YEAR(ngayphathanh) AS Year,
        MONTH(ngayphathanh) AS Month,
        COUNT(DISTINCT maquanly) AS NumberOfIssuedManagementCodes
     FROM [Checksheet_Elec].[dbo].[ThongtinECN]
     GROUP BY YEAR(ngayphathanh), MONTH(ngayphathanh)
    ) B
ON A.Year = B.Year AND A.Month = B.Month
ORDER BY Year, Month;
";

            // Danh sách lưu dữ liệu cho biểu đồ
            List<int> months = new List<int>();
            List<int> issuedManagementCodes = new List<int>();

            // Kết nối và lấy dữ liệu
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            months.Add(reader.GetInt32(1)); // Month
                            issuedManagementCodes.Add(reader.GetInt32(2)); // NumberOfIssuedManagementCodes
                        }
                    }
                }
            }
            UIBarOption option2 = new UIBarOption();
            option2.Title = new UITitle();
            option2.Title.Text = "Số lượng tài liệu được phát hành theo tháng";
            option2.Title.SubText = "BarChart";

            // Tạo biểu đồ và thêm dữ liệu
            var series2 = new UIBarSeries();
            series.Name = "Tài liệu được phát hành";

            // Thêm dữ liệu vào biểu đồ
            for (int i = 0; i < months.Count; i++)
            {
                series2.AddData(issuedManagementCodes[i]);
            }

            option2.Series.Add(series2);

            // Thêm dữ liệu cho trục X (Month)
            foreach (var month in months)
            {
                option2.XAxis.Data.Add(month.ToString());
            }

            // Cài đặt thêm cho biểu đồ nếu cần
            option2.XAxis.Name = "Month";
            option2.YAxis.Name = "Tài liệu được phát hành";
            option2.ToolTip.Visible = true;

            // Đặt dữ liệu vào biểu đồ
            uiBarChart1.SetOption(option2);
        }

        private void check_sheetdagui_Click(object sender, EventArgs e)
        {
            select = 5;
            _mainForm.SelectPage(3000);
        }

        private void check_sheetdaxuly_Click(object sender, EventArgs e)
        {
            select = 6;
            _mainForm.SelectPage(3000);
        }

        private void check_sheetchoxuly_Click(object sender, EventArgs e)
        {
            select = 7;
            _mainForm.SelectPage(3000);
        }
    }
}
