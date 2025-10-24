using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ecnfollow.ECN
{
    public partial class ds_des : UserControl
    {
        
        public ds_des(string id, string maql, string maecn,string model, string partno,string partname, string noidung,string thitruong,string ngayphathanh,  string ngayapdung,string filedinhkem)
        {
            InitializeComponent();
            this.id = id;
            this.maquanly= maql; 
            this.ma_ecn= maecn;
            this.partno= partno;
            this.partname= partname;
            this.noidung= noidung;
            this.thi_truong= thitruong;
            this.ngayphathanh= ngayphathanh;
            this.ngayapdung=ngayapdung;
            this.model= model;
            this.filedinhkem= filedinhkem;


            lblmaECN.Text = ma_ecn;
            lbl_model.Text =model ;
            lbl_part.Text =partno+"_"+partname;
            lbl_noidung.Text = noidung;
            lbl_des.Text = thitruong;
            lbl_ngayphathanh.Text = ngayphathanh.Substring(0,11);
            lbl_ngayapdung.Text = ngayapdung;
        }


        private string maquanly;
        public string Maquanly
        {
            get { return maquanly; }
            set { maquanly = value; }
        }

        private string id;
        public string Id
        {
            get { return id; }

            set { id = value; }
        }
        private string ma_ecn;
        public string Ma_ecn
        {
            get { return ma_ecn; }
            set { ma_ecn = value; }
        }
        private string model;
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        private string partno;
        public string Partno
        {
            get { return partno; }

            set { partno = value; }
        }
        private string partname;
        public string Partname
        {
            get { return partname; }
            set { partname = value; }
        }

        private string noidung;
        public string Noidung
        {
            get { return noidung; }

            set { noidung = value; }
        }
        private string thi_truong;
        public string Thi_truong
        { 
            get { return thi_truong; }
            set { thi_truong = value; }
        }

   
        private string ngayphathanh;
        public string Ngayphathanh

        {
            get { return ngayphathanh; }
            set { ngayphathanh = value; }
        }

        private string ngayapdung;
        public string Ngayapdung
        {
            get { return ngayapdung; }
            set { ngayapdung = value; }
        }

        private string filedinhkem;
        public string Filedinhkem
        {
            get { return filedinhkem; }
            set { filedinhkem = value; }
        }
        private void uiImageButton1_Click(object sender, EventArgs e)
        {
            xn_thitruong xn_Thitruong = new xn_thitruong(id,maquanly,ma_ecn,model,partno,partname,noidung,thi_truong,ngayphathanh,ngayapdung,filedinhkem);
            xn_Thitruong.ShowDialog();
        }

        private void sửaNgàyDựKiếnÁpDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void hủyThịTrườngNàyToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
