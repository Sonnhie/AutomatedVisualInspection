namespace AutomatedVisualInspection.WinForms
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Frame = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            InspectionDetailLbl = new Label();
            InspectionVerdictLbl = new Label();
            label3 = new Label();
            panel2 = new Panel();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            panel3 = new Panel();
            label13 = new Label();
            label12 = new Label();
            ConnectBtn = new Button();
            ManualCaptureBtn = new Button();
            DisconnectBtn = new Button();
            CameraStatusLbl = new Label();
            StartBtn = new Button();
            StopBtn = new Button();
            dataGridView1 = new DataGridView();
            panel4 = new Panel();
            label19 = new Label();
            label15 = new Label();
            panel5 = new Panel();
            label20 = new Label();
            label16 = new Label();
            panel6 = new Panel();
            label21 = new Label();
            label17 = new Label();
            panel7 = new Panel();
            label22 = new Label();
            label18 = new Label();
            label14 = new Label();
            label23 = new Label();
            PartNumbercmb = new ComboBox();
            comboBox2 = new ComboBox();
            label24 = new Label();
            label25 = new Label();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            CameraPortCmb = new ComboBox();
            label2 = new Label();
            PreviewTimer = new System.Windows.Forms.Timer(components);
            NewSampleBtn = new Button();
            lblCurrentView = new Label();
            lblPhysicalPartId = new Label();
            lblSampleStatus = new Label();
            LastInspectionBox = new PictureBox();
            button1 = new Button();
            InspectPart001Btn = new Button();
            ((System.ComponentModel.ISupportInitialize)Frame).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LastInspectionBox).BeginInit();
            SuspendLayout();
            // 
            // Frame
            // 
            Frame.BackColor = Color.FromArgb(1, 7, 54);
            Frame.ErrorImage = (Image)resources.GetObject("Frame.ErrorImage");
            Frame.InitialImage = (Image)resources.GetObject("Frame.InitialImage");
            Frame.Location = new Point(12, 114);
            Frame.Name = "Frame";
            Frame.Size = new Size(475, 363);
            Frame.SizeMode = PictureBoxSizeMode.Zoom;
            Frame.TabIndex = 0;
            Frame.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(749, 9);
            label1.Name = "label1";
            label1.Size = new Size(82, 15);
            label1.TabIndex = 1;
            label1.Text = "Camera Visual";
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(InspectionDetailLbl);
            panel1.Controls.Add(InspectionVerdictLbl);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(875, 114);
            panel1.Name = "panel1";
            panel1.Size = new Size(271, 128);
            panel1.TabIndex = 2;
            // 
            // InspectionDetailLbl
            // 
            InspectionDetailLbl.AutoSize = true;
            InspectionDetailLbl.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InspectionDetailLbl.ForeColor = Color.Lime;
            InspectionDetailLbl.Location = new Point(119, 95);
            InspectionDetailLbl.Name = "InspectionDetailLbl";
            InspectionDetailLbl.Size = new Size(33, 20);
            InspectionDetailLbl.TabIndex = 2;
            InspectionDetailLbl.Text = "----";
            // 
            // InspectionVerdictLbl
            // 
            InspectionVerdictLbl.AutoSize = true;
            InspectionVerdictLbl.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            InspectionVerdictLbl.ForeColor = Color.Lime;
            InspectionVerdictLbl.Location = new Point(30, 52);
            InspectionVerdictLbl.Name = "InspectionVerdictLbl";
            InspectionVerdictLbl.Size = new Size(217, 30);
            InspectionVerdictLbl.TabIndex = 1;
            InspectionVerdictLbl.Text = "Waiting for inspection";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(75, 10);
            label3.Name = "label3";
            label3.Size = new Size(112, 17);
            label3.TabIndex = 0;
            label3.Text = "Inspection Result";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(34, 57, 111);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(875, 248);
            panel2.Name = "panel2";
            panel2.Size = new Size(271, 164);
            panel2.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label11.ForeColor = Color.White;
            label11.Location = new Point(55, 134);
            label11.Name = "label11";
            label11.Size = new Size(23, 17);
            label11.TabIndex = 5;
            label11.Text = "---";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(6, 134);
            label10.Name = "label10";
            label10.Size = new Size(53, 17);
            label10.TabIndex = 4;
            label10.Text = "Target: ";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Lime;
            label9.Location = new Point(6, 92);
            label9.Name = "label9";
            label9.Size = new Size(27, 20);
            label9.TabIndex = 3;
            label9.Text = "---";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(8, 69);
            label8.Name = "label8";
            label8.Size = new Size(72, 17);
            label8.TabIndex = 2;
            label8.Text = "Cycle Time";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(4, 25);
            label7.Name = "label7";
            label7.Size = new Size(36, 25);
            label7.TabIndex = 1;
            label7.Text = "---";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(5, 8);
            label6.Name = "label6";
            label6.Size = new Size(104, 17);
            label6.TabIndex = 0;
            label6.Text = "Defect Detected";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(34, 57, 111);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(label12);
            panel3.Location = new Point(875, 420);
            panel3.Name = "panel3";
            panel3.Size = new Size(271, 57);
            panel3.TabIndex = 4;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label13.ForeColor = Color.White;
            label13.Location = new Point(9, 28);
            label13.Name = "label13";
            label13.Size = new Size(57, 17);
            label13.TabIndex = 5;
            label13.Text = "OpenCV";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label12.ForeColor = Color.White;
            label12.Location = new Point(9, 7);
            label12.Name = "label12";
            label12.Size = new Size(116, 17);
            label12.TabIndex = 3;
            label12.Text = "Inspection engine";
            // 
            // ConnectBtn
            // 
            ConnectBtn.BackColor = Color.Blue;
            ConnectBtn.FlatAppearance.BorderSize = 0;
            ConnectBtn.FlatStyle = FlatStyle.Flat;
            ConnectBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            ConnectBtn.ForeColor = Color.White;
            ConnectBtn.Location = new Point(12, 707);
            ConnectBtn.Name = "ConnectBtn";
            ConnectBtn.Size = new Size(113, 35);
            ConnectBtn.TabIndex = 5;
            ConnectBtn.Text = "Connect";
            ConnectBtn.UseVisualStyleBackColor = false;
            ConnectBtn.Click += ConnectBtn_Click;
            // 
            // ManualCaptureBtn
            // 
            ManualCaptureBtn.BackColor = Color.Gray;
            ManualCaptureBtn.FlatAppearance.BorderSize = 0;
            ManualCaptureBtn.FlatStyle = FlatStyle.Flat;
            ManualCaptureBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            ManualCaptureBtn.ForeColor = Color.White;
            ManualCaptureBtn.Location = new Point(489, 709);
            ManualCaptureBtn.Name = "ManualCaptureBtn";
            ManualCaptureBtn.Size = new Size(113, 35);
            ManualCaptureBtn.TabIndex = 6;
            ManualCaptureBtn.Text = "Capture";
            ManualCaptureBtn.UseVisualStyleBackColor = false;
            ManualCaptureBtn.Click += ManualCaptureBtn_Click_1;
            // 
            // DisconnectBtn
            // 
            DisconnectBtn.BackColor = Color.Red;
            DisconnectBtn.FlatAppearance.BorderSize = 0;
            DisconnectBtn.FlatStyle = FlatStyle.Flat;
            DisconnectBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            DisconnectBtn.ForeColor = Color.White;
            DisconnectBtn.Location = new Point(132, 709);
            DisconnectBtn.Name = "DisconnectBtn";
            DisconnectBtn.Size = new Size(113, 35);
            DisconnectBtn.TabIndex = 7;
            DisconnectBtn.Text = "Disconnect";
            DisconnectBtn.UseVisualStyleBackColor = false;
            DisconnectBtn.Click += DisconnectBtn_Click;
            // 
            // CameraStatusLbl
            // 
            CameraStatusLbl.AutoSize = true;
            CameraStatusLbl.ForeColor = Color.Lime;
            CameraStatusLbl.Location = new Point(33, 125);
            CameraStatusLbl.Name = "CameraStatusLbl";
            CameraStatusLbl.Size = new Size(90, 15);
            CameraStatusLbl.TabIndex = 8;
            CameraStatusLbl.Text = "●  CONNECTED";
            // 
            // StartBtn
            // 
            StartBtn.BackColor = Color.FromArgb(0, 192, 0);
            StartBtn.FlatAppearance.BorderSize = 0;
            StartBtn.FlatStyle = FlatStyle.Flat;
            StartBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            StartBtn.ForeColor = Color.White;
            StartBtn.Location = new Point(251, 708);
            StartBtn.Name = "StartBtn";
            StartBtn.Size = new Size(113, 35);
            StartBtn.TabIndex = 10;
            StartBtn.Text = "Start";
            StartBtn.UseVisualStyleBackColor = false;
            StartBtn.Click += StartBtn_Click;
            // 
            // StopBtn
            // 
            StopBtn.BackColor = Color.Red;
            StopBtn.FlatAppearance.BorderSize = 0;
            StopBtn.FlatStyle = FlatStyle.Flat;
            StopBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            StopBtn.ForeColor = Color.White;
            StopBtn.Location = new Point(370, 709);
            StopBtn.Name = "StopBtn";
            StopBtn.Size = new Size(113, 35);
            StopBtn.TabIndex = 11;
            StopBtn.Text = "Stop";
            StopBtn.UseVisualStyleBackColor = false;
            StopBtn.Click += StopBtn_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(34, 57, 111);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 599);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1134, 102);
            dataGridView1.TabIndex = 12;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(34, 57, 111);
            panel4.Controls.Add(label19);
            panel4.Controls.Add(label15);
            panel4.Location = new Point(12, 483);
            panel4.Name = "panel4";
            panel4.Size = new Size(269, 89);
            panel4.TabIndex = 13;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.White;
            label19.Location = new Point(7, 52);
            label19.Name = "label19";
            label19.Size = new Size(36, 25);
            label19.TabIndex = 2;
            label19.Text = "---";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.White;
            label15.Location = new Point(7, 7);
            label15.Name = "label15";
            label15.Size = new Size(64, 17);
            label15.TabIndex = 0;
            label15.Text = "Inspected";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(34, 57, 111);
            panel5.Controls.Add(label20);
            panel5.Controls.Add(label16);
            panel5.Location = new Point(289, 483);
            panel5.Name = "panel5";
            panel5.Size = new Size(289, 89);
            panel5.TabIndex = 14;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.ForeColor = Color.Lime;
            label20.Location = new Point(6, 52);
            label20.Name = "label20";
            label20.Size = new Size(36, 25);
            label20.TabIndex = 3;
            label20.Text = "---";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.White;
            label16.Location = new Point(6, 7);
            label16.Name = "label16";
            label16.Size = new Size(26, 17);
            label16.TabIndex = 1;
            label16.Text = "OK";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(34, 57, 111);
            panel6.Controls.Add(label21);
            panel6.Controls.Add(label17);
            panel6.Location = new Point(584, 483);
            panel6.Name = "panel6";
            panel6.Size = new Size(285, 89);
            panel6.TabIndex = 15;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.ForeColor = Color.IndianRed;
            label21.Location = new Point(6, 52);
            label21.Name = "label21";
            label21.Size = new Size(36, 25);
            label21.TabIndex = 3;
            label21.Text = "---";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.White;
            label17.Location = new Point(6, 6);
            label17.Name = "label17";
            label17.Size = new Size(27, 17);
            label17.TabIndex = 2;
            label17.Text = "NG";
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(34, 57, 111);
            panel7.Controls.Add(label22);
            panel7.Controls.Add(label18);
            panel7.Location = new Point(875, 483);
            panel7.Name = "panel7";
            panel7.Size = new Size(271, 89);
            panel7.TabIndex = 16;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.ForeColor = Color.DeepSkyBlue;
            label22.Location = new Point(9, 52);
            label22.Name = "label22";
            label22.Size = new Size(36, 25);
            label22.TabIndex = 4;
            label22.Text = "---";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.White;
            label18.Location = new Point(7, 6);
            label18.Name = "label18";
            label18.Size = new Size(36, 17);
            label18.TabIndex = 3;
            label18.Text = "Yield";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.White;
            label14.Location = new Point(12, 575);
            label14.Name = "label14";
            label14.Size = new Size(191, 21);
            label14.TabIndex = 17;
            label14.Text = "Recent Inspection Result";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label23.ForeColor = Color.White;
            label23.Location = new Point(405, 123);
            label23.Name = "label23";
            label23.Size = new Size(75, 17);
            label23.TabIndex = 18;
            label23.Text = "1920 x 1080";
            // 
            // PartNumbercmb
            // 
            PartNumbercmb.BackColor = Color.FromArgb(34, 57, 111);
            PartNumbercmb.DropDownStyle = ComboBoxStyle.DropDownList;
            PartNumbercmb.FlatStyle = FlatStyle.Flat;
            PartNumbercmb.ForeColor = Color.White;
            PartNumbercmb.FormattingEnabled = true;
            PartNumbercmb.Location = new Point(140, 85);
            PartNumbercmb.Name = "PartNumbercmb";
            PartNumbercmb.Size = new Size(347, 23);
            PartNumbercmb.TabIndex = 19;
            // 
            // comboBox2
            // 
            comboBox2.BackColor = Color.FromArgb(34, 57, 111);
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.ForeColor = Color.White;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(493, 85);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(376, 23);
            comboBox2.TabIndex = 20;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label24.ForeColor = Color.White;
            label24.Location = new Point(140, 65);
            label24.Name = "label24";
            label24.Size = new Size(141, 17);
            label24.TabIndex = 21;
            label24.Text = "Selected Part Number";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label25.ForeColor = Color.White;
            label25.Location = new Point(491, 65);
            label25.Name = "label25";
            label25.Size = new Size(110, 17);
            label25.TabIndex = 22;
            label25.Text = "Inspection Mode";
            // 
            // button6
            // 
            button6.AutoSize = true;
            button6.BackColor = Color.FromArgb(34, 57, 111);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Popup;
            button6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(19, 23);
            button6.Name = "button6";
            button6.Size = new Size(84, 25);
            button6.TabIndex = 23;
            button6.Text = "Inspection";
            button6.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            button7.AutoSize = true;
            button7.BackColor = Color.FromArgb(34, 57, 111);
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Popup;
            button7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button7.ForeColor = Color.White;
            button7.Location = new Point(109, 23);
            button7.Name = "button7";
            button7.Size = new Size(84, 25);
            button7.TabIndex = 24;
            button7.Text = "Products";
            button7.UseVisualStyleBackColor = false;
            // 
            // button8
            // 
            button8.AutoSize = true;
            button8.BackColor = Color.FromArgb(34, 57, 111);
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Popup;
            button8.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button8.ForeColor = Color.White;
            button8.Location = new Point(199, 23);
            button8.Name = "button8";
            button8.Size = new Size(84, 25);
            button8.TabIndex = 25;
            button8.Text = "Recipes";
            button8.UseVisualStyleBackColor = false;
            // 
            // button9
            // 
            button9.AutoSize = true;
            button9.BackColor = Color.FromArgb(34, 57, 111);
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Popup;
            button9.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button9.ForeColor = Color.White;
            button9.Location = new Point(289, 23);
            button9.Name = "button9";
            button9.Size = new Size(84, 25);
            button9.TabIndex = 26;
            button9.Text = "History";
            button9.UseVisualStyleBackColor = false;
            // 
            // button10
            // 
            button10.AutoSize = true;
            button10.BackColor = Color.FromArgb(34, 57, 111);
            button10.FlatAppearance.BorderSize = 0;
            button10.FlatStyle = FlatStyle.Popup;
            button10.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button10.ForeColor = Color.White;
            button10.Location = new Point(379, 23);
            button10.Name = "button10";
            button10.Size = new Size(84, 25);
            button10.TabIndex = 27;
            button10.Text = "Analytics";
            button10.UseVisualStyleBackColor = false;
            // 
            // button11
            // 
            button11.AutoSize = true;
            button11.BackColor = Color.FromArgb(34, 57, 111);
            button11.FlatAppearance.BorderSize = 0;
            button11.FlatStyle = FlatStyle.Popup;
            button11.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button11.ForeColor = Color.White;
            button11.Location = new Point(468, 23);
            button11.Name = "button11";
            button11.Size = new Size(84, 25);
            button11.TabIndex = 28;
            button11.Text = "Settings";
            button11.UseVisualStyleBackColor = false;
            // 
            // CameraPortCmb
            // 
            CameraPortCmb.BackColor = Color.FromArgb(34, 57, 111);
            CameraPortCmb.DropDownStyle = ComboBoxStyle.DropDownList;
            CameraPortCmb.FlatStyle = FlatStyle.Flat;
            CameraPortCmb.ForeColor = Color.White;
            CameraPortCmb.FormattingEnabled = true;
            CameraPortCmb.Items.AddRange(new object[] { "0", "1", "2" });
            CameraPortCmb.Location = new Point(12, 85);
            CameraPortCmb.Name = "CameraPortCmb";
            CameraPortCmb.Size = new Size(122, 23);
            CameraPortCmb.TabIndex = 31;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(10, 65);
            label2.Name = "label2";
            label2.Size = new Size(84, 17);
            label2.TabIndex = 32;
            label2.Text = "Camera Port";
            // 
            // PreviewTimer
            // 
            PreviewTimer.Interval = 33;
            PreviewTimer.Tick += PreviewTimer_Tick;
            // 
            // NewSampleBtn
            // 
            NewSampleBtn.BackColor = Color.Gray;
            NewSampleBtn.FlatAppearance.BorderSize = 0;
            NewSampleBtn.FlatStyle = FlatStyle.Flat;
            NewSampleBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            NewSampleBtn.ForeColor = Color.White;
            NewSampleBtn.Location = new Point(842, 708);
            NewSampleBtn.Name = "NewSampleBtn";
            NewSampleBtn.Size = new Size(113, 35);
            NewSampleBtn.TabIndex = 33;
            NewSampleBtn.Text = "New Sample";
            NewSampleBtn.UseVisualStyleBackColor = false;
            NewSampleBtn.Click += NewSampleBtn_Click;
            // 
            // lblCurrentView
            // 
            lblCurrentView.AutoSize = true;
            lblCurrentView.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblCurrentView.ForeColor = Color.White;
            lblCurrentView.Location = new Point(28, 448);
            lblCurrentView.Name = "lblCurrentView";
            lblCurrentView.Size = new Size(0, 17);
            lblCurrentView.TabIndex = 34;
            // 
            // lblPhysicalPartId
            // 
            lblPhysicalPartId.AutoSize = true;
            lblPhysicalPartId.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblPhysicalPartId.ForeColor = Color.White;
            lblPhysicalPartId.Location = new Point(131, 448);
            lblPhysicalPartId.Name = "lblPhysicalPartId";
            lblPhysicalPartId.Size = new Size(0, 17);
            lblPhysicalPartId.TabIndex = 35;
            // 
            // lblSampleStatus
            // 
            lblSampleStatus.AutoSize = true;
            lblSampleStatus.ForeColor = Color.Lime;
            lblSampleStatus.Location = new Point(245, 448);
            lblSampleStatus.Name = "lblSampleStatus";
            lblSampleStatus.Size = new Size(0, 15);
            lblSampleStatus.TabIndex = 36;
            // 
            // LastInspectionBox
            // 
            LastInspectionBox.BackColor = Color.FromArgb(1, 7, 54);
            LastInspectionBox.ErrorImage = (Image)resources.GetObject("LastInspectionBox.ErrorImage");
            LastInspectionBox.InitialImage = (Image)resources.GetObject("LastInspectionBox.InitialImage");
            LastInspectionBox.Location = new Point(493, 114);
            LastInspectionBox.Name = "LastInspectionBox";
            LastInspectionBox.Size = new Size(376, 363);
            LastInspectionBox.SizeMode = PictureBoxSizeMode.Zoom;
            LastInspectionBox.TabIndex = 37;
            LastInspectionBox.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Gray;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(608, 709);
            button1.Name = "button1";
            button1.Size = new Size(113, 35);
            button1.TabIndex = 38;
            button1.Text = "Inspect";
            button1.UseVisualStyleBackColor = false;
            // 
            // InspectPart001Btn
            // 
            InspectPart001Btn.Location = new Point(884, 65);
            InspectPart001Btn.Name = "InspectPart001Btn";
            InspectPart001Btn.Size = new Size(75, 23);
            InspectPart001Btn.TabIndex = 39;
            InspectPart001Btn.Text = "button2";
            InspectPart001Btn.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(13, 28, 66);
            ClientSize = new Size(1158, 758);
            Controls.Add(InspectPart001Btn);
            Controls.Add(button1);
            Controls.Add(LastInspectionBox);
            Controls.Add(lblSampleStatus);
            Controls.Add(lblPhysicalPartId);
            Controls.Add(lblCurrentView);
            Controls.Add(NewSampleBtn);
            Controls.Add(label2);
            Controls.Add(CameraPortCmb);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(label25);
            Controls.Add(label24);
            Controls.Add(comboBox2);
            Controls.Add(PartNumbercmb);
            Controls.Add(label23);
            Controls.Add(label14);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(dataGridView1);
            Controls.Add(StopBtn);
            Controls.Add(StartBtn);
            Controls.Add(CameraStatusLbl);
            Controls.Add(DisconnectBtn);
            Controls.Add(ManualCaptureBtn);
            Controls.Add(ConnectBtn);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(Frame);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Automated Visual Inspection";
            ((System.ComponentModel.ISupportInitialize)Frame).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)LastInspectionBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ManualCaptureBtn_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private PictureBox Frame;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Button ConnectBtn;
        private Button ManualCaptureBtn;
        private Button DisconnectBtn;
        private Label CameraStatusLbl;
        private Label label3;
        private Label InspectionVerdictLbl;
        private Label label7;
        private Label label6;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label13;
        private Label label12;
        private Button StartBtn;
        private Button StopBtn;
        private DataGridView dataGridView1;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label19;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label18;
        private Label label23;
        private ComboBox PartNumbercmb;
        private ComboBox comboBox2;
        private Label label24;
        private Label label25;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private ComboBox CameraPortCmb;
        private Label label2;
        private System.Windows.Forms.Timer PreviewTimer;
        private Button NewSampleBtn;
        private Label lblCurrentView;
        private Label lblPhysicalPartId;
        private Label lblSampleStatus;
        private PictureBox LastInspectionBox;
        private Button button1;
        private Label InspectionDetailLbl;
        private Button InspectPart001Btn;
    }
}
