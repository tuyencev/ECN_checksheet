using Ecnfollow.Dao;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Ecnfollow.ECN
{
    public partial class F_phanhoithongtin : Form
    {
        string maquanly, idnoidung, noi_dung, nguoi_nhan;
        public F_phanhoithongtin(string maql,string id, string noidung,string nguoinhan)
        {
            InitializeComponent();
            maquanly= maql;
            idnoidung= id;
            noi_dung = noidung;
            nguoi_nhan = nguoinhan;
            lblnoidung.Text = noidung;
            lbl_nguoinhan.Text = nguoinhan;
        }

        private void btn_gui_Click(object sender, EventArgs e)
        {
            if (ECN_dao.Instance.nhapphanhoi(maquanly, textBox1.Text, F_Login.tenhienthi,nguoi_nhan, DateTime.Now.ToString("yyyyMMdd")))
            {

                // gui mail
                List<string> dsemail = new List<string>();
                HashSet<string> emailSet = new HashSet<string>();

                List<string> recipients = ECN_dao.Instance.danhsachemail(nguoi_nhan);
                foreach (string recipient in recipients)
                {
                    if (emailSet.Add(recipient))
                    {
                        dsemail.Add(recipient);
                    }
                }
                dsemail.Add(F_Login.email);
                DataProvider.Instance.sendmail(maquanly,"Bạn nhận được phản hồi từ "+F_Login.tenhienthi+ " với yêu cầu: "+textBox1.Text,dsemail.ToArray());


                MessageBox.Show("gửi phản hồi thành công");
            }
            else
            {
                MessageBox.Show("Lỗi mạng hãy thử lại sau");
            }
        }
    }
}
