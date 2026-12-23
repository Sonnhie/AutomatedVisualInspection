namespace AutomatedVisualInspection.WinForms.UserControls
{
    partial class AutomaticInspection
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            pbLiveCamera = new PictureBox();
            panel2 = new Panel();
            label2 = new Label();
            panel3 = new Panel();
            pictureBox2 = new PictureBox();
            panel4 = new Panel();
            label3 = new Label();
            panel5 = new Panel();
            button2 = new Button();
            button1 = new Button();
            label22 = new Label();
            label23 = new Label();
            panel10 = new Panel();
            label21 = new Label();
            label20 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label7 = new Label();
            label6 = new Label();
            label18 = new Label();
            label19 = new Label();
            label16 = new Label();
            label17 = new Label();
            label11 = new Label();
            panel9 = new Panel();
            label9 = new Label();
            label10 = new Label();
            panel8 = new Panel();
            label24 = new Label();
            label8 = new Label();
            label5 = new Label();
            panel6 = new Panel();
            dataGridView1 = new DataGridView();
            panel7 = new Panel();
            label4 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLiveCamera).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel8.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel7.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 214F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 1, 0);
            tableLayoutPanel1.Controls.Add(panel5, 2, 0);
            tableLayoutPanel1.Controls.Add(panel6, 0, 1);
            tableLayoutPanel1.Location = new Point(3, 42);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 63.3147125F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 36.6852875F));
            tableLayoutPanel1.Size = new Size(1041, 551);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(pbLiveCamera);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(5, 5);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new Size(403, 338);
            panel1.TabIndex = 0;
            // 
            // pbLiveCamera
            // 
            pbLiveCamera.BackColor = Color.FromArgb(23, 33, 43);
            pbLiveCamera.BackgroundImage = Properties.Resources.restrict_photography1;
            pbLiveCamera.BackgroundImageLayout = ImageLayout.Center;
            pbLiveCamera.Dock = DockStyle.Fill;
            pbLiveCamera.InitialImage = null;
            pbLiveCamera.Location = new Point(0, 40);
            pbLiveCamera.Name = "pbLiveCamera";
            pbLiveCamera.Size = new Size(403, 298);
            pbLiveCamera.SizeMode = PictureBoxSizeMode.Zoom;
            pbLiveCamera.TabIndex = 1;
            pbLiveCamera.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(403, 40);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(31, 41, 55);
            label2.Location = new Point(15, 11);
            label2.Name = "label2";
            label2.Size = new Size(81, 17);
            label2.TabIndex = 0;
            label2.Text = "Live Camera";
            // 
            // panel3
            // 
            panel3.Controls.Add(pictureBox2);
            panel3.Controls.Add(panel4);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(418, 5);
            panel3.Margin = new Padding(5);
            panel3.Name = "panel3";
            panel3.Size = new Size(403, 338);
            panel3.TabIndex = 1;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(23, 33, 43);
            pictureBox2.BackgroundImage = Properties.Resources.restrict_photography1;
            pictureBox2.BackgroundImageLayout = ImageLayout.Center;
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Location = new Point(0, 40);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(403, 298);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label3);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(403, 40);
            panel4.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(31, 41, 55);
            label3.Location = new Point(15, 11);
            label3.Name = "label3";
            label3.Size = new Size(112, 17);
            label3.TabIndex = 0;
            label3.Text = "Inspection Result";
            // 
            // panel5
            // 
            panel5.AutoScroll = true;
            panel5.BackColor = Color.White;
            panel5.Controls.Add(button2);
            panel5.Controls.Add(button1);
            panel5.Controls.Add(label22);
            panel5.Controls.Add(label23);
            panel5.Controls.Add(panel10);
            panel5.Controls.Add(label21);
            panel5.Controls.Add(label20);
            panel5.Controls.Add(label15);
            panel5.Controls.Add(label14);
            panel5.Controls.Add(label13);
            panel5.Controls.Add(label12);
            panel5.Controls.Add(label7);
            panel5.Controls.Add(label6);
            panel5.Controls.Add(label18);
            panel5.Controls.Add(label19);
            panel5.Controls.Add(label16);
            panel5.Controls.Add(label17);
            panel5.Controls.Add(label11);
            panel5.Controls.Add(panel9);
            panel5.Controls.Add(label9);
            panel5.Controls.Add(label10);
            panel5.Controls.Add(panel8);
            panel5.Controls.Add(label5);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(829, 3);
            panel5.Name = "panel5";
            tableLayoutPanel1.SetRowSpan(panel5, 2);
            panel5.Size = new Size(209, 545);
            panel5.TabIndex = 2;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(100, 116, 139);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Image = Properties.Resources.arrow;
            button2.ImageAlign = ContentAlignment.MiddleRight;
            button2.Location = new Point(9, 497);
            button2.Name = "button2";
            button2.Size = new Size(191, 39);
            button2.TabIndex = 28;
            button2.Text = "  Reset";
            button2.TextImageRelation = TextImageRelation.ImageBeforeText;
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(21, 128, 61);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Image = Properties.Resources.magnifier1;
            button1.ImageAlign = ContentAlignment.MiddleRight;
            button1.Location = new Point(10, 453);
            button1.Name = "button1";
            button1.Size = new Size(190, 39);
            button1.TabIndex = 27;
            button1.Text = "  Inspect";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.FromArgb(31, 41, 55);
            label22.Location = new Point(136, 410);
            label22.Name = "label22";
            label22.Size = new Size(58, 21);
            label22.TabIndex = 26;
            label22.Text = "0.00 %";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label23.ForeColor = Color.FromArgb(100, 116, 139);
            label23.Location = new Point(15, 414);
            label23.Name = "label23";
            label23.Size = new Size(66, 17);
            label23.TabIndex = 25;
            label23.Text = "Yield Rate";
            // 
            // panel10
            // 
            panel10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel10.BackColor = Color.FromArgb(209, 213, 219);
            panel10.Location = new Point(4, 438);
            panel10.Margin = new Padding(0, 8, 0, 8);
            panel10.Name = "panel10";
            panel10.Size = new Size(200, 1);
            panel10.TabIndex = 24;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.ForeColor = Color.FromArgb(31, 41, 55);
            label21.Location = new Point(142, 218);
            label21.Name = "label21";
            label21.Size = new Size(58, 21);
            label21.TabIndex = 23;
            label21.Text = "0.00 %";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = Color.FromArgb(31, 41, 55);
            label20.Location = new Point(142, 188);
            label20.Name = "label20";
            label20.Size = new Size(58, 21);
            label20.TabIndex = 22;
            label20.Text = "0.00 %";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.FromArgb(100, 116, 139);
            label15.Location = new Point(15, 222);
            label15.Name = "label15";
            label15.Size = new Size(93, 17);
            label15.TabIndex = 21;
            label15.Text = "Detection Rate";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.FromArgb(100, 116, 139);
            label14.Location = new Point(15, 192);
            label14.Name = "label14";
            label14.Size = new Size(41, 17);
            label14.TabIndex = 20;
            label14.Text = "Score";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(31, 41, 55);
            label13.Location = new Point(142, 158);
            label13.Name = "label13";
            label13.Size = new Size(28, 21);
            label13.TabIndex = 19;
            label13.Text = "---";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(100, 116, 139);
            label12.Location = new Point(15, 131);
            label12.Name = "label12";
            label12.Size = new Size(70, 17);
            label12.TabIndex = 18;
            label12.Text = "Cycle Time";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(31, 41, 55);
            label7.Location = new Point(144, 127);
            label7.Name = "label7";
            label7.Size = new Size(52, 21);
            label7.TabIndex = 17;
            label7.Text = "0.00 s";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(100, 116, 139);
            label6.Location = new Point(15, 161);
            label6.Name = "label6";
            label6.Size = new Size(45, 17);
            label6.TabIndex = 16;
            label6.Text = "Defect";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.FromArgb(31, 41, 55);
            label18.Location = new Point(175, 376);
            label18.Name = "label18";
            label18.Size = new Size(19, 21);
            label18.TabIndex = 15;
            label18.Text = "0";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.FromArgb(100, 116, 139);
            label19.Location = new Point(15, 380);
            label19.Name = "label19";
            label19.Size = new Size(60, 17);
            label19.TabIndex = 14;
            label19.Text = "NG Parts";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.FromArgb(31, 41, 55);
            label16.Location = new Point(175, 340);
            label16.Name = "label16";
            label16.Size = new Size(19, 21);
            label16.TabIndex = 13;
            label16.Text = "0";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.FromArgb(100, 116, 139);
            label17.Location = new Point(15, 344);
            label17.Name = "label17";
            label17.Size = new Size(59, 17);
            label17.TabIndex = 12;
            label17.Text = "OK Parts";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(9, 280);
            label11.Name = "label11";
            label11.Size = new Size(128, 17);
            label11.TabIndex = 7;
            label11.Text = "Production Counter";
            // 
            // panel9
            // 
            panel9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel9.BackColor = Color.FromArgb(209, 213, 219);
            panel9.Location = new Point(4, 262);
            panel9.Margin = new Padding(0, 8, 0, 8);
            panel9.Name = "panel9";
            panel9.Size = new Size(200, 1);
            panel9.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(31, 41, 55);
            label9.Location = new Point(175, 303);
            label9.Name = "label9";
            label9.Size = new Size(19, 21);
            label9.TabIndex = 5;
            label9.Text = "0";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(100, 116, 139);
            label10.Location = new Point(12, 307);
            label10.Name = "label10";
            label10.Size = new Size(96, 17);
            label10.TabIndex = 4;
            label10.Text = "Total Inspected";
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(100, 116, 139);
            panel8.Controls.Add(label24);
            panel8.Controls.Add(label8);
            panel8.Location = new Point(12, 33);
            panel8.Name = "panel8";
            panel8.Size = new Size(184, 83);
            panel8.TabIndex = 1;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.ForeColor = Color.White;
            label24.Location = new Point(65, 54);
            label24.Name = "label24";
            label24.Size = new Size(50, 15);
            label24.TabIndex = 1;
            label24.Text = "Standby";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(65, 9);
            label8.Name = "label8";
            label8.Size = new Size(50, 21);
            label8.TabIndex = 0;
            label8.Text = "WAIT";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(9, 8);
            label5.Name = "label5";
            label5.Size = new Size(45, 17);
            label5.TabIndex = 0;
            label5.Text = "Result";
            // 
            // panel6
            // 
            tableLayoutPanel1.SetColumnSpan(panel6, 2);
            panel6.Controls.Add(dataGridView1);
            panel6.Controls.Add(panel7);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(3, 351);
            panel6.Name = "panel6";
            panel6.Size = new Size(820, 197);
            panel6.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(226, 232, 240);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.GridColor = Color.FromArgb(229, 231, 235);
            dataGridView1.Location = new Point(0, 36);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.Size = new Size(820, 161);
            dataGridView1.TabIndex = 1;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(label4);
            panel7.Dock = DockStyle.Top;
            panel7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel7.Location = new Point(0, 0);
            panel7.Name = "panel7";
            panel7.Size = new Size(820, 36);
            panel7.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(8, 8);
            label4.Name = "label4";
            label4.Size = new Size(180, 20);
            label4.TabIndex = 0;
            label4.Text = "Recent Inspection Results";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 41, 55);
            label1.Location = new Point(14, 16);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 1;
            label1.Text = "Part Number:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(98, 8);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(243, 23);
            comboBox1.TabIndex = 2;
            // 
            // AutomaticInspection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(tableLayoutPanel1);
            Name = "AutomaticInspection";
            Size = new Size(1047, 596);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLiveCamera).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private ComboBox comboBox1;
        private Panel panel1;
        private PictureBox pbLiveCamera;
        private Panel panel2;
        private Label label2;
        private Panel panel3;
        private PictureBox pictureBox2;
        private Panel panel4;
        private Label label3;
        private Panel panel5;
        private Panel panel6;
        private DataGridView dataGridView1;
        private Panel panel7;
        private Label label4;
        private Label label5;
        private Panel panel8;
        private Label label8;
        private Label label11;
        private Panel panel9;
        private Label label9;
        private Label label10;
        private Label label12;
        private Label label7;
        private Label label6;
        private Label label18;
        private Label label19;
        private Label label16;
        private Label label17;
        private Label label21;
        private Label label20;
        private Label label15;
        private Label label14;
        private Label label13;
        private Button button2;
        private Button button1;
        private Label label22;
        private Label label23;
        private Panel panel10;
        private Label label24;
    }
}
