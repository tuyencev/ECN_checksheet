namespace Ecnfollow.PDE
{
    partial class F_CanxulyPDE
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.txtmaecn = new Sunny.UI.UITextBox();
            this.check_approved = new Sunny.UI.UIRadioButton();
            this.check_send = new Sunny.UI.UIRadioButton();
            this.check_pending = new Sunny.UI.UIRadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.uiImageButton1 = new Sunny.UI.UIImageButton();
            ((System.ComponentModel.ISupportInitialize)(this.uiImageButton1)).BeginInit();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 116);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1264, 586);
            this.flowLayoutPanel1.TabIndex = 0;
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // txtmaecn
            // 
            this.txtmaecn.ButtonSymbolOffset = new System.Drawing.Point(0, 0);
            this.txtmaecn.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtmaecn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.txtmaecn.Location = new System.Drawing.Point(10, 79);
            this.txtmaecn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtmaecn.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtmaecn.Name = "txtmaecn";
            this.txtmaecn.Padding = new System.Windows.Forms.Padding(5);
            this.txtmaecn.ShowText = false;
            this.txtmaecn.Size = new System.Drawing.Size(237, 29);
            this.txtmaecn.TabIndex = 127;
            this.txtmaecn.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtmaecn.Watermark = "Nhập nội dung cần tìm";
            // 
            // check_approved
            // 
            this.check_approved.Cursor = System.Windows.Forms.Cursors.Hand;
            this.check_approved.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_approved.Location = new System.Drawing.Point(253, 38);
            this.check_approved.MinimumSize = new System.Drawing.Size(1, 1);
            this.check_approved.Name = "check_approved";
            this.check_approved.Size = new System.Drawing.Size(121, 32);
            this.check_approved.TabIndex = 126;
            this.check_approved.Text = "Đã xử lý";
            this.check_approved.CheckedChanged += new System.EventHandler(this.check_approved_CheckedChanged);
            // 
            // check_send
            // 
            this.check_send.Cursor = System.Windows.Forms.Cursors.Hand;
            this.check_send.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_send.Location = new System.Drawing.Point(10, 39);
            this.check_send.MinimumSize = new System.Drawing.Size(1, 1);
            this.check_send.Name = "check_send";
            this.check_send.Size = new System.Drawing.Size(121, 32);
            this.check_send.TabIndex = 125;
            this.check_send.Text = "Đã gửi";
            this.check_send.CheckedChanged += new System.EventHandler(this.check_send_CheckedChanged);
            // 
            // check_pending
            // 
            this.check_pending.Checked = true;
            this.check_pending.Cursor = System.Windows.Forms.Cursors.Hand;
            this.check_pending.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_pending.Location = new System.Drawing.Point(137, 38);
            this.check_pending.MinimumSize = new System.Drawing.Size(1, 1);
            this.check_pending.Name = "check_pending";
            this.check_pending.Size = new System.Drawing.Size(121, 32);
            this.check_pending.TabIndex = 124;
            this.check_pending.Text = "Chờ xử lý";
            this.check_pending.CheckedChanged += new System.EventHandler(this.check_pending_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(434, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 21);
            this.label1.TabIndex = 122;
            this.label1.Text = "Danh sách tài liệu";
            // 
            // uiImageButton1
            // 
            this.uiImageButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.uiImageButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiImageButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.uiImageButton1.Image = global::Ecnfollow.Properties.Resources.search_20px;
            this.uiImageButton1.Location = new System.Drawing.Point(254, 79);
            this.uiImageButton1.Name = "uiImageButton1";
            this.uiImageButton1.Size = new System.Drawing.Size(121, 29);
            this.uiImageButton1.Style = Sunny.UI.UIStyle.Orange;
            this.uiImageButton1.StyleCustomMode = true;
            this.uiImageButton1.TabIndex = 128;
            this.uiImageButton1.TabStop = false;
            this.uiImageButton1.Text = "Tìm Kiếm";
            this.uiImageButton1.Click += new System.EventHandler(this.uiImageButton1_Click);
            // 
            // F_CanxulyPDE
            // 
            this.AllowShowTitle = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1270, 705);
            this.Controls.Add(this.uiImageButton1);
            this.Controls.Add(this.txtmaecn);
            this.Controls.Add(this.check_approved);
            this.Controls.Add(this.check_send);
            this.Controls.Add(this.check_pending);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "F_CanxulyPDE";
            this.Padding = new System.Windows.Forms.Padding(0, 35, 0, 0);
            this.ShowTitle = true;
            this.Symbol = 61563;
            this.Text = "Folder";
            this.Initialize += new System.EventHandler(this.F_CanxulyPDE_Initialize);
            ((System.ComponentModel.ISupportInitialize)(this.uiImageButton1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Sunny.UI.UIImageButton uiImageButton1;
        private Sunny.UI.UITextBox txtmaecn;
        private Sunny.UI.UIRadioButton check_approved;
        private Sunny.UI.UIRadioButton check_send;
        private Sunny.UI.UIRadioButton check_pending;
        private System.Windows.Forms.Label label1;
    }
}