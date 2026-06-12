namespace Thực_tập_nhận_thức
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            maHoa = new Button();
            SuspendLayout();
            // 
            // maHoa
            // 
            maHoa.BackColor = Color.Transparent;
            maHoa.FlatStyle = FlatStyle.Flat;
            maHoa.Font = new Font("Segoe UI Variable Small", 14F, FontStyle.Bold);
            maHoa.ForeColor = Color.Yellow;
            maHoa.Location = new Point(281, 182);
            maHoa.Name = "maHoa";
            maHoa.Size = new Size(351, 177);
            maHoa.TabIndex = 0;
            maHoa.Text = "MÃ HÓA, GIẢI MÃ";
            maHoa.UseVisualStyleBackColor = false;
            maHoa.Click += maHoa_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ảnh_nhạy_cảm_ngành_cntt;
            ClientSize = new Size(913, 543);
            Controls.Add(maHoa);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button maHoa;
    }
}
