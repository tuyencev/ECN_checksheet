using Ecnfollow.ECN;
using Ecnfollow.Home;
using Ecnfollow.PDE;
using Sunny.UI;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Ecnfollow
{
    public partial class F_Main : UIHeaderAsideMainFrame
    {
        public F_Main()
        {
            InitializeComponent();



            int pageIndex = 1000;

            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
            System.Diagnostics.FileVersionInfo fvi = System.Diagnostics.FileVersionInfo.GetVersionInfo(assembly.Location);
            // AutoUpdater.CheckForUpdateEvent += AutoUpdaterOnCheckForUpdateEvent;
            string version = fvi.FileVersion;
            label2.Text = "Version: " + version;

            if (Convert.ToInt16(F_Login.level) >= 6)
            {
                Aside.CreateNode(AddPage(new Dashboard_MGup(), pageIndex));
            }
            else
            {
                Aside.CreateNode(AddPage(new Dashboard(this), pageIndex));
            }




            pageIndex = 2000;
            TreeNode parent = base.Aside.CreateNode("ECN/AWI/TVP", 61451, 24, pageIndex);
            Aside.CreateChildNode(parent, AddPage(new F_Tiendo(this), ++pageIndex));
            Aside.CreateChildNode(parent, AddPage(new F_Phathanhtailieu(), ++pageIndex));
            if ((F_Login.dept.IndexOf("QA") >= 0 || F_Login.dept.IndexOf("PDE") >= 0) && Convert.ToInt16(F_Login.level) >= 4)
            {
                Aside.CreateChildNode(parent, AddPage(new Create_tailieu(), ++pageIndex));

            }

            Aside.ShowTips = true;
            Aside.SetNodeTipsText(parent.Nodes[0], " ", Color.Red, Color.White);
            Aside.SetNodeTipsText(parent.Nodes[1], " ", Color.Lime, Color.White);
            Aside.SelectPage(1000);


            pageIndex = 3000;
            parent = Aside.CreateNode("Checksheet khác", 61818, 24, pageIndex);
            Aside.CreateChildNode(parent, AddPage(new F_CanxulyPDE(), pageIndex++));
            Aside.CreateChildNode(parent, AddPage(new Taochecksheet(), pageIndex++));
            if (( F_Login.dept.IndexOf("PDE") >= 0) && Convert.ToInt16(F_Login.level) >= 4)
            {
                Aside.CreateChildNode(parent, AddPage(new testsendmail(), ++pageIndex));
            }
        }
        public static T CreateInstance<T>(string fullName)
        {
            Type o = Type.GetType(fullName);
            dynamic obj = Activator.CreateInstance(o, true);
            return (T)obj;//类型转换并返回
        }
        private void Header_MenuItemClick(string text, int menuIndex, int pageIndex)
        {
            switch (menuIndex)
            {
                case 4:
                    UIStyle style = (UIStyle)pageIndex;
                    if (style != UIStyle.Colorful)
                        StyleManager.Style = style;
                    else
                        SelectPage(pageIndex);

                    break;
                default:
                    Aside.SelectPage(pageIndex);
                    break;
            }
        }
  
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void uiAvatar1_Click(object sender, EventArgs e)
        {

        }
        bool dangnhap;
        private void F_Main_Load(object sender, EventArgs e)
        {
            label5.Text = F_Login.tenhienthi;
            label6.Text = F_Login.email;
            timer1.Enabled = true;
            timer1.Interval = 1000;

            if(label5.Text =="")
            {
                uiAvatar.Hide();
                btn_log.Symbol = 560023;
                btn_log.ForeColor= Color.Blue;
                btn_log.Text = "Đăng nhập";
                dangnhap = true;
            }    
            else {

                btn_log.Symbol = 61457;
                btn_log.Text = "Đăng Xuất";
                dangnhap = false;

            }
           Aside.Width = 0;
        }

        private void btn_log_Click(object sender, EventArgs e)
        {
            if (dangnhap)
            {
                F_Login f_Login = new F_Login();
                f_Login.ShowDialog();
            }
            else { Application.Exit(); }
        }
        int i = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            i++;
            if (i==1)
            {
                Aside.Width = 212;  //button1.Text = "Hide\n menu";
                timer1.Start();
            }
            if(i==2)
            {
                Aside.Width = 0;
               i = 0;
                timer1.Stop();
            }
        }

        private void F_Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        int tick = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (i==1)
            {
                tick++;
                if (tick==4) { tick = 0;i = 0; Aside.Width = 0; }

            }
        }
    }
}
