namespace Ecnfollow
{
    partial class F_Tiendo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.check_inweek = new Sunny.UI.UIRadioButton();
            this.check_pending = new Sunny.UI.UIRadioButton();
            this.check_send = new Sunny.UI.UIRadioButton();
            this.check_approved = new Sunny.UI.UIRadioButton();
            this.txtmaecn = new Sunny.UI.UITextBox();
            this.btn_createECN = new Sunny.UI.UIImageButton();
            this.uiImageButton1 = new Sunny.UI.UIImageButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.alltailieu = new Sunny.UI.UIRadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.btn_createECN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiImageButton1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(427, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 21);
            this.label1.TabIndex = 113;
            this.label1.Text = "List Document";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 146);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1325, 512);
            this.flowLayoutPanel1.TabIndex = 115;
            // 
            // check_inweek
            // 
            this.check_inweek.Checked = true;
            this.check_inweek.Cursor = System.Windows.Forms.Cursors.Hand;
            this.check_inweek.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_inweek.Location = new System.Drawing.Point(8, 42);
            this.check_inweek.MinimumSize = new System.Drawing.Size(1, 1);
            this.check_inweek.Name = "check_inweek";
            this.check_inweek.Size = new System.Drawing.Size(233, 32);
            this.check_inweek.TabIndex = 116;
            this.check_inweek.Text = "Wait Approved in next 7 days";
            this.check_inweek.CheckedChanged += new System.EventHandler(this.check_inweek_CheckedChanged);
            // 
            // check_pending
            // 
            this.check_pending.Cursor = System.Windows.Forms.Cursors.Hand;
            this.check_pending.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_pending.Location = new System.Drawing.Point(247, 42);
            this.check_pending.MinimumSize = new System.Drawing.Size(1, 1);
            this.check_pending.Name = "check_pending";
            this.check_pending.Size = new System.Drawing.Size(121, 32);
            this.check_pending.TabIndex = 117;
            this.check_pending.Text = "Chờ xử lý";
            this.check_pending.CheckedChanged += new System.EventHandler(this.check_pending_CheckedChanged);
            // 
            // check_send
            // 
            this.check_send.Cursor = System.Windows.Forms.Cursors.Hand;
            this.check_send.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_send.Location = new System.Drawing.Point(501, 42);
            this.check_send.MinimumSize = new System.Drawing.Size(1, 1);
            this.check_send.Name = "check_send";
            this.check_send.Size = new System.Drawing.Size(121, 32);
            this.check_send.TabIndex = 118;
            this.check_send.Text = "Send";
            this.check_send.CheckedChanged += new System.EventHandler(this.check_send_CheckedChanged);
            // 
            // check_approved
            // 
            this.check_approved.Cursor = System.Windows.Forms.Cursors.Hand;
            this.check_approved.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_approved.Location = new System.Drawing.Point(374, 42);
            this.check_approved.MinimumSize = new System.Drawing.Size(1, 1);
            this.check_approved.Name = "check_approved";
            this.check_approved.Size = new System.Drawing.Size(121, 32);
            this.check_approved.TabIndex = 119;
            this.check_approved.Text = "Approved";
            this.check_approved.CheckedChanged += new System.EventHandler(this.check_approved_CheckedChanged);
            // 
            // txtmaecn
            // 
            this.txtmaecn.ButtonSymbolOffset = new System.Drawing.Point(0, 0);
            this.txtmaecn.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtmaecn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmaecn.Location = new System.Drawing.Point(3, 83);
            this.txtmaecn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtmaecn.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtmaecn.Name = "txtmaecn";
            this.txtmaecn.Padding = new System.Windows.Forms.Padding(5);
            this.txtmaecn.ShowText = false;
            this.txtmaecn.Size = new System.Drawing.Size(261, 29);
            this.txtmaecn.TabIndex = 120;
            this.txtmaecn.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtmaecn.Watermark = "Search by ECN.no, model, part no, date apply";
            // 
            // btn_createECN
            // 
            this.btn_createECN.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_createECN.BackColor = System.Drawing.Color.Chartreuse;
            this.btn_createECN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_createECN.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.btn_createECN.Image = global::Ecnfollow.Properties.Resources.create_40px;
            this.btn_createECN.Location = new System.Drawing.Point(1012, 42);
            this.btn_createECN.Name = "btn_createECN";
            this.btn_createECN.Size = new System.Drawing.Size(184, 40);
            this.btn_createECN.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btn_createECN.StyleCustomMode = true;
            this.btn_createECN.TabIndex = 114;
            this.btn_createECN.TabStop = false;
            this.btn_createECN.Text = "Create Document";
            this.btn_createECN.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_createECN.Click += new System.EventHandler(this.btn_createECN_Click);
            // 
            // uiImageButton1
            // 
            this.uiImageButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.uiImageButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiImageButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiImageButton1.Image = global::Ecnfollow.Properties.Resources.search_20px;
            this.uiImageButton1.Location = new System.Drawing.Point(283, 83);
            this.uiImageButton1.Name = "uiImageButton1";
            this.uiImageButton1.Size = new System.Drawing.Size(121, 29);
            this.uiImageButton1.Style = Sunny.UI.UIStyle.Orange;
            this.uiImageButton1.StyleCustomMode = true;
            this.uiImageButton1.TabIndex = 121;
            this.uiImageButton1.TabStop = false;
            this.uiImageButton1.Text = "Search";
            this.uiImageButton1.Click += new System.EventHandler(this.uiImageButton1_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkGreen;
            this.label2.Location = new System.Drawing.Point(4, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 15);
            this.label2.TabIndex = 122;
            this.label2.Text = "ECN .No";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkGreen;
            this.label3.Location = new System.Drawing.Point(182, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 15);
            this.label3.TabIndex = 123;
            this.label3.Text = "Model";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkGreen;
            this.label4.Location = new System.Drawing.Point(337, 125);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 15);
            this.label4.TabIndex = 124;
            this.label4.Text = "PartNo";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkGreen;
            this.label5.Location = new System.Drawing.Point(510, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 15);
            this.label5.TabIndex = 124;
            this.label5.Text = "Content";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkGreen;
            this.label6.Location = new System.Drawing.Point(704, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 15);
            this.label6.TabIndex = 124;
            this.label6.Text = "Dept pending/Des";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkGreen;
            this.label7.Location = new System.Drawing.Point(987, 125);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 15);
            this.label7.TabIndex = 125;
            this.label7.Text = "Date apply";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkGreen;
            this.label8.Location = new System.Drawing.Point(877, 125);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 15);
            this.label8.TabIndex = 125;
            this.label8.Text = "Date issued";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkGreen;
            this.label9.Location = new System.Drawing.Point(1088, 125);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 15);
            this.label9.TabIndex = 126;
            this.label9.Text = "View File";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkGreen;
            this.label10.Location = new System.Drawing.Point(1166, 125);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(42, 15);
            this.label10.TabIndex = 127;
            this.label10.Text = "Status";
            // 
            // alltailieu
            // 
            this.alltailieu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.alltailieu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.alltailieu.Location = new System.Drawing.Point(608, 42);
            this.alltailieu.MinimumSize = new System.Drawing.Size(1, 1);
            this.alltailieu.Name = "alltailieu";
            this.alltailieu.Size = new System.Drawing.Size(121, 32);
            this.alltailieu.TabIndex = 128;
            this.alltailieu.Text = "All document";
            // 
            // F_Tiendo
            // 
            this.AllowShowTitle = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1330, 660);
            this.Controls.Add(this.alltailieu);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.uiImageButton1);
            this.Controls.Add(this.txtmaecn);
            this.Controls.Add(this.check_approved);
            this.Controls.Add(this.check_send);
            this.Controls.Add(this.check_pending);
            this.Controls.Add(this.check_inweek);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.btn_createECN);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "F_Tiendo";
            this.Padding = new System.Windows.Forms.Padding(0, 35, 0, 0);
            this.ShowTitle = true;
            this.Symbol = 61953;
            this.Text = "Tiến độ xử lý ECN";
            this.Initialize += new System.EventHandler(this.F_Tiendo_Initialize);
            ((System.ComponentModel.ISupportInitialize)(this.btn_createECN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiImageButton1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private Sunny.UI.UIImageButton btn_createECN;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Sunny.UI.UIRadioButton check_inweek;
        private Sunny.UI.UIRadioButton check_pending;
        private Sunny.UI.UIRadioButton check_send;
        private Sunny.UI.UIRadioButton check_approved;
        private Sunny.UI.UITextBox txtmaecn;
        private Sunny.UI.UIImageButton uiImageButton1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private Sunny.UI.UIRadioButton alltailieu;
    }
}