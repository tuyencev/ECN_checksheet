using Ecnfollow.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ecnfollow.Dao
{
    public class checksheet_dao
    {
        private static checksheet_dao instance;

        public static checksheet_dao Instance
        {
            get { if (instance == null) instance = new checksheet_dao(); return checksheet_dao.instance; }
            private set { checksheet_dao.instance = value; }
        }
        public bool update(string name, string trangthai)
        {
            string query = string.Format("update dbo.Users set status=N'{1}' WHERE [UserName] = N'{0}'", name, trangthai);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool Insertchecksheet(string loaitailieu, string matailieu, string noidung, string file,string hinhanh,string nguoigui,string ngaygui,string nguoinhan,string ngayhoanthanh,string ketqua)
        {
            string query = string.Format("INSERT dbo.bang_xac_nhan_checksheet ( loaitailieu,matailieu,noidung,[file],hinhanh,nguoigui,ngaygui,nguoinhan,ngayhoanthanh,ketqua)VALUES  ( N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}', N'{8}', N'{9}')", loaitailieu, matailieu, noidung,file,hinhanh,nguoigui,ngaygui,nguoinhan,ngayhoanthanh,ketqua);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public List<Dept> danhsachphongban()
        {
            List<Dept> tableList = new List<Dept>();

            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM [dbo].[dept]");

            foreach (DataRow item in data.Rows)
            {
                Dept table = new Dept(item);
                tableList.Add(table);
            }

            return tableList;
        }

        public DataTable Loadallfile(string nguoigui)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT top 1000 [Loaitailieu],[matailieu],(SUM(ketqua) /(SELECT COUNT(matailieu) FROM [dbo].[bang_xac_nhan_checksheet] AS b2  WHERE b2.matailieu = b1.matailieu)) AS status FROM [Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet] AS b1  where nguoigui=N'"+nguoigui+"' GROUP BY [Loaitailieu],  [matailieu] order by matailieu;");
            return data;
        }

        public DataTable Loadallfiletheoma(string ma)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT top 1000 [Loaitailieu],[matailieu],(SUM(ketqua) /(SELECT COUNT(matailieu) FROM [dbo].[bang_xac_nhan_checksheet] AS b2  WHERE b2.matailieu = b1.matailieu)) AS status FROM [Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet] AS b1  where matailieu=N'" + ma + "' GROUP BY [Loaitailieu],  [matailieu] order by matailieu;");
            return data;
        }


        public DataTable Loadallfile_choky(string nguoinhan)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT top 1000 [Loaitailieu],[matailieu],(SUM(ketqua) /(SELECT COUNT(matailieu) FROM [dbo].[bang_xac_nhan_checksheet] AS b2  WHERE b2.matailieu = b1.matailieu and nguoinhan = N'"+nguoinhan+"')) AS status FROM [Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet] AS b1  where nguoinhan=N'" + nguoinhan+"' and (ketqua=0 or ketqua is null) GROUP BY [Loaitailieu],  [matailieu] order by matailieu;");
            return data;
        }
        public DataTable Loadallfile_daky(string nguoinhan)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT top 1000 [Loaitailieu],[matailieu],(SUM(ketqua) /(SELECT COUNT(matailieu) FROM [dbo].[bang_xac_nhan_checksheet] AS b2 WHERE b2.matailieu = b1.matailieu  and nguoinhan = N'"+nguoinhan+"')) AS status FROM[Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet] AS b1 where nguoinhan = N'"+nguoinhan+"' and ketqua = 1 GROUP BY[Loaitailieu],[matailieu]order by matailieu;");
            return data;
        }


        public DataTable thongtinfile(string ma)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM [Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet] where matailieu='"+ma+ "'order by Noidung");
            return data;
        }


        public DataTable kiemtrahoanthanh(string ma,string  user) {
            DataTable data = DataProvider.Instance.ExecuteQuery("select * FROM [Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet] where matailieu='"+ma+"'and nguoinhan=N'"+user+"' and ketqua=0");
            return data;

        }

        public bool updatexacnhan(string id,   string comment, string file,string date, string nguoiky,string ketqua)
        {
            string query = string.Format("update [Checksheet_Elec].[dbo].[bang_xac_nhan_checksheet] set comment=N'{1}',filedinhkem=N'{2}',date=N'{3}',nguoiky=N'{4}',ketqua=N'{5}' WHERE [id] = N'{0}'", id,comment, file, date, nguoiky, ketqua);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }
    }
}
