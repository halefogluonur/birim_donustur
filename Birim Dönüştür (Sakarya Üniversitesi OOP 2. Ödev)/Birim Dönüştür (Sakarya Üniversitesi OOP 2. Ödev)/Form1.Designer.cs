namespace Birim_Dönüştür__Sakarya_Üniversitesi_OOP_2._Ödev_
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            cmbBirim2 = new ComboBox();
            cmbBirim1 = new ComboBox();
            cmbKategori = new ComboBox();
            groupBox2 = new GroupBox();
            textBirim2 = new TextBox();
            textBirim1 = new TextBox();
            pictureBoxLogo = new PictureBox();
            label1 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // cmbBirim2
            // 
            cmbBirim2.FormattingEnabled = true;
            cmbBirim2.Location = new Point(248, 140);
            cmbBirim2.Name = "cmbBirim2";
            cmbBirim2.Size = new Size(151, 28);
            cmbBirim2.TabIndex = 2;
            cmbBirim2.Text = "Buna Dönüştür";
            cmbBirim2.SelectedIndexChanged += cmbBirim2_SelectedIndexChanged;
            // 
            // cmbBirim1
            // 
            cmbBirim1.FormattingEnabled = true;
            cmbBirim1.Location = new Point(15, 140);
            cmbBirim1.Name = "cmbBirim1";
            cmbBirim1.Size = new Size(151, 28);
            cmbBirim1.TabIndex = 1;
            cmbBirim1.Text = "Bunu";
            cmbBirim1.SelectedIndexChanged += cmbBirim1_SelectedIndexChanged;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Uzunluk", "Kütle", "Zaman", "Hız", "Hacim", "Elektrik", "Termodinamik", "Hafıza", "Isı" });
            cmbKategori.Location = new Point(15, 67);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(151, 28);
            cmbKategori.TabIndex = 0;
            cmbKategori.Text = "Kategori";
            cmbKategori.SelectedIndexChanged += cmKategori_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbKategori);
            groupBox2.Controls.Add(cmbBirim2);
            groupBox2.Controls.Add(textBirim2);
            groupBox2.Controls.Add(cmbBirim1);
            groupBox2.Controls.Add(textBirim1);
            groupBox2.Location = new Point(2, 194);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(637, 293);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // textBirim2
            // 
            textBirim2.Location = new Point(248, 187);
            textBirim2.Name = "textBirim2";
            textBirim2.Size = new Size(205, 27);
            textBirim2.TabIndex = 1;
            textBirim2.TextChanged += textBirim2_TextChanged;
            // 
            // textBirim1
            // 
            textBirim1.Location = new Point(15, 187);
            textBirim1.Name = "textBirim1";
            textBirim1.Size = new Size(205, 27);
            textBirim1.TabIndex = 0;
            textBirim1.TextChanged += textBirim1_TextChanged;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(2, 1);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(149, 187);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 2;
            pictureBoxLogo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(271, 140);
            label1.Name = "label1";
            label1.Size = new Size(13, 20);
            label1.TabIndex = 3;
            label1.Text = " ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 48);
            ClientSize = new Size(639, 487);
            Controls.Add(label1);
            Controls.Add(pictureBoxLogo);
            Controls.Add(groupBox2);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Sakarya Üniversitesi Birim Dönüştürme Uygulaması";
            Load += Form1_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox2;
        private ComboBox cmbBirim2;
        private ComboBox cmbBirim1;
        private ComboBox cmbKategori;
        private TextBox textBirim2;
        private TextBox textBirim1;
        private PictureBox pictureBoxLogo;
        private Label label1;
    }
}
