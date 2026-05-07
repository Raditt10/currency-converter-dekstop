namespace converter_rupiah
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
            components = new System.ComponentModel.Container();
            title = new Label();
            period = new Label();
            listTahun = new ComboBox();
            panel1 = new Panel();
            panel2 = new Panel();
            comboBox3 = new ComboBox();
            textBox2 = new TextBox();
            label6 = new Label();
            textBox1 = new TextBox();
            comboBox2 = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            imageList1 = new ImageList(components);
            panel3 = new Panel();
            textBox3 = new TextBox();
            comboBox4 = new ComboBox();
            label7 = new Label();
            label4 = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // title
            // 
            title.AutoSize = true;
            title.BorderStyle = BorderStyle.Fixed3D;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.Location = new Point(163, 38);
            title.Name = "title";
            title.Size = new Size(475, 48);
            title.TabIndex = 0;
            title.Text = " Currency Converter ( 2023 )";
            title.Click += label1_Click;
            // 
            // period
            // 
            period.AutoSize = true;
            period.Font = new Font("Segoe UI", 10F);
            period.Location = new Point(47, 121);
            period.Name = "period";
            period.Size = new Size(58, 23);
            period.TabIndex = 1;
            period.Text = "Period";
            period.Click += label1_Click_1;
            // 
            // listTahun
            // 
            listTahun.FormattingEnabled = true;
            listTahun.Location = new Point(176, 121);
            listTahun.Name = "listTahun";
            listTahun.Size = new Size(505, 28);
            listTahun.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(78, 279);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 125);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.Controls.Add(comboBox3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 125);
            panel2.TabIndex = 8;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(163, 64);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(79, 28);
            comboBox3.TabIndex = 9;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(21, 65);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 31);
            label6.Name = "label6";
            label6.Size = new Size(96, 20);
            label6.TabIndex = 8;
            label6.Text = "Japanese Yen";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(21, 54);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 7;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(152, 53);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(90, 28);
            comboBox2.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 31);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 5;
            label3.Text = "Japanese Yen";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(99, 270);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 4;
            label2.Text = "Origin Amount :";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // panel3
            // 
            panel3.Controls.Add(textBox3);
            panel3.Controls.Add(comboBox4);
            panel3.Controls.Add(label7);
            panel3.Location = new Point(443, 279);
            panel3.Name = "panel3";
            panel3.Size = new Size(250, 125);
            panel3.TabIndex = 5;
            panel3.Paint += panel3_Paint;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(32, 64);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 9;
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(172, 65);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(66, 28);
            comboBox4.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(32, 31);
            label7.Name = "label7";
            label7.Size = new Size(131, 20);
            label7.TabIndex = 0;
            label7.Text = "Indonesian Rupiah";
            label7.Click += label7_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(461, 270);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 6;
            label4.Text = "Converted to:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 8);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(343, 304);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(94, 67);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 423);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(panel3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(listTahun);
            Controls.Add(period);
            Controls.Add(title);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Currency Converter ( 2023 )";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label title;
        private Label period;
        private ComboBox listTahun;
        private Panel panel1;
        private Label label2;
        private ImageList imageList1;
        private Label label3;
        private Panel panel2;
        private TextBox textBox1;
        private ComboBox comboBox2;
        private Panel panel3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBox2;
        private ComboBox comboBox3;
        private TextBox textBox3;
        private ComboBox comboBox4;
        private PictureBox pictureBox1;
    }
}
