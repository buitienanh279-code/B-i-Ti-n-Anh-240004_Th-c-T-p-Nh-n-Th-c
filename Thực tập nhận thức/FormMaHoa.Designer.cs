namespace Thực_tập_nhận_thức
{
    partial class FormMaHoa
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
            btnFile = new Button();
            btnMaHoa = new Button();
            btnThoat = new Button();
            txtNoiDungFile = new TextBox();
            txtCaesarKey = new TextBox();
            txtRailKey = new TextBox();
            txtBase64Key = new TextBox();
            lblCaesarKey = new Label();
            lblRailKey = new Label();
            lblBase64Key = new Label();
            btnGiaiMa = new Button();
            SuspendLayout();
            // 
            // btnFile
            // 
            btnFile.Font = new Font("Roboto", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFile.Location = new Point(127, 62);
            btnFile.Name = "btnFile";
            btnFile.Size = new Size(138, 61);
            btnFile.TabIndex = 0;
            btnFile.Text = "FIle";
            btnFile.UseVisualStyleBackColor = true;
            btnFile.Click += btnFile_Click;
            // 
            // btnMaHoa
            // 
            btnMaHoa.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnMaHoa.Location = new Point(225, 411);
            btnMaHoa.Name = "btnMaHoa";
            btnMaHoa.Size = new Size(141, 54);
            btnMaHoa.TabIndex = 1;
            btnMaHoa.Text = "Mã Hóa";
            btnMaHoa.UseVisualStyleBackColor = true;
            btnMaHoa.Click += btnMaHoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnThoat.Location = new Point(625, 411);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(147, 54);
            btnThoat.TabIndex = 2;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // txtNoiDungFile
            // 
            txtNoiDungFile.Location = new Point(345, 62);
            txtNoiDungFile.Multiline = true;
            txtNoiDungFile.Name = "txtNoiDungFile";
            txtNoiDungFile.Size = new Size(334, 61);
            txtNoiDungFile.TabIndex = 3;
            // 
            // txtCaesarKey
            // 
            txtCaesarKey.Location = new Point(252, 179);
            txtCaesarKey.Multiline = true;
            txtCaesarKey.Name = "txtCaesarKey";
            txtCaesarKey.Size = new Size(195, 61);
            txtCaesarKey.TabIndex = 4;
            // 
            // txtRailKey
            // 
            txtRailKey.Location = new Point(544, 179);
            txtRailKey.Multiline = true;
            txtRailKey.Name = "txtRailKey";
            txtRailKey.Size = new Size(194, 66);
            txtRailKey.TabIndex = 5;
            txtRailKey.TextChanged += textBox3_TextChanged;
            // 
            // txtBase64Key
            // 
            txtBase64Key.Location = new Point(410, 301);
            txtBase64Key.Multiline = true;
            txtBase64Key.Name = "txtBase64Key";
            txtBase64Key.Size = new Size(184, 67);
            txtBase64Key.TabIndex = 6;
            // 
            // lblCaesarKey
            // 
            lblCaesarKey.AutoSize = true;
            lblCaesarKey.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCaesarKey.Location = new Point(77, 191);
            lblCaesarKey.Name = "lblCaesarKey";
            lblCaesarKey.Size = new Size(131, 32);
            lblCaesarKey.TabIndex = 8;
            lblCaesarKey.Text = "CaesarKey";
            // 
            // lblRailKey
            // 
            lblRailKey.AutoSize = true;
            lblRailKey.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblRailKey.Location = new Point(799, 191);
            lblRailKey.Name = "lblRailKey";
            lblRailKey.Size = new Size(99, 32);
            lblRailKey.TabIndex = 9;
            lblRailKey.Text = "RailKey";
            lblRailKey.Click += label1_Click;
            // 
            // lblBase64Key
            // 
            lblBase64Key.AutoSize = true;
            lblBase64Key.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBase64Key.Location = new Point(230, 317);
            lblBase64Key.Name = "lblBase64Key";
            lblBase64Key.Size = new Size(136, 32);
            lblBase64Key.TabIndex = 10;
            lblBase64Key.Text = "Base64Key";
            // 
            // btnGiaiMa
            // 
            btnGiaiMa.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnGiaiMa.Location = new Point(440, 411);
            btnGiaiMa.Name = "btnGiaiMa";
            btnGiaiMa.Size = new Size(141, 54);
            btnGiaiMa.TabIndex = 11;
            btnGiaiMa.Text = "Giải Mã";
            btnGiaiMa.UseVisualStyleBackColor = true;
            btnGiaiMa.Click += btnGiaiMa_Click;
            // 
            // FormMaHoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._31;
            ClientSize = new Size(1019, 558);
            Controls.Add(btnGiaiMa);
            Controls.Add(lblBase64Key);
            Controls.Add(lblRailKey);
            Controls.Add(lblCaesarKey);
            Controls.Add(txtBase64Key);
            Controls.Add(txtRailKey);
            Controls.Add(txtCaesarKey);
            Controls.Add(txtNoiDungFile);
            Controls.Add(btnThoat);
            Controls.Add(btnMaHoa);
            Controls.Add(btnFile);
            Name = "FormMaHoa";
            Text = "FormMaHoa";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFile;
        private Button btnMaHoa;
        private Button btnThoat;
        private TextBox txtNoiDungFile;
        private TextBox txtCaesarKey;
        private TextBox txtRailKey;
        private TextBox txtBase64Key;
        private Label lblCaesarKey;
        private Label lblRailKey;
        private Label lblBase64Key;
        private Button btnGiaiMa;
    }
}