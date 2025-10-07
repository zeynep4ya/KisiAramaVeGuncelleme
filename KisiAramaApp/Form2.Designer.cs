namespace KisiAramaApp
{
    partial class Form2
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
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTC = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnGuncelle = new Button();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            txtAd.Location = new Point(362, 68);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(141, 34);
            txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            txtSoyad.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            txtSoyad.Location = new Point(362, 108);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(141, 34);
            txtSoyad.TabIndex = 1;
            // 
            // txtTC
            // 
            txtTC.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            txtTC.Location = new Point(362, 148);
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(141, 34);
            txtTC.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.Location = new Point(313, 74);
            label1.Name = "label1";
            label1.Size = new Size(43, 28);
            label1.TabIndex = 3;
            label1.Text = "Ad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label2.Location = new Point(281, 114);
            label2.Name = "label2";
            label2.Size = new Size(75, 28);
            label2.TabIndex = 4;
            label2.Text = "Soyad:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label3.Location = new Point(314, 154);
            label3.Name = "label3";
            label3.Size = new Size(42, 28);
            label3.TabIndex = 5;
            label3.Text = "TC:";
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = SystemColors.InactiveBorder;
            btnGuncelle.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            btnGuncelle.Location = new Point(362, 208);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(125, 44);
            btnGuncelle.TabIndex = 6;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGuncelle);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTC);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTC;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnGuncelle;
    }
}