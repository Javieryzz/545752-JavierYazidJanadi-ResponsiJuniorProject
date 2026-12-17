namespace responsi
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtNama = new TextBox();
            cbProyek = new ComboBox();
            cbStatus = new ComboBox();
            label9 = new Label();
            label10 = new Label();
            txtFitur = new TextBox();
            txtBug = new TextBox();
            label11 = new Label();
            label12 = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            label8 = new Label();
            label13 = new Label();
            dgvData = new DataGridView();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(328, 31);
            label1.Name = "label1";
            label1.Size = new Size(118, 32);
            label1.TabIndex = 0;
            label1.Text = "DevTrack";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(274, 63);
            label2.Name = "label2";
            label2.Size = new Size(234, 19);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(36, 95);
            label3.Name = "label3";
            label3.Size = new Size(145, 21);
            label3.TabIndex = 2;
            label3.Text = "DATA DEVELOPER";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(63, 127);
            label4.Name = "label4";
            label4.Size = new Size(118, 19);
            label4.TabIndex = 3;
            label4.Text = "Nama Developer :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(408, 175);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(66, 156);
            label6.Name = "label6";
            label6.Size = new Size(115, 19);
            label6.TabIndex = 5;
            label6.Text = "Pilih Proyek        :";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(66, 186);
            label7.Name = "label7";
            label7.Size = new Size(114, 19);
            label7.TabIndex = 6;
            label7.Text = "Status Kontrak   :";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(187, 127);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(221, 23);
            txtNama.TabIndex = 7;
            txtNama.TextChanged += txtNama_TextChanged;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(187, 156);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(221, 23);
            cbProyek.TabIndex = 8;
            cbProyek.SelectedIndexChanged += cbProyek_SelectedIndexChanged;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(186, 186);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(221, 23);
            cbStatus.TabIndex = 9;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.Location = new Point(87, 257);
            label9.Name = "label9";
            label9.Size = new Size(96, 19);
            label9.TabIndex = 11;
            label9.Text = "Fitur Selesai   :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.Location = new Point(89, 288);
            label10.Name = "label10";
            label10.Size = new Size(95, 19);
            label10.TabIndex = 12;
            label10.Text = "Jumlah Bug   :";
            // 
            // txtFitur
            // 
            txtFitur.Location = new Point(189, 256);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(79, 23);
            txtFitur.TabIndex = 13;
            txtFitur.TextChanged += txtFitur_TextChanged;
            // 
            // txtBug
            // 
            txtBug.Location = new Point(190, 287);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(79, 23);
            txtBug.TabIndex = 14;
            txtBug.TextChanged += txtBug_TextChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.Location = new Point(293, 258);
            label11.Name = "label11";
            label11.Size = new Size(174, 19);
            label11.TabIndex = 15;
            label11.Text = "(Jumlah fitur yg dikerjakan)";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F);
            label12.Location = new Point(293, 288);
            label12.Name = "label12";
            label12.Size = new Size(176, 19);
            label12.TabIndex = 16;
            label12.Text = "(Jumlah bug yg ditemukan)";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(42, 324);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(100, 43);
            btnInsert.TabIndex = 17;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(334, 324);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 43);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(620, 324);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 43);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label8.Location = new Point(39, 224);
            label8.Name = "label8";
            label8.Size = new Size(120, 21);
            label8.TabIndex = 10;
            label8.Text = "DATA KINERJA";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label13.Location = new Point(39, 381);
            label13.Name = "label13";
            label13.Size = new Size(192, 21);
            label13.TabIndex = 20;
            label13.Text = "DAFTAR PERFORMA TIM";
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(42, 405);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(678, 150);
            dgvData.TabIndex = 21;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(42, 31);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(130, 61);
            pictureBox1.TabIndex = 22;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 567);
            Controls.Add(pictureBox1);
            Controls.Add(dgvData);
            Controls.Add(label13);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(txtBug);
            Controls.Add(txtFitur);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(cbStatus);
            Controls.Add(cbProyek);
            Controls.Add(txtNama);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtNama;
        private ComboBox cbProyek;
        private ComboBox cbStatus;
        private Label label9;
        private Label label10;
        private TextBox txtFitur;
        private TextBox txtBug;
        private Label label11;
        private Label label12;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label8;
        private Label label13;
        private DataGridView dgvData;
        private PictureBox pictureBox1;
    }
}
