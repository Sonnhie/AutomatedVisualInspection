namespace AutomatedVisualInspection.WinForms
{
    partial class DatasetTrainingForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            HeaderPanel = new Panel();
            label1 = new Label();
            label2 = new Label();
            CmbPartNumber = new ComboBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox2 = new GroupBox();
            button3 = new Button();
            button5 = new Button();
            label6 = new Label();
            label11 = new Label();
            richTextBox1 = new RichTextBox();
            numericUpDown2 = new NumericUpDown();
            numericUpDown1 = new NumericUpDown();
            label8 = new Label();
            progressBar1 = new ProgressBar();
            label7 = new Label();
            groupBox1 = new GroupBox();
            BtnImport = new Button();
            LblStatus = new Label();
            DatasetView = new DataGridView();
            Split = new DataGridViewTextBoxColumn();
            Good = new DataGridViewTextBoxColumn();
            NG = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            BtnBrowseDataset = new Button();
            TxtBoxFolderPath = new TextBox();
            label3 = new Label();
            groupBox3 = new GroupBox();
            panel2 = new Panel();
            label10 = new Label();
            button4 = new Button();
            label9 = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            HeaderPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DatasetView).BeginInit();
            groupBox3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // HeaderPanel
            // 
            HeaderPanel.BackColor = Color.FromArgb(19, 36, 72);
            HeaderPanel.Controls.Add(label1);
            HeaderPanel.Location = new Point(2, 1);
            HeaderPanel.Margin = new Padding(3, 4, 3, 4);
            HeaderPanel.Name = "HeaderPanel";
            HeaderPanel.Size = new Size(1275, 43);
            HeaderPanel.TabIndex = 0;
            HeaderPanel.MouseDown += HeaderPanel_MouseDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(241, 246, 255);
            label1.Location = new Point(10, 8);
            label1.Name = "label1";
            label1.Size = new Size(196, 25);
            label1.TabIndex = 0;
            label1.Text = "Dataset and Training";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(183, 200, 228);
            label2.Location = new Point(32, 58);
            label2.Name = "label2";
            label2.Size = new Size(85, 17);
            label2.TabIndex = 1;
            label2.Text = "Part number";
            // 
            // CmbPartNumber
            // 
            CmbPartNumber.BackColor = Color.FromArgb(16, 32, 64);
            CmbPartNumber.DrawMode = DrawMode.OwnerDrawFixed;
            CmbPartNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            CmbPartNumber.FormattingEnabled = true;
            CmbPartNumber.Location = new Point(35, 79);
            CmbPartNumber.Margin = new Padding(3, 4, 3, 4);
            CmbPartNumber.Name = "CmbPartNumber";
            CmbPartNumber.Size = new Size(249, 27);
            CmbPartNumber.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.0495529F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.9504471F));
            tableLayoutPanel1.Controls.Add(groupBox2, 1, 0);
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(groupBox3, 0, 1);
            tableLayoutPanel1.Location = new Point(35, 124);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 78.9899F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 21.0101013F));
            tableLayoutPanel1.Size = new Size(1209, 480);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(23, 42, 81);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(richTextBox1);
            groupBox2.Controls.Add(numericUpDown2);
            groupBox2.Controls.Add(numericUpDown1);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(progressBar1);
            groupBox2.Controls.Add(label7);
            groupBox2.Font = new Font("Segoe UI", 11.25F);
            groupBox2.ForeColor = Color.FromArgb(241, 246, 255);
            groupBox2.Location = new Point(608, 4);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(598, 369);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Train Model";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(23, 42, 81);
            button3.FlatAppearance.BorderColor = Color.FromArgb(59, 82, 121);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.FromArgb(183, 200, 228);
            button3.Location = new Point(139, 111);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(149, 37);
            button3.TabIndex = 18;
            button3.Text = "Validate Model";
            button3.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(78, 221, 216);
            button5.FlatAppearance.BorderColor = Color.FromArgb(59, 82, 121);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.FromArgb(8, 40, 45);
            button5.Location = new Point(22, 111);
            button5.Margin = new Padding(3, 4, 3, 4);
            button5.Name = "button5";
            button5.Size = new Size(111, 37);
            button5.TabIndex = 17;
            button5.Text = "Train Model";
            button5.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(280, 51);
            label6.Name = "label6";
            label6.Size = new Size(133, 15);
            label6.TabIndex = 16;
            label6.Text = "Training image size (px)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(21, 51);
            label11.Name = "label11";
            label11.Size = new Size(81, 15);
            label11.TabIndex = 15;
            label11.Text = "Dataset folder";
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(16, 32, 64);
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.Font = new Font("Consolas", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(24, 214);
            richTextBox1.Margin = new Padding(3, 4, 3, 4);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(556, 134);
            richTextBox1.TabIndex = 13;
            richTextBox1.Text = "";
            // 
            // numericUpDown2
            // 
            numericUpDown2.BackColor = Color.FromArgb(16, 32, 64);
            numericUpDown2.Font = new Font("Segoe UI", 9.75F);
            numericUpDown2.ForeColor = Color.FromArgb(241, 246, 255);
            numericUpDown2.Location = new Point(284, 74);
            numericUpDown2.Margin = new Padding(3, 8, 3, 8);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(296, 25);
            numericUpDown2.TabIndex = 12;
            // 
            // numericUpDown1
            // 
            numericUpDown1.BackColor = Color.FromArgb(16, 32, 64);
            numericUpDown1.Font = new Font("Segoe UI", 9.75F);
            numericUpDown1.ForeColor = Color.FromArgb(241, 246, 255);
            numericUpDown1.Location = new Point(22, 74);
            numericUpDown1.Margin = new Padding(3, 8, 3, 8);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(256, 25);
            numericUpDown1.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(183, 200, 228);
            label8.Location = new Point(509, 165);
            label8.Name = "label8";
            label8.Size = new Size(71, 15);
            label8.TabIndex = 10;
            label8.Text = "0/30 epochs";
            // 
            // progressBar1
            // 
            progressBar1.BackColor = Color.FromArgb(16, 32, 64);
            progressBar1.Location = new Point(24, 187);
            progressBar1.Margin = new Padding(3, 4, 3, 4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(556, 10);
            progressBar1.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(183, 200, 228);
            label7.Location = new Point(22, 165);
            label7.Name = "label7";
            label7.Size = new Size(80, 15);
            label7.TabIndex = 8;
            label7.Text = "Ready to train";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(23, 42, 81);
            groupBox1.Controls.Add(BtnImport);
            groupBox1.Controls.Add(LblStatus);
            groupBox1.Controls.Add(DatasetView);
            groupBox1.Controls.Add(BtnBrowseDataset);
            groupBox1.Controls.Add(TxtBoxFolderPath);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.FromArgb(241, 246, 255);
            groupBox1.Location = new Point(3, 4);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(599, 369);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Import Dataset";
            // 
            // BtnImport
            // 
            BtnImport.BackColor = Color.FromArgb(23, 42, 81);
            BtnImport.FlatAppearance.BorderColor = Color.FromArgb(59, 82, 121);
            BtnImport.FlatStyle = FlatStyle.Flat;
            BtnImport.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnImport.ForeColor = Color.FromArgb(241, 246, 255);
            BtnImport.Location = new Point(29, 311);
            BtnImport.Margin = new Padding(3, 4, 3, 4);
            BtnImport.Name = "BtnImport";
            BtnImport.Size = new Size(119, 37);
            BtnImport.TabIndex = 6;
            BtnImport.Text = "Import Dataset";
            BtnImport.UseVisualStyleBackColor = false;
            BtnImport.Click += BtnImport_Click;
            // 
            // LblStatus
            // 
            LblStatus.AutoSize = true;
            LblStatus.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblStatus.ForeColor = Color.FromArgb(78, 221, 216);
            LblStatus.Location = new Point(154, 321);
            LblStatus.Name = "LblStatus";
            LblStatus.Size = new Size(131, 17);
            LblStatus.TabIndex = 5;
            LblStatus.Text = "Waiting for images...";
            // 
            // DatasetView
            // 
            DatasetView.AllowUserToAddRows = false;
            DatasetView.BackgroundColor = Color.FromArgb(23, 42, 81);
            DatasetView.BorderStyle = BorderStyle.None;
            DatasetView.CellBorderStyle = DataGridViewCellBorderStyle.None;
            DatasetView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(23, 42, 81);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(241, 246, 255);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(59, 82, 121);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(241, 246, 255);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            DatasetView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            DatasetView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DatasetView.Columns.AddRange(new DataGridViewColumn[] { Split, Good, NG, Total });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(23, 42, 81);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(241, 246, 255);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            DatasetView.DefaultCellStyle = dataGridViewCellStyle2;
            DatasetView.EnableHeadersVisualStyles = false;
            DatasetView.GridColor = Color.FromArgb(59, 82, 121);
            DatasetView.Location = new Point(29, 122);
            DatasetView.Margin = new Padding(3, 4, 3, 4);
            DatasetView.Name = "DatasetView";
            DatasetView.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            DatasetView.Size = new Size(541, 171);
            DatasetView.TabIndex = 3;
            // 
            // Split
            // 
            Split.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Split.HeaderText = "Split";
            Split.Name = "Split";
            Split.ReadOnly = true;
            // 
            // Good
            // 
            Good.HeaderText = "Good";
            Good.Name = "Good";
            Good.ReadOnly = true;
            // 
            // NG
            // 
            NG.HeaderText = "NG";
            NG.Name = "NG";
            NG.ReadOnly = true;
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // BtnBrowseDataset
            // 
            BtnBrowseDataset.BackColor = Color.FromArgb(23, 42, 81);
            BtnBrowseDataset.FlatAppearance.BorderColor = Color.FromArgb(59, 82, 121);
            BtnBrowseDataset.FlatStyle = FlatStyle.Flat;
            BtnBrowseDataset.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnBrowseDataset.ForeColor = Color.FromArgb(241, 246, 255);
            BtnBrowseDataset.Location = new Point(483, 69);
            BtnBrowseDataset.Margin = new Padding(3, 4, 3, 4);
            BtnBrowseDataset.Name = "BtnBrowseDataset";
            BtnBrowseDataset.Size = new Size(87, 30);
            BtnBrowseDataset.TabIndex = 2;
            BtnBrowseDataset.Text = "Browse...";
            BtnBrowseDataset.UseVisualStyleBackColor = false;
            BtnBrowseDataset.Click += BtnBrowseDataset_Click;
            // 
            // TxtBoxFolderPath
            // 
            TxtBoxFolderPath.BackColor = Color.FromArgb(16, 32, 64);
            TxtBoxFolderPath.BorderStyle = BorderStyle.FixedSingle;
            TxtBoxFolderPath.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TxtBoxFolderPath.ForeColor = Color.FromArgb(241, 246, 255);
            TxtBoxFolderPath.Location = new Point(32, 69);
            TxtBoxFolderPath.Margin = new Padding(3, 4, 3, 4);
            TxtBoxFolderPath.Multiline = true;
            TxtBoxFolderPath.Name = "TxtBoxFolderPath";
            TxtBoxFolderPath.ReadOnly = true;
            TxtBoxFolderPath.Size = new Size(445, 30);
            TxtBoxFolderPath.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(32, 42);
            label3.Name = "label3";
            label3.Size = new Size(81, 15);
            label3.TabIndex = 0;
            label3.Text = "Dataset folder";
            // 
            // groupBox3
            // 
            tableLayoutPanel1.SetColumnSpan(groupBox3, 2);
            groupBox3.Controls.Add(panel2);
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(label9);
            groupBox3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.FromArgb(241, 246, 255);
            groupBox3.Location = new Point(3, 383);
            groupBox3.Margin = new Padding(3, 4, 3, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 4, 3, 4);
            groupBox3.Size = new Size(1203, 87);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Candidate Model";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(59, 82, 121);
            panel2.Controls.Add(label10);
            panel2.Location = new Point(22, 33);
            panel2.Name = "panel2";
            panel2.Size = new Size(996, 19);
            panel2.TabIndex = 20;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(3, 2);
            label10.Name = "label10";
            label10.Size = new Size(35, 14);
            label10.TabIndex = 1;
            label10.Text = "----";
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(23, 42, 81);
            button4.FlatAppearance.BorderColor = Color.FromArgb(59, 82, 121);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.FromArgb(183, 200, 228);
            button4.Location = new Point(1036, 26);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(149, 37);
            button4.TabIndex = 19;
            button4.Text = "Use Model";
            button4.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(183, 200, 228);
            label9.Location = new Point(21, 56);
            label9.Name = "label9";
            label9.Size = new Size(315, 17);
            label9.TabIndex = 0;
            label9.Text = "Validate this candidate before using it for inspection.";
            // 
            // DatasetTrainingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 28, 66);
            ClientSize = new Size(1277, 630);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(CmbPartNumber);
            Controls.Add(label2);
            Controls.Add(HeaderPanel);
            Font = new Font("Segoe UI", 10.5F);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "DatasetTrainingForm";
            Text = "Dataset & Training";
            HeaderPanel.ResumeLayout(false);
            HeaderPanel.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DatasetView).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel HeaderPanel;
        private Label label1;
        private Label label2;
        private ComboBox CmbPartNumber;
        private TableLayoutPanel tableLayoutPanel1;
        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private DataGridView DatasetView;
        private Button BtnBrowseDataset;
        private Label label3;
        private ProgressBar progressBar1;
        private Label label7;
        private Label LblStatus;
        private Label label8;
        private RichTextBox richTextBox1;
        private NumericUpDown numericUpDown2;
        private NumericUpDown numericUpDown1;
        private TextBox TxtBoxFolderPath;
        private FolderBrowserDialog folderBrowserDialog1;
        private Label label10;
        private Label label9;
        private Button BtnImport;
        private Label label6;
        private Label label11;
        private Button button5;
        private Button button3;
        private Button button4;
        private DataGridViewTextBoxColumn Split;
        private DataGridViewTextBoxColumn Good;
        private DataGridViewTextBoxColumn NG;
        private DataGridViewTextBoxColumn Total;
        private Panel panel2;
    }
}