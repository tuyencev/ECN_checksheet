namespace Ecnfollow.ECN
{
    partial class Ds_ECN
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ds_ECN));
            this.so = new System.Windows.Forms.Label();
            this.lbl_noidung = new System.Windows.Forms.Label();
            this.txt_comment = new Sunny.UI.UITextBox();
            this.cb_chon = new Sunny.UI.UIComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_nguoiky = new System.Windows.Forms.Label();
            this.rule_ky = new System.Windows.Forms.Label();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.phảnHổiThôngTinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btn_xacnhan = new Sunny.UI.UIButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_load = new Sunny.UI.UIImageButton();
            this.uiPanel1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_load)).BeginInit();
            this.SuspendLayout();
            // 
            // so
            // 
            this.so.AutoSize = true;
            this.so.Location = new System.Drawing.Point(0, 14);
            this.so.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.so.Name = "so";
            this.so.Size = new System.Drawing.Size(19, 17);
            this.so.TabIndex = 0;
            this.so.Text = "1.";
            // 
            // lbl_noidung
            // 
            this.lbl_noidung.Location = new System.Drawing.Point(21, 4);
            this.lbl_noidung.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_noidung.Name = "lbl_noidung";
            this.lbl_noidung.Size = new System.Drawing.Size(293, 34);
            this.lbl_noidung.TabIndex = 1;
            this.lbl_noidung.Text = resources.GetString("lbl_noidung.Text");
            this.lbl_noidung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_noidung.Resize += new System.EventHandler(this.lbl_noidung_Resize);
            // 
            // txt_comment
            // 
            this.txt_comment.ButtonSymbolOffset = new System.Drawing.Point(0, 0);
            this.txt_comment.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_comment.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_comment.Location = new System.Drawing.Point(317, 8);
            this.txt_comment.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_comment.MinimumSize = new System.Drawing.Size(1, 16);
            this.txt_comment.Name = "txt_comment";
            this.txt_comment.Padding = new System.Windows.Forms.Padding(5);
            this.txt_comment.Radius = 8;
            this.txt_comment.ShowText = false;
            this.txt_comment.Size = new System.Drawing.Size(208, 29);
            this.txt_comment.Style = Sunny.UI.UIStyle.Custom;
            this.txt_comment.TabIndex = 2;
            this.txt_comment.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txt_comment.Watermark = "Input comment .....";
            this.txt_comment.WatermarkActiveColor = System.Drawing.Color.Silver;
            this.txt_comment.WatermarkColor = System.Drawing.Color.Silver;
            // 
            // cb_chon
            // 
            this.cb_chon.DataSource = null;
            this.cb_chon.DropDownWidth = 100;
            this.cb_chon.FillColor = System.Drawing.Color.White;
            this.cb_chon.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cb_chon.ItemHeight = 15;
            this.cb_chon.Items.AddRange(new object[] {
            "Yes",
            "No",
            "N/A"});
            this.cb_chon.Location = new System.Drawing.Point(533, 8);
            this.cb_chon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cb_chon.MinimumSize = new System.Drawing.Size(50, 0);
            this.cb_chon.Name = "cb_chon";
            this.cb_chon.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cb_chon.Radius = 8;
            this.cb_chon.Size = new System.Drawing.Size(57, 29);
            this.cb_chon.Style = Sunny.UI.UIStyle.Custom;
            this.cb_chon.TabIndex = 3;
            this.cb_chon.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cb_chon.Watermark = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(839, 28);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 17);
            this.label2.TabIndex = 5;
            this.label2.Text = "2025-01-15";
            // 
            // lbl_nguoiky
            // 
            this.lbl_nguoiky.AutoSize = true;
            this.lbl_nguoiky.Location = new System.Drawing.Point(830, 5);
            this.lbl_nguoiky.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_nguoiky.Name = "lbl_nguoiky";
            this.lbl_nguoiky.Size = new System.Drawing.Size(111, 17);
            this.lbl_nguoiky.TabIndex = 5;
            this.lbl_nguoiky.Text = "Phạm Văn Tuyền";
            // 
            // rule_ky
            // 
            this.rule_ky.AutoSize = true;
            this.rule_ky.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rule_ky.Location = new System.Drawing.Point(696, 14);
            this.rule_ky.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.rule_ky.Name = "rule_ky";
            this.rule_ky.Size = new System.Drawing.Size(30, 15);
            this.rule_ky.TabIndex = 7;
            this.rule_ky.Text = "PDE";
            // 
            // uiPanel1
            // 
            this.uiPanel1.ContextMenuStrip = this.contextMenuStrip1;
            this.uiPanel1.Controls.Add(this.btn_xacnhan);
            this.uiPanel1.Controls.Add(this.pictureBox1);
            this.uiPanel1.Controls.Add(this.lbl_noidung);
            this.uiPanel1.Controls.Add(this.rule_ky);
            this.uiPanel1.Controls.Add(this.so);
            this.uiPanel1.Controls.Add(this.txt_comment);
            this.uiPanel1.Controls.Add(this.lbl_nguoiky);
            this.uiPanel1.Controls.Add(this.cb_chon);
            this.uiPanel1.Controls.Add(this.label2);
            this.uiPanel1.Controls.Add(this.btn_load);
            this.uiPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPanel1.FillColor = System.Drawing.Color.White;
            this.uiPanel1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Radius = 20;
            this.uiPanel1.Size = new System.Drawing.Size(1048, 47);
            this.uiPanel1.Style = Sunny.UI.UIStyle.Custom;
            this.uiPanel1.TabIndex = 8;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiPanel1.Click += new System.EventHandler(this.uiPanel1_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.phảnHổiThôngTinToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(174, 26);
            // 
            // phảnHổiThôngTinToolStripMenuItem
            // 
            this.phảnHổiThôngTinToolStripMenuItem.Image = global::Ecnfollow.Properties.Resources.create_40px;
            this.phảnHổiThôngTinToolStripMenuItem.Name = "phảnHổiThôngTinToolStripMenuItem";
            this.phảnHổiThôngTinToolStripMenuItem.Size = new System.Drawing.Size(173, 22);
            this.phảnHổiThôngTinToolStripMenuItem.Text = "Phản hổi thông tin";
            this.phảnHổiThôngTinToolStripMenuItem.Click += new System.EventHandler(this.phảnHổiThôngTinToolStripMenuItem_Click);
            // 
            // btn_xacnhan
            // 
            this.btn_xacnhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_xacnhan.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this.btn_xacnhan.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this.btn_xacnhan.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this.btn_xacnhan.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.btn_xacnhan.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.btn_xacnhan.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xacnhan.Location = new System.Drawing.Point(970, 10);
            this.btn_xacnhan.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_xacnhan.Name = "btn_xacnhan";
            this.btn_xacnhan.Radius = 10;
            this.btn_xacnhan.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this.btn_xacnhan.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this.btn_xacnhan.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.btn_xacnhan.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this.btn_xacnhan.Size = new System.Drawing.Size(73, 27);
            this.btn_xacnhan.Style = Sunny.UI.UIStyle.Green;
            this.btn_xacnhan.StyleCustomMode = true;
            this.btn_xacnhan.TabIndex = 9;
            this.btn_xacnhan.Text = "Approved";
            this.btn_xacnhan.TipsFont = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xacnhan.Click += new System.EventHandler(this.btn_xacnhan_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Ecnfollow.Properties.Resources.ok_30px;
            this.pictureBox1.Location = new System.Drawing.Point(790, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 30);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // btn_load
            // 
            this.btn_load.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_load.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_load.Image = global::Ecnfollow.Properties.Resources.open_file_folder_30px;
            this.btn_load.Location = new System.Drawing.Point(600, 8);
            this.btn_load.Name = "btn_load";
            this.btn_load.Size = new System.Drawing.Size(85, 29);
            this.btn_load.Style = Sunny.UI.UIStyle.Custom;
            this.btn_load.TabIndex = 4;
            this.btn_load.TabStop = false;
            this.btn_load.Text = "Load file";
            this.btn_load.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_load.Click += new System.EventHandler(this.btn_load_Click);
            // 
            // Ds_ECN
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.uiPanel1);
            this.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Ds_ECN";
            this.Size = new System.Drawing.Size(1048, 47);
            this.Load += new System.EventHandler(this.Ds_ECN_Load);
            this.uiPanel1.ResumeLayout(false);
            this.uiPanel1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btn_load)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label so;
        private Sunny.UI.UITextBox txt_comment;
        private Sunny.UI.UIComboBox cb_chon;
        private Sunny.UI.UIImageButton btn_load;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_nguoiky;
        private System.Windows.Forms.Label rule_ky;
        private Sunny.UI.UIPanel uiPanel1;
        internal System.Windows.Forms.Label lbl_noidung;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Sunny.UI.UIButton btn_xacnhan;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem phảnHổiThôngTinToolStripMenuItem;
    }
}
