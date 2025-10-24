using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;

namespace Ecnfollow.Dao
{
    public class DataProvider
    {
        private static DataProvider instance;

        public static DataProvider Instance
        {
            get { if (instance == null) instance = new DataProvider(); return DataProvider.instance; }
            private set { DataProvider.instance = value; }
        }
        private DataProvider() { }
        //  private string connectionSTR = @"Data Source=DESKTOP-P7P62VS;Initial Catalog=Checksheet_Elec;User ID=sa;Password=123;Integrated Security=True";
       // public static string Path_Save = @"\\192.168.1.254\data\ECN\";
        public static string Path_Save = @"\\172.30.80.10\FileServer\0000_Common\0.Company Activity\★事務合理化\ECN\";
        // public static string file_export = @"\\192.168.1.254\data\ECN\F09 ECN TVP Handling Check Sheet REV 11.xlsx";
        public static string file_export_ECN = @"\\172.30.80.10\FileServer\0000_Common\0.Company Activity\★事務合理化\ECN\F09 ECN TVP Handling Check Sheet REV 11.xlsx";
        public static string file_export_ERI = @"\\172.30.80.10\FileServer\0000_Common\0.Company Activity\★事務合理化\ERI\F13 ERI.AWI Handling Check Sheet Ver 5.xlsx";

        public static string getconnectionstring()
        {
       // string connectstring = @"Data Source=192.168.1.254;User ID=sa;Password=123;Initial Catalog=Checksheet_Elec";
         string connectstring = @"Data Source=172.30.80.5;User ID=sa;Password=Sa@12345;Initial Catalog=Checksheet_Elec";
          // try
          // {
          //     if (File.Exists(txtpath))
          //     {
          //         using (StreamReader sr = new StreamReader(txtpath))
          //         {
          //             while (sr.Peek() >= 0)
          //             {
          //                 string ss = sr.ReadLine();
          //                 string[] txtsplit = ss.Split(';');
          //                 string sever = txtsplit[0].ToString();
          //                 string userid = txtsplit[1].ToString();
          //                 string password = txtsplit[2].ToString();
          //                 string database = txtsplit[3].ToString();
          //                 connectstring = sever + ";" + userid + ";" + password + ";" + database;
          //
          //             }
          //         }
          //     }
          // }
          // catch (Exception ex)
          // {
          //     MessageBox.Show(ex.Message);
          //
          // }
            return (connectstring);
        }

        public void sendmail (string subject, string body,string[] nguoinhan)
        {
            try
            {
                // Cấu hình SMTP
                SmtpClient smtpClient = new SmtpClient("cemail1.canon-elec.co.jp", 25)
                {
                    EnableSsl = false, // Sử dụng SSL nếu cần thiết
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = true // Không cần cung cấp mật khẩu
                };

                // Tạo email
                MailMessage mail = new MailMessage
                {
                    From = new MailAddress("cev_scan@canon-elec.co.jp", "Checksheet Elec"),
                    Subject = "[No Reply] " + subject,
                    Body = "Dear Users"
                    + Environment.NewLine + body + Environment.NewLine + Environment.NewLine +

                    "--------------------------------------------------------------------------" + Environment.NewLine +
                    "Thanks and Best regards!" 
                     + Environment.NewLine + 
                    "Canon Electronics VietNam CO.,LTD"
                     + Environment.NewLine +
                     "Road 206, Area B, Pho Noi A Industrial Park, Lac Hong Commune, Van Lam District, Hung Yen Province, VietNam"
                     + Environment.NewLine +
                    "*** This is an automated email. Please do not reply to this email."
                     + Environment.NewLine +
                    "***If you need assistance, Please call the hostline :4357 or Email: cev_eng10@canon-elec.co.jp (During business hours)."
                     + Environment.NewLine +
                    "Copyright © 2025 PDE - dept. All rights reserved. Disclaimer if an error occurs!",
                    IsBodyHtml = false
                };

                // Thêm danh sách người nhận
               
                foreach (string recipient in nguoinhan)
                {
                    mail.To.Add(recipient);
                }

           
                smtpClient.Send(mail);
                MessageBox.Show("Email sent successfully to multiple recipients.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending email: " + ex.Message);
            }


        }
        public DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();

            using (SqlConnection connection = new SqlConnection(getconnectionstring()))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                adapter.Fill(data);

                connection.Close();
            }

            return data;
        }

        public int ExecuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;

            using (SqlConnection connection = new SqlConnection(getconnectionstring()))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                data = command.ExecuteNonQuery();

                connection.Close();
            }

            return data;
        }

        public object ExecuteScalar(string query, object[] parameter = null)
        {
            object data = 0;

            using (SqlConnection connection = new SqlConnection(getconnectionstring()))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                data = command.ExecuteScalar();

                connection.Close();
            }

            return data;
        }
    }
}
