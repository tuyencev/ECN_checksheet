using Ecnfollow.Dao;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Ecnfollow.PDE
{
    public partial class testsendmail : UIPage
    {
        public testsendmail()
        {
            InitializeComponent();
        }
        public List<string> laydsmail(string id_tien_do, string maql)
        {

            string[] dsdept = ECN_dao.Instance.deptpending(id_tien_do, maql).Split(';');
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

        private void uiButton1_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked==true)
            {
                DataTable dt = DataProvider.Instance.ExecuteQuery("select phongbannhan ,[thoigian_apdung] FROM [Checksheet_Elec].[dbo].[ThongtinECN] where [maquanly] ='" + textBox2.Text + "'");
                
                string[] dsdept = dt.Rows[0][0].ToString().Split(';');
                string thoigianapdung = dt.Rows[0][1].ToString();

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
                                listBox1.Items.Add(recipient);
                            }
                        }
                    }

                }

               
                DataProvider.Instance.sendmail("" + textBox2.Text + "", "You received a document " + textBox2.Text + " - "  + Environment.NewLine + "The document needs to be approved before "+ thoigianapdung + Environment.NewLine + "Please check and approved", dsemail.ToArray());

            }
            else
            {
                string[] dsmail = laydsmail(textBox1.Text, textBox2.Text).ToArray();
                DataProvider.Instance.sendmail(textBox2.Text + "_" + "step " + textBox1.Text + " has been completed", "Step has been completed.Pls check and approved next step ", dsmail);
            }
           
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            List<string> dsemail = new List<string>();
          string[] email = textBox4.Text.Split(',');
            foreach (string item in email)
            {
                dsemail.Add((string)item);
            }

            DataProvider.Instance.sendmail("", textBox3.Text, dsemail.ToArray());
        }
    }
}
