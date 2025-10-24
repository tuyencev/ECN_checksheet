using Ecnfollow.DTO;
using Ecnfollow.ECN;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Ecnfollow.Dao
{
    public class ECN_dao
    {
        private static ECN_dao instance;

        public static ECN_dao Instance
        {
            get { if (instance == null) instance = new ECN_dao(); return ECN_dao.instance; }
            private set { ECN_dao.instance = value; }
        }
        public bool update(string name, string trangthai)
        {
            string query = string.Format("update dbo.Users set status=N'{1}' WHERE [UserName] = N'{0}'", name, trangthai);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool Insertuser(string name, string password, string displayname, string status)
        {
            string query = string.Format("INSERT dbo.Users ( Username,Password,Displayname,status)VALUES  ( N'{0}', N'{1}', N'{2}', N'{3}')", name, password, displayname, status);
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
        public DataTable layusertheodept(string dept)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT [Displayname]  FROM [dbo].[User] where [dept] like'%" + dept + "%'");
            return data;

        }

        public DataTable Loadusername(string username)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM .[dbo].[Users] where [UserName]='" + username + "'");
            return data;
        }

        public DataTable Loadmodel()
        {

            DataTable table = DataProvider.Instance.ExecuteQuery("Select model FROM [Checksheet_Elec].[dbo].[Model_partno] group by model");
            return table;
        }

        public DataTable Loadtailieu()
        {

            DataTable table = DataProvider.Instance.ExecuteQuery("Select tailieu FROM [Checksheet_Elec].[dbo].[loaitailieu] group by tailieu");
            return table;
        }

        public DataTable ds_phongbantheoma(string maql)
        {
            DataTable tabel = DataProvider.Instance.ExecuteQuery("Select [phongbannhan] FROM [Checksheet_Elec].[dbo].[ThongtinECN] where maquanly=" + maql + "");
                return tabel;
        }
        public bool InsertthongtinECN(string maql,string soECN, string model, string partno, string partname,string ver, string noidung,string ngaynhan,bool danlk,bool dantp,bool ghibody,bool caijig,bool suawsd,bool submitfa,bool level, string nguoigui,string ngayphathanh,string hinhanh,string filedinhkem,string ngaydukienapdung,string phongban, string trangthai)
        {
            string query = string.Format("INSERT dbo.[ThongtinECN] ( maquanly,SoECN,Model,Partno,Partname,ver,Noidung,Hinhanh,Filedinhkem,ngaynhan,ngayphathanh,dan_ppb_linhkien,dan_ppb_thanhpham,ghibody,caidatjig,sua_WSD,submit_FA,level_urgent,thoigian_apdung,nguoigui,phongbannhan,trangthai)VALUES  ( N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}', N'{8}', N'{9}', N'{10}', N'{11}', N'{12}', N'{13}', N'{14}', N'{15}', N'{16}', N'{17}', N'{18}', N'{19}', N'{20}',N'{21}')", maql, soECN,model,partno,partname,ver,noidung,hinhanh,filedinhkem,ngaynhan,ngayphathanh,danlk,dantp,ghibody,caijig,suawsd,submitfa,level,ngaydukienapdung,nguoigui,phongban,trangthai);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }


        public void insertecn_tobangxacnhan(string maql, string soecn, string phongban, string loaitailieu,bool typepart)
        {
            using (SqlConnection conn = new SqlConnection(DataProvider.getconnectionstring()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("[sp_Insert_ECN_to_bangxacnhan]", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Thêm tham số
                    cmd.Parameters.AddWithValue("@maquanly", maql);
                    cmd.Parameters.AddWithValue("@SoECN", soecn);
                    cmd.Parameters.AddWithValue("@PhongBanNhan", phongban);
                    cmd.Parameters.AddWithValue("@loaitailieu", loaitailieu);
                    cmd.Parameters.AddWithValue("@type", typepart);
                    // Thực thi Stored Procedure
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool Insertbangxacnhan_thitruong(string maquanly, string soecn,string model, string partno, string partname,string noidung, string filedinhkem,string thitruong,string ngayphathanh,string ngaydukien)
        {
            string query = string.Format("INSERT dbo.[bangxacnhan_thitruong] ( maquanly,soECN,model,Partno,partname,noidung,filedinhkem,thitruong,ngayphathanh,ngaydukienapdung)VALUES  ( N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}', N'{8}', N'{9}')", maquanly, soecn,model, partno, partname,noidung,filedinhkem,thitruong,ngayphathanh,ngaydukien);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public List<danhsachtailieu_dto> danhsachtailieu(string date, string nextweek,string dept)
        {
            List<danhsachtailieu_dto> tableList = new List<danhsachtailieu_dto>();

            DataTable table = DataProvider.Instance.ExecuteQuery("SELECT b.maquanly as maquanly,    max(b.soECN) as soECN,   max(t.Noidung) AS Noidung,    max(t.Model) AS Model,   max(t.Partno +': ' + t.Partname) AS part,    max(t.ngayphathanh) AS ngayphathanh,  max(t.thoigian_apdung) AS thoigianapdung FROM ThongtinECN t INNER JOIN bangxacnhan_ECN b    ON t.SoECN = b.soECN WHERE     b.ketqua = 0   AND t.thoigian_apdung < '" + nextweek + "'and  N'"+dept+"' LIKE N'%' + b.ruleky + N'%' and b.maquanly=t.maquanly group by b.maquanly");
            foreach (DataRow item in table.Rows)
            {
                danhsachtailieu_dto data = new danhsachtailieu_dto(item);
                tableList.Add(data);
            }

            return tableList;
        }

        public List<danhsachtailieu_dto> danhsachtailieu_mg_step1(string dept)
        {
            List<danhsachtailieu_dto> tableList = new List<danhsachtailieu_dto>();

            DataTable table = DataProvider.Instance.ExecuteQuery("SELECT b.maquanly as maquanly,    max(b.soECN) as soECN,   max(t.Noidung) AS Noidung,    max(t.Model) AS Model,   max(t.Partno +': ' + t.Partname) AS part,    max(t.ngayphathanh) AS ngayphathanh,  max(t.thoigian_apdung) AS thoigianapdung FROM ThongtinECN t INNER JOIN bangxacnhan_ECN b    ON t.SoECN = b.soECN WHERE b.maquanly in " +
                "(select maquanly from Checksheet_Elec.dbo.bangxacnhan_ECN where ( id_tiendo=11 and ketqua=0 ) and N'"+dept+"' like '%'+ ruleky +'%' and level>5 and  maquanly in ( SELECT maquanly   FROM[Checksheet_Elec].[dbo].[bangxacnhan_ECN]   WHERE  id_tiendo=1 GROUP BY maquanly   HAVING COUNT(*) = SUM(CASE WHEN ketqua = 1 THEN 1 ELSE 0 END))   group by maquanly ) and b.ketqua = 0  and b.maquanly = t.maquanly group by b.maquanly");
            foreach (DataRow item in table.Rows)
            {
                danhsachtailieu_dto data = new danhsachtailieu_dto(item);
                tableList.Add(data);
            }

            return tableList;
        }


        public List<danhsachtailieu_dto> danhsachtailieu_mg_step3(string dept)
        {
            List<danhsachtailieu_dto> tableList = new List<danhsachtailieu_dto>();

            DataTable table = DataProvider.Instance.ExecuteQuery("SELECT b.maquanly as maquanly,    max(b.soECN) as soECN,   max(t.Noidung) AS Noidung,    max(t.Model) AS Model,   max(t.Partno +': ' + t.Partname) AS part,    max(t.ngayphathanh) AS ngayphathanh,  max(t.thoigian_apdung) AS thoigianapdung FROM ThongtinECN t INNER JOIN bangxacnhan_ECN b    ON t.SoECN = b.soECN WHERE b.maquanly in " +
                "(select maquanly from Checksheet_Elec.dbo.bangxacnhan_ECN where (id_tiendo=31 and ketqua=0 ) and N'" + dept + "' like '%'+ ruleky +'%' and level>5 and  maquanly in ( SELECT maquanly   FROM[Checksheet_Elec].[dbo].[bangxacnhan_ECN]   WHERE  id_tiendo = 3 GROUP BY maquanly   HAVING COUNT(*) = SUM(CASE WHEN ketqua = 1 THEN 1 ELSE 0 END))   group by maquanly ) and b.ketqua = 0  and b.maquanly = t.maquanly group by b.maquanly");
            foreach (DataRow item in table.Rows)
            {
                danhsachtailieu_dto data = new danhsachtailieu_dto(item);
                tableList.Add(data);
            }

            return tableList;
        }

        public List<danhsachtailieu_dto> danhsachtailieuall()
        {
            List<danhsachtailieu_dto> tableList = new List<danhsachtailieu_dto>();

            DataTable table = DataProvider.Instance.ExecuteQuery("SELECT b.maquanly as maquanly,    max(b.soECN) as soECN,   max(t.Noidung) AS Noidung,    max(t.Model) AS Model,   max(t.Partno +': ' + t.Partname) AS part,    max(t.ngayphathanh) AS ngayphathanh,  max(t.thoigian_apdung) AS thoigianapdung FROM ThongtinECN t INNER JOIN bangxacnhan_ECN b    ON t.SoECN = b.soECN group by b.maquanly");
            foreach (DataRow item in table.Rows)
            {
                danhsachtailieu_dto data = new danhsachtailieu_dto(item);
                tableList.Add(data);
            }

            return tableList;
        }
        // list đã gui
        public List<danhsachtailieu_dto> danhsachtailieudagui(string user)
        {
            List<danhsachtailieu_dto> tableList = new List<danhsachtailieu_dto>();

            DataTable table = DataProvider.Instance.ExecuteQuery("SELECT b.maquanly as maquanly, max(b.soECN) as soECN, max(t.Noidung) AS Noidung, max(t.Model) AS Model, max(t.Partno +': ' + t.Partname) AS part, max(t.ngayphathanh) AS ngayphathanh, max(t.thoigian_apdung) AS thoigianapdung FROM ThongtinECN t INNER JOIN bangxacnhan_ECN b ON t.SoECN = b.soECN WHERE t.nguoigui=N'"+user+"'and b.maquanly=t.maquanly group by b.maquanly");
            foreach (DataRow item in table.Rows)
            {
                danhsachtailieu_dto data = new danhsachtailieu_dto(item);
                tableList.Add(data);
            }

            return tableList;
        }
        // list đã ký
        public List<danhsachtailieu_dto> danhsachtailieudaky(string user)
        {
            List<danhsachtailieu_dto> tableList = new List<danhsachtailieu_dto>();

            DataTable table = DataProvider.Instance.ExecuteQuery(" SELECT b.maquanly as maquanly, max(b.soECN) as soECN, max(t.Noidung) AS Noidung, max(t.Model) AS Model, max(t.Partno +': ' + t.Partname) AS part, max(t.ngayphathanh) AS ngayphathanh, max(t.thoigian_apdung) AS thoigianapdung FROM ThongtinECN t INNER JOIN bangxacnhan_ECN b ON t.SoECN = b.soECN WHERE b.nguoiky=N'"+user+"'and b.maquanly=t.maquanly group by b.maquanly");
            foreach (DataRow item in table.Rows)
            {
                danhsachtailieu_dto data = new danhsachtailieu_dto(item);
                tableList.Add(data);
            }

            return tableList;
        }
        //tìm

        public List<danhsachtailieu_dto> danhsachtailieutim(string maecn)
        {
            List<danhsachtailieu_dto> tableList = new List<danhsachtailieu_dto>();

            DataTable table = DataProvider.Instance.ExecuteQuery(" SELECT b.maquanly as maquanly, max(b.soECN) as soECN, max(t.Noidung) AS Noidung, max(t.Model) AS Model, max(t.Partno +': ' + t.Partname) AS part, max(t.ngayphathanh) AS ngayphathanh, max(t.thoigian_apdung) AS thoigianapdung FROM ThongtinECN t INNER JOIN bangxacnhan_ECN b ON t.SoECN = b.soECN WHERE (b.[SoECN] like N'%"+maecn+ "%'  or t.Partno like N'%"+maecn+ "%' or t.Model like N'%"+maecn+ "%' or t.thoigian_apdung like N'%"+maecn+"%') and b.maquanly=t.maquanly group by b.maquanly");
            foreach (DataRow item in table.Rows)
            {
                danhsachtailieu_dto data = new danhsachtailieu_dto(item);
                tableList.Add(data);
            }

            return tableList;
        }

        public DataTable danhsachdeptpending(string maquanly)
        {
            DataTable dataTable = DataProvider.Instance.ExecuteQuery("SELECT [ruleky]   FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN]  where maquanly='" + maquanly + "' and ketqua=0  group by ruleky");
            return dataTable;
        }

        public DataTable laynoidungecn(string maquanly)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("select * FROM [Checksheet_Elec].[dbo].[ThongtinECN] where [maquanly] =N'" + maquanly + "'");
            return data;
        }

        public DataTable laynoidungxacnhan(string maquanly,string id_tiendo,string dept)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("select * FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] where [maquanly] =N'" + maquanly + "' and id_tiendo='"+id_tiendo+"' and '"+dept+"' like '%'+ruleky+'%' order by id");
            return data;
        }
        public DataTable laynoidungxacnhan_MG(string maquanly,int id_tiendo)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery("select * FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] where [maquanly] =N'" + maquanly + "' and id_tiendo='" + id_tiendo + "' order by ruleky, level");
            return data;
        }

        public bool updateketqua(string id, string comment, string yes, string filedinhkem,string date,string nguoiky)
        {
            string query = string.Format("update dbo.[bangxacnhan_ECN] set comment=N'{1}', yes_no_na=N'{2}', file_dinh_kem=N'{3}',date='{4}',nguoiky=N'{5}', ketqua=1 WHERE [id] = N'{0}'", id,comment,yes,filedinhkem,date,nguoiky);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }

        public bool updateketqua_allstep(string id_tiendo, string comment, string yes,  string date, string nguoiky,string maquanly)
        {
            string query = string.Format("update dbo.[bangxacnhan_ECN] set comment=N'{2}', yes_no_na=N'{3}',date='{4}',nguoiky=N'{5}', ketqua=1 WHERE [id_tiendo] = N'{0}' and [maquanly]=N'{1}'", id_tiendo, maquanly, comment,yes, date, nguoiky);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }


        public int tyle(string id_tiendo,string maql)
        {

            DataTable dataTable = DataProvider.Instance.ExecuteQuery("SELECT CASE   WHEN COUNT_ALL = 0 THEN 100  ELSE CAST(COUNT_PASS AS FLOAT) / COUNT_ALL * 100  END AS TyLe FROM (SELECT (SELECT COUNT(id_tiendo)FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] WHERE maquanly = '" + maql+"' AND id_tiendo = '"+id_tiendo+"' AND ketqua = 1) AS COUNT_PASS, (SELECT COUNT(id_tiendo) FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] WHERE maquanly = '"+maql+"' AND id_tiendo = '"+id_tiendo+"') AS COUNT_ALL ) AS SubQuery;");
            double a = Math.Round(Convert.ToDouble(dataTable.Rows[0][0].ToString()),0);
            return (int)a;
        
        }

        public string deptpending(string id,string maql) {

            DataTable dataTable = DataProvider.Instance.ExecuteQuery("SELECT [ruleky]FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] WHERE maquanly = '"+maql+"' AND id_tiendo = '"+id+ "' and ketqua=0 group by ruleky");
            string data="";
            foreach (DataRow item in dataTable.Rows)
            {
              data =data+";" +item[0].ToString();
            }
            return data;
        }
        public string dept_step(string id, string maql)
        {

            DataTable dataTable = DataProvider.Instance.ExecuteQuery("SELECT [ruleky]FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] WHERE maquanly = '" + maql + "' AND id_tiendo = '" + id + "' group by ruleky");
            string data = "";
            foreach (DataRow item in dataTable.Rows)
            {
                data = data + ";" + item[0].ToString();
            }
            return data;
        }

        public DataTable kemtradangnhap(string user,string pass)
        {
            DataTable dataTable = DataProvider.Instance.ExecuteQuery("SELECT * FROM [Checksheet_Elec].[dbo].[user] WHERE username = '" + user + "' AND password = '" + pass + "'");

            return dataTable;

        }
        //

        public DataTable thitruongcanxacnhan(string ngayapdung)
        {

            DataTable dataTable = DataProvider.Instance.ExecuteQuery("select * from [Checksheet_Elec].[dbo].[bangxacnhan_thitruong] where [ngaydukienapdung] < '" + ngayapdung + "'and ([Pdc_pic] = '' OR [Pdc_pic] IS NULL)");
            return dataTable;   
        }


       public DataTable thongtinthitruong(string maql)
        {
            DataTable dataTable = DataProvider.Instance.ExecuteQuery(" select * from [Checksheet_Elec].[dbo].[bangxacnhan_thitruong] where [maquanly]=N'" + maql + "'");
            return dataTable;

        }
        public bool updatethitruong_assy(string id, string body, string user, string comment)
        {
            string query = string.Format("update dbo.[bangxacnhan_thitruong] set body=N'{1}', [Assy_pic]=N'{2}', [assy_comment]=N'{3}' WHERE [id] = N'{0}'", id, body,user,comment);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool updatethitruong_pqa(string id, string user, string comment)
        {
            string query = string.Format("update dbo.[bangxacnhan_thitruong] set  [QA_pic]=N'{1}', [QA_comment]=N'{2}' WHERE [id] = N'{0}'", id,  user, comment);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool updatethitruong_pdc(string id, string user, string comment)
        {
            string query = string.Format("update dbo.[bangxacnhan_thitruong] set  [pdc_pic]=N'{1}', [pdc_comment]=N'{2}' WHERE [id] = N'{0}'", id, user, comment);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }




        ///update ngay apdung
        public bool updatengayapdung(string maquanly,string ngayapdung)
        {
            string query = string.Format("update dbo.[ThongtinECN] set  [thoigian_apdung]=N'{1}' WHERE [maquanly] = N'{0}'", maquanly, ngayapdung);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }

        public bool Inserlog(string noidung, string user, string date)
        {
            string query = string.Format("INSERT dbo.Log ( noidung,[user],date)VALUES  ( N'{0}', N'{1}', N'{2}')", noidung, user, date);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }


        public bool xoadulieu_ecn(string maqly)
        {
            string query = string.Format("delete dbo. [ThongtinECN] where maquanly='"+maqly+"'");
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool xoadulieu_bangxacnhan(string maqly)
        {
            string query = string.Format("delete dbo. [bangxacnhan_ECN] where maquanly='" + maqly + "'");
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool xoadulieu_bangthitruong(string maqly)
        {
            string query = string.Format("delete dbo. [bangxacnhan_thitruong] where maquanly='" + maqly + "'");
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }

        // dem so luong pending 7 ngay


        public DataTable soluongpendingtrongtuan(string dept, string date)
        {
            DataTable dataTable = DataProvider.Instance.ExecuteQuery("SELECT  COUNT( a.[ruleky])  FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] a  inner JOIN   [Checksheet_Elec].[dbo].ThongtinECN b on a.maquanly=b.maquanly  where N'" + dept + "' LIKE N'%' + a.ruleky + N'%'  and a.ketqua=0 and b.thoigian_apdung<'" + date + "' and a.level<=7");
            return dataTable;
        }



        public DataTable soluongpendingtrongtuan_mg_step1(string dept)
        {
            DataTable dataTable = DataProvider.Instance.ExecuteQuery("select maquanly from Checksheet_Elec.dbo.bangxacnhan_ECN where (id_tiendo=11 and ketqua=0 ) and '"+dept+"' like '%'+ ruleky +'%' and level>5 and maquanly in ( SELECT maquanly   FROM[Checksheet_Elec].[dbo].[bangxacnhan_ECN]   WHERE id_tiendo=1 GROUP BY maquanly   HAVING COUNT(*) = SUM(CASE WHEN ketqua = 1 THEN 1 ELSE 0 END))   group by maquanly ");
            return dataTable;
        }
        public DataTable soluongpendingtrongtuan_mg_step3(string dept)
        {
            DataTable dataTable = DataProvider.Instance.ExecuteQuery("select maquanly from Checksheet_Elec.dbo.bangxacnhan_ECN where (id_tiendo=31 and ketqua=0 ) and '" + dept + "' like '%'+ ruleky +'%' and level>5 and maquanly in ( SELECT maquanly   FROM[Checksheet_Elec].[dbo].[bangxacnhan_ECN]   WHERE id_tiendo=3 GROUP BY maquanly   HAVING COUNT(*) = SUM(CASE WHEN ketqua = 1 THEN 1 ELSE 0 END))   group by maquanly ");
            return dataTable;
        }
        public DataTable soluongthitruong(string date)
        {
            DataTable dataTable = DataProvider.Instance.ExecuteQuery("select COUNT(thitruong) from dbo.bangxacnhan_thitruong where ngaydukienapdung <'"+date+"' and Pdc_pic is null");
            return dataTable;
        }

        public int soluongdaky(string dept) {

            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT maquanly  FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] where N'" + dept + "' LIKE N'%' + ruleky + N'%'  and ketqua=1   group by maquanly");
                return data.Rows.Count;
        }

        public int soluongdaky_mg(string nguoiky)
        {

            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT maquanly  FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] where nguoiky= N'"+nguoiky+"'   group by maquanly");
            return data.Rows.Count;
        }

        public int soluonggui(string user)
        {

            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT a.maquanly  FROM [Checksheet_Elec].[dbo].[bangxacnhan_ECN] a inner JOIN   [Checksheet_Elec].[dbo].ThongtinECN b on a.maquanly=b.maquanly  where b.nguoigui=N'" + user + "' group by a.maquanly");
             return data.Rows.Count;
        }


        // lay email
        public List<string> danhsachemail(string dept) {

            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT  [email] FROM [Checksheet_Elec].[dbo].[User] where dept like '%" + dept + "%'");
           List<string> email = new List<string>();
            foreach (DataRow row in data.Rows)
            {

                email.Add(row["email"].ToString());
            }
           return email;

        }

        // lay email theo nguoi
        public string danhsachemailtheonguoi(string user)
        {

            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT  [email] FROM [Checksheet_Elec].[dbo].[User] where Displayname=N'" + user + "'");
           string email = "";
            if (data.Rows.Count>0)
            {
                email = data.Rows[0][0].ToString();
            }
              
           
            return email;

        }

        // lay noi dung chek
        public DataTable noidungcheck(string tailieu,int typepart) {

            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT id,   [noidung]   ,[id_tiendo]   ,[dept]   ,[level]    FROM [Checksheet_Elec].[dbo].[noidungxacnhan]  where loaitailieu=N'" + tailieu + "' and type_part='"+typepart+"'");

            return data;
        }
        /// noi dung check
        /// 
        public bool xoanoidungcheck(string id)
        {
            string query = string.Format("delete dbo. [noidungxacnhan] where id='" + id + "'");
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }
        public bool updatenoidungcheck(string id,string noidung,string tiendo,string level,string dept)
        {
            string query = string.Format("update dbo.[noidungxacnhan] set  [noidung]=N'{1}',id_tiendo=N'{2}',level=N'{3}',dept=N'{4}' WHERE [id] = N'{0}'", id,noidung,tiendo,level, dept);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }


        public bool themnoidungcheck(string noidung, string tiendo, string level,string dept,string loaitailieu)
        {
            string query = string.Format("INSERT dbo.noidungxacnhan ( noidung,id_tiendo,level,dept,loaitailieu)VALUES  ( N'{0}', N'{1}', N'{2}', N'{3}', N'{3}')", noidung, tiendo, level,dept,loaitailieu);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool themloaitailieu(string tailieu, string nguoitao, string date)
        {
            string query = string.Format("INSERT dbo.loaitailieu ( tailieu,nguoitao,ngaytao)VALUES  ( N'{0}', N'{1}', N'{2}')", tailieu, nguoitao, date);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }
        public bool dangky(string tenhienthi,string username, string pass, string capbac,string dept,string email)
        {
            string query = string.Format("INSERT dbo.[User] ( Displayname,username,password,level,dept,email)VALUES  ( N'{0}', N'{1}', N'{2}',N'{3}', N'{4}', N'{5}')", tenhienthi,username,pass,capbac,dept,email);
            int result = DataProvider.Instance.ExecuteNonQuery(query);

            return result > 0;
        }


        public bool nhapphanhoi(string maql, string noidung, string nguoigui,string nguoinhan, string date)
        {
            string query = string.Format("INSERT dbo.[noidungphanhoi] ( maquanly,noidung,nguoigui,ngaygio,nguoinhan)VALUES  ( N'{0}', N'{1}', N'{2}',N'{3}',N'{4}')", maql, noidung, nguoigui, date,nguoinhan);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }
        public DataTable thongtinphanhoi(string maql)
        {
            DataTable table = DataProvider.Instance.ExecuteQuery("select *  FROM [Checksheet_Elec].[dbo].[noidungphanhoi] where [maquanly] ='" + maql + "'");
            return table;
        }
    }
}
