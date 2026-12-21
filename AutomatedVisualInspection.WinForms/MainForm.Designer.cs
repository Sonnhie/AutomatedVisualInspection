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
            panel1 = new Panel();
            InspectionDetailLbl = new Label();
            InspectionVerdictLbl = new Label();
            label3 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            label5 = new Label();
            label11 = new Label();
            label10 = new Label();
            Lbl_CycleTime = new Label();
            label8 = new Label();
            Lbl_DefectName = new Label();
            label6 = new Label();
            ConnectBtn = new Button();
            DisconnectBtn = new Button();
            CameraStatusLbl = new Label();
            dvgInspectionResult = new DataGridView();
            panel4 = new Panel();
            Lbl_TotalInspected = new Label();
            label15 = new Label();
            panel5 = new Panel();
            Lbl_Good = new Label();
            label16 = new Label();
            panel6 = new Panel();
            Lbl_NG = new Label();
            label17 = new Label();
            panel7 = new Panel();
            Lbl_Yield = new Label();
            label18 = new Label();
            label14 = new Label();
            PartNumbercmb = new ComboBox();
            label24 = new Label();
            button6 = new Button();
            button7 = new Button();
            BtnRecipeSetup = new Button();
            button9 = new Button();
            button10 = new Button();
            BtnTrainModel = new Button();
            PreviewTimer = new System.Windows.Forms.Timer(components);
            lblCurrentView = new Label();
            lblPhysicalPartId = new Label();
            lblSampleStatus = new Label();
            LastInspectionBox = new PictureBox();
            InspectBtn = new Button();
            button1 = new Button();
            DatasetCaptureBtn = new Button();
            panel3 = new Panel();
            label1 = new Label();
            label4 = new Label();
            Btn_Reset = new Button();
            ((System.ComponentModel.ISupportInitialize)Frame).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgInspectionResult).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LastInspectionBox).BeginInit();
            panel3.SuspendLayout();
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
            InspectionDetailLbl.Location = new Point(10, 94);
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
            InspectionVerdictLbl.Location = new Point(24, 45);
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
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(Lbl_CycleTime);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(Lbl_DefectName);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(875, 248);
            panel2.Name = "panel2";
            panel2.Size = new Size(271, 324);
            panel2.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Lime;
            label2.Location = new Point(6, 150);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 7;
            label2.Text = "---";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(6, 124);
            label5.Name = "label5";
            label5.Size = new Size(139, 17);
            label5.TabIndex = 6;
            label5.Text = "Inspection Cycle Time";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label11.ForeColor = Color.White;
            label11.Location = new Point(54, 198);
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
            label10.Location = new Point(5, 198);
            label10.Name = "label10";
            label10.Size = new Size(53, 17);
            label10.TabIndex = 4;
            label10.Text = "Target: ";
            // 
            // Lbl_CycleTime
            // 
            Lbl_CycleTime.AutoSize = true;
            Lbl_CycleTime.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_CycleTime.ForeColor = Color.Lime;
            Lbl_CycleTime.Location = new Point(6, 92);
            Lbl_CycleTime.Name = "Lbl_CycleTime";
            Lbl_CycleTime.Size = new Size(27, 20);
            Lbl_CycleTime.TabIndex = 3;
            Lbl_CycleTime.Text = "---";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(8, 69);
            label8.Name = "label8";
            label8.Size = new Size(127, 17);
            label8.TabIndex = 2;
            label8.Text = "Machine Cycle Time";
            // 
            // Lbl_DefectName
            // 
            Lbl_DefectName.AutoSize = true;
            Lbl_DefectName.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_DefectName.ForeColor = Color.White;
            Lbl_DefectName.Location = new Point(4, 25);
            Lbl_DefectName.Name = "Lbl_DefectName";
            Lbl_DefectName.Size = new Size(36, 25);
            Lbl_DefectName.TabIndex = 1;
            Lbl_DefectName.Text = "---";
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
            // ConnectBtn
            // 
            ConnectBtn.BackColor = Color.FromArgb(0, 192, 0);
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
            // DisconnectBtn
            // 
            DisconnectBtn.BackColor = Color.Red;
            DisconnectBtn.FlatAppearance.BorderSize = 0;
            DisconnectBtn.FlatStyle = FlatStyle.Flat;
            DisconnectBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            DisconnectBtn.ForeColor = Color.White;
            DisconnectBtn.Location = new Point(131, 708);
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
            // dvgInspectionResult
            // 
            dvgInspectionResult.BackgroundColor = Color.FromArgb(34, 57, 111);
            dvgInspectionResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgInspectionResult.Location = new Point(12, 599);
            dvgInspectionResult.Name = "dvgInspectionResult";
            dvgInspectionResult.RowHeadersWidth = 51;
            dvgInspectionResult.Size = new Size(1134, 102);
            dvgInspectionResult.TabIndex = 12;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(34, 57, 111);
            panel4.Controls.Add(Lbl_TotalInspected);
            panel4.Controls.Add(label15);
            panel4.Location = new Point(12, 483);
            panel4.Name = "panel4";
            panel4.Size = new Size(154, 89);
            panel4.TabIndex = 13;
            // 
            // Lbl_TotalInspected
            // 
            Lbl_TotalInspected.AutoSize = true;
            Lbl_TotalInspected.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_TotalInspected.ForeColor = Color.White;
            Lbl_TotalInspected.Location = new Point(7, 52);
            Lbl_TotalInspected.Name = "Lbl_TotalInspected";
            Lbl_TotalInspected.Size = new Size(36, 25);
            Lbl_TotalInspected.TabIndex = 2;
            Lbl_TotalInspected.Text = "---";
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
            panel5.Controls.Add(Lbl_Good);
            panel5.Controls.Add(label16);
            panel5.Location = new Point(172, 483);
            panel5.Name = "panel5";
            panel5.Size = new Size(154, 89);
            panel5.TabIndex = 14;
            // 
            // Lbl_Good
            // 
            Lbl_Good.AutoSize = true;
            Lbl_Good.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Good.ForeColor = Color.Lime;
            Lbl_Good.Location = new Point(6, 52);
            Lbl_Good.Name = "Lbl_Good";
            Lbl_Good.Size = new Size(36, 25);
            Lbl_Good.TabIndex = 3;
            Lbl_Good.Text = "---";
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
            panel6.Controls.Add(Lbl_NG);
            panel6.Controls.Add(label17);
            panel6.Location = new Point(333, 483);
            panel6.Name = "panel6";
            panel6.Size = new Size(179, 89);
            panel6.TabIndex = 15;
            // 
            // Lbl_NG
            // 
            Lbl_NG.AutoSize = true;
            Lbl_NG.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_NG.ForeColor = Color.IndianRed;
            Lbl_NG.Location = new Point(6, 52);
            Lbl_NG.Name = "Lbl_NG";
            Lbl_NG.Size = new Size(36, 25);
            Lbl_NG.TabIndex = 3;
            Lbl_NG.Text = "---";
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
            panel7.Controls.Add(Lbl_Yield);
            panel7.Controls.Add(label18);
            panel7.Location = new Point(518, 483);
            panel7.Name = "panel7";
            panel7.Size = new Size(172, 89);
            panel7.TabIndex = 16;
            // 
            // Lbl_Yield
            // 
            Lbl_Yield.AutoSize = true;
            Lbl_Yield.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Yield.ForeColor = Color.DeepSkyBlue;
            Lbl_Yield.Location = new Point(9, 52);
            Lbl_Yield.Name = "Lbl_Yield";
            Lbl_Yield.Size = new Size(36, 25);
            Lbl_Yield.TabIndex = 4;
            Lbl_Yield.Text = "---";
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
            // PartNumbercmb
            // 
            PartNumbercmb.BackColor = Color.FromArgb(34, 57, 111);
            PartNumbercmb.DropDownStyle = ComboBoxStyle.DropDownList;
            PartNumbercmb.FlatStyle = FlatStyle.Flat;
            PartNumbercmb.ForeColor = Color.White;
            PartNumbercmb.FormattingEnabled = true;
            PartNumbercmb.Location = new Point(12, 85);
            PartNumbercmb.Name = "PartNumbercmb";
            PartNumbercmb.Size = new Size(347, 23);
            PartNumbercmb.TabIndex = 19;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            label24.ForeColor = Color.White;
            label24.Location = new Point(12, 65);
            label24.Name = "label24";
            label24.Size = new Size(126, 17);
            label24.TabIndex = 21;
            label24.Text = "Select Part Number";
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
            // BtnRecipeSetup
            // 
            BtnRecipeSetup.AutoSize = true;
            BtnRecipeSetup.BackColor = Color.FromArgb(34, 57, 111);
            BtnRecipeSetup.FlatAppearance.BorderSize = 0;
            BtnRecipeSetup.FlatStyle = FlatStyle.Popup;
            BtnRecipeSetup.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            BtnRecipeSetup.ForeColor = Color.White;
            BtnRecipeSetup.Location = new Point(199, 23);
            BtnRecipeSetup.Name = "BtnRecipeSetup";
            BtnRecipeSetup.Size = new Size(91, 25);
            BtnRecipeSetup.TabIndex = 25;
            BtnRecipeSetup.Text = "Recipes Setup";
            BtnRecipeSetup.UseVisualStyleBackColor = false;
            // 
            // button9
            // 
            button9.AutoSize = true;
            button9.BackColor = Color.FromArgb(34, 57, 111);
            button9.FlatAppearance.BorderSize = 0;
            button9.FlatStyle = FlatStyle.Popup;
            button9.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button9.ForeColor = Color.White;
            button9.Location = new Point(296, 23);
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
            button10.Location = new Point(386, 23);
            button10.Name = "button10";
            button10.Size = new Size(84, 25);
            button10.TabIndex = 27;
            button10.Text = "Analytics";
            button10.UseVisualStyleBackColor = false;
            // 
            // BtnTrainModel
            // 
            BtnTrainModel.AutoSize = true;
            BtnTrainModel.BackColor = Color.FromArgb(34, 57, 111);
            BtnTrainModel.FlatAppearance.BorderSize = 0;
            BtnTrainModel.FlatStyle = FlatStyle.Popup;
            BtnTrainModel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            BtnTrainModel.ForeColor = Color.White;
            BtnTrainModel.Location = new Point(475, 23);
            BtnTrainModel.Name = "BtnTrainModel";
            BtnTrainModel.Size = new Size(84, 25);
            BtnTrainModel.TabIndex = 28;
            BtnTrainModel.Text = "Train Model";
            BtnTrainModel.UseVisualStyleBackColor = false;
            BtnTrainModel.Click += BtnTrainModel_Click;
            // 
            // PreviewTimer
            // 
            PreviewTimer.Interval = 33;
            PreviewTimer.Tick += PreviewTimer_Tick;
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
            // InspectBtn
            // 
            InspectBtn.BackColor = Color.FromArgb(0, 192, 192);
            InspectBtn.FlatAppearance.BorderSize = 0;
            InspectBtn.FlatStyle = FlatStyle.Flat;
            InspectBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            InspectBtn.ForeColor = Color.White;
            InspectBtn.Location = new Point(277, 707);
            InspectBtn.Name = "InspectBtn";
            InspectBtn.Size = new Size(82, 35);
            InspectBtn.TabIndex = 38;
            InspectBtn.Text = "Inspect";
            InspectBtn.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.BackColor = Color.FromArgb(34, 57, 111);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(696, 23);
            button1.Name = "button1";
            button1.Size = new Size(84, 25);
            button1.TabIndex = 40;
            button1.Text = "Settings";
            button1.UseVisualStyleBackColor = false;
            // 
            // DatasetCaptureBtn
            // 
            DatasetCaptureBtn.BackColor = Color.FromArgb(34, 57, 111);
            DatasetCaptureBtn.FlatAppearance.BorderSize = 0;
            DatasetCaptureBtn.FlatStyle = FlatStyle.Popup;
            DatasetCaptureBtn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            DatasetCaptureBtn.ForeColor = Color.White;
            DatasetCaptureBtn.Location = new Point(565, 23);
            DatasetCaptureBtn.Name = "DatasetCaptureBtn";
            DatasetCaptureBtn.Size = new Size(125, 25);
            DatasetCaptureBtn.TabIndex = 41;
            DatasetCaptureBtn.Text = "Dataset Capture";
            DatasetCaptureBtn.UseVisualStyleBackColor = false;
            DatasetCaptureBtn.Click += DatasetCaptureBtn_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(34, 57, 111);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(696, 483);
            panel3.Name = "panel3";
            panel3.Size = new Size(172, 89);
            panel3.TabIndex = 42;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DeepSkyBlue;
            label1.Location = new Point(9, 52);
            label1.Name = "label1";
            label1.Size = new Size(36, 25);
            label1.TabIndex = 4;
            label1.Text = "---";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(7, 6);
            label4.Name = "label4";
            label4.Size = new Size(93, 17);
            label4.TabIndex = 3;
            label4.Text = "Detection Rate";
            // 
            // Btn_Reset
            // 
            Btn_Reset.BackColor = Color.FromArgb(0, 192, 192);
            Btn_Reset.FlatAppearance.BorderSize = 0;
            Btn_Reset.FlatStyle = FlatStyle.Flat;
            Btn_Reset.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            Btn_Reset.ForeColor = Color.White;
            Btn_Reset.Location = new Point(365, 707);
            Btn_Reset.Name = "Btn_Reset";
            Btn_Reset.Size = new Size(82, 35);
            Btn_Reset.TabIndex = 43;
            Btn_Reset.Text = "Reset";
            Btn_Reset.UseVisualStyleBackColor = false;
            Btn_Reset.Click += Btn_Reset_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(13, 28, 66);
            ClientSize = new Size(1158, 758);
            Controls.Add(Btn_Reset);
            Controls.Add(panel3);
            Controls.Add(DatasetCaptureBtn);
            Controls.Add(button1);
            Controls.Add(InspectBtn);
            Controls.Add(LastInspectionBox);
            Controls.Add(lblSampleStatus);
            Controls.Add(lblPhysicalPartId);
            Controls.Add(lblCurrentView);
            Controls.Add(BtnTrainModel);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(BtnRecipeSetup);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(label24);
            Controls.Add(PartNumbercmb);
            Controls.Add(label14);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(dvgInspectionResult);
            Controls.Add(CameraStatusLbl);
            Controls.Add(DisconnectBtn);
            Controls.Add(ConnectBtn);
            Controls.Add(panel2);
            Controls.Add(panel1);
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
            ((System.ComponentModel.ISupportInitialize)dvgInspectionResult).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)LastInspectionBox).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ManualCaptureBtn_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private PictureBox Frame;
        private Panel panel1;
        private Panel panel2;
        private Button ConnectBtn;
        private Button DisconnectBtn;
        private Label CameraStatusLbl;
        private Label label3;
        private Label InspectionVerdictLbl;
        private Label Lbl_DefectName;
        private Label label6;
        private Label label11;
        private Label label10;
        private Label Lbl_CycleTime;
        private Label label8;
        private DataGridView dvgInspectionResult;
        private Panel panel4;
        private Panel panel5;
        private Panel panel6;
        private Panel panel7;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label Lbl_TotalInspected;
        private Label Lbl_Good;
        private Label Lbl_NG;
        private Label Lbl_Yield;
        private Label label18;
        private ComboBox PartNumbercmb;
        private Label label24;
        private Button button6;
        private Button button7;
        private Button BtnRecipeSetup;
        private Button button9;
        private Button button10;
        private Button BtnTrainModel;
        private System.Windows.Forms.Timer PreviewTimer;
        private Label lblCurrentView;
        private Label lblPhysicalPartId;
        private Label lblSampleStatus;
        private PictureBox LastInspectionBox;
        private Button InspectBtn;
        private Label InspectionDetailLbl;
        private Button button1;
        private Button DatasetCaptureBtn;
        private Panel panel3;
        private Label label1;
        private Label label4;
        private Button Btn_Reset;
        private Label label2;
        private Label label5;
    }
}
