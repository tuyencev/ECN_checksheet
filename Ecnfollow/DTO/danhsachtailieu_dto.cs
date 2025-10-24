using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecnfollow.DTO
{
    public class danhsachtailieu_dto
    {
        public danhsachtailieu_dto(string maquanly, string soecn,string noidung, string model, string part, string ngayphathanh,string ngayapdung)
        {
            this.Maquanly = maquanly;
            this.Soecn = soecn;
            this.Noidung = noidung;
            this.Model = model;
            this.Part = part;
            this.Ngayphathanh = ngayphathanh;
            this.Ngayapdung = ngayapdung;



        }

        public danhsachtailieu_dto(DataRow row)
        {
            this.Maquanly = row["maquanly"].ToString();
            this.Soecn = row["soECN"].ToString();
            this.Noidung = row["noidung"].ToString();
            this.Model = row["model"].ToString();
            this.part = row["part"].ToString();
            this.Ngayphathanh = row["ngayphathanh"].ToString() ;
            this.Ngayapdung = row["thoigianapdung"].ToString();

        }

        private string maquanly;
        private string soecn;
        private string noidung;
        private string model;
        private string part;
        private string ngayphathanh;
        private string ngayapdung;


        public string Maquanly { get => maquanly; set => maquanly = value; }
        public string Soecn { get => soecn; set => soecn = value; }
        public string Noidung { get => noidung; set => noidung = value; }
        public string Model { get => model; set => model = value; }
        public string Part { get => part; set => part = value; }
        public string Ngayphathanh { get => ngayphathanh; set => ngayphathanh = value; }
        public string Ngayapdung { get => ngayapdung; set => ngayapdung = value; }
    }
}
