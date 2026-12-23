namespace AutomatedVisualInspection.WinForms.Forms
{
    partial class RootForm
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
            menuStrip1 = new MenuStrip();
            MenuItem_Inspection = new ToolStripMenuItem();
            automaticInspectionToolStripMenuItem = new ToolStripMenuItem();
            manualInspectionToolStripMenuItem = new ToolStripMenuItem();
            trialInspectionToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripSeparator();
            inspectionHistoryToolStripMenuItem = new ToolStripMenuItem();
            MenuItem_Product = new ToolStripMenuItem();
            SubMenuItem_AddProduct = new ToolStripMenuItem();
            SubMenuItem_ProductSpecification = new ToolStripMenuItem();
            defectClassificationToolStripMenuItem = new ToolStripMenuItem();
            MenuItem_Datasets = new ToolStripMenuItem();
            SubMenuItem_AddDataset = new ToolStripMenuItem();
            SubMenuItem_TrainModel = new ToolStripMenuItem();
            SubMenuItem_Recipes = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripSeparator();
            importDatasetToolStripMenuItem = new ToolStripMenuItem();
            exportDatasetToolStripMenuItem = new ToolStripMenuItem();
            MenuItem_Analytics = new ToolStripMenuItem();
            overviewDashboardToolStripMenuItem = new ToolStripMenuItem();
            reportSeparator1 = new ToolStripSeparator();
            qualityAnalyticsToolStripMenuItem = new ToolStripMenuItem();
            defectAnalyticsToolStripMenuItem = new ToolStripMenuItem();
            yieldTrendsToolStripMenuItem = new ToolStripMenuItem();
            cycleTimeAnalyticsToolStripMenuItem = new ToolStripMenuItem();
            productionAnalyticsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            partComparisonToolStripMenuItem = new ToolStripMenuItem();
            MenuItems_Reports = new ToolStripMenuItem();
            failureReportToolStripMenuItem1 = new ToolStripMenuItem();
            inspectionReportToolStripMenuItem = new ToolStripMenuItem();
            dailyReportToolStripMenuItem = new ToolStripMenuItem();
            shiftReportToolStripMenuItem = new ToolStripMenuItem();
            lotTraceabilityToolStripMenuItem = new ToolStripMenuItem();
            qAVerificationToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            exportReportsToolStripMenuItem = new ToolStripMenuItem();
            MenuItem_Settings = new ToolStripMenuItem();
            cameraSetupToolStripMenuItem = new ToolStripMenuItem();
            cameraSettingsToolStripMenuItem = new ToolStripMenuItem();
            databaseConfigurationToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            userManagementToolStripMenuItem = new ToolStripMenuItem();
            rolesAndPermissionToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripSeparator();
            backupAndRestoreToolStripMenuItem = new ToolStripMenuItem();
            systemLogsToolStripMenuItem = new ToolStripMenuItem();
            MenuItem_Help = new ToolStripMenuItem();
            userManualToolStripMenuItem = new ToolStripMenuItem();
            troubleshootingToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripSeparator();
            systemInformationToolStripMenuItem = new ToolStripMenuItem();
            aboutAVIToolStripMenuItem = new ToolStripMenuItem();
            MenuItems_Close = new ToolStripMenuItem();
            RootPanel = new Panel();
            StatusStripView = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            toolStripStatusLabel4 = new ToolStripStatusLabel();
            toolStripStatusLabel5 = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            StatusStripView.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(248, 250, 252);
            menuStrip1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { MenuItem_Inspection, MenuItem_Product, MenuItem_Datasets, MenuItem_Analytics, MenuItems_Reports, MenuItem_Settings, MenuItem_Help, MenuItems_Close });
            menuStrip1.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 10, 0, 2);
            menuStrip1.Size = new Size(1047, 36);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // MenuItem_Inspection
            // 
            MenuItem_Inspection.DropDownItems.AddRange(new ToolStripItem[] { automaticInspectionToolStripMenuItem, manualInspectionToolStripMenuItem, trialInspectionToolStripMenuItem, toolStripMenuItem4, inspectionHistoryToolStripMenuItem });
            MenuItem_Inspection.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItem_Inspection.Image = Properties.Resources.magnifying;
            MenuItem_Inspection.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItem_Inspection.Name = "MenuItem_Inspection";
            MenuItem_Inspection.Size = new Size(99, 24);
            MenuItem_Inspection.Text = "Inspection";
            // 
            // automaticInspectionToolStripMenuItem
            // 
            automaticInspectionToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            automaticInspectionToolStripMenuItem.Image = Properties.Resources.automation__1_;
            automaticInspectionToolStripMenuItem.Name = "automaticInspectionToolStripMenuItem";
            automaticInspectionToolStripMenuItem.Size = new Size(201, 26);
            automaticInspectionToolStripMenuItem.Text = "Automatic Inspection";
            automaticInspectionToolStripMenuItem.Click += automaticInspectionToolStripMenuItem_Click;
            // 
            // manualInspectionToolStripMenuItem
            // 
            manualInspectionToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            manualInspectionToolStripMenuItem.Image = Properties.Resources.hand;
            manualInspectionToolStripMenuItem.Name = "manualInspectionToolStripMenuItem";
            manualInspectionToolStripMenuItem.Size = new Size(201, 26);
            manualInspectionToolStripMenuItem.Text = "Manual Inspection";
            // 
            // trialInspectionToolStripMenuItem
            // 
            trialInspectionToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            trialInspectionToolStripMenuItem.Image = Properties.Resources.trial_and_error;
            trialInspectionToolStripMenuItem.Name = "trialInspectionToolStripMenuItem";
            trialInspectionToolStripMenuItem.Size = new Size(201, 26);
            trialInspectionToolStripMenuItem.Text = "Trial Inspection";
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(198, 6);
            // 
            // inspectionHistoryToolStripMenuItem
            // 
            inspectionHistoryToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            inspectionHistoryToolStripMenuItem.Image = Properties.Resources.file;
            inspectionHistoryToolStripMenuItem.Name = "inspectionHistoryToolStripMenuItem";
            inspectionHistoryToolStripMenuItem.Size = new Size(201, 26);
            inspectionHistoryToolStripMenuItem.Text = "Inspection History";
            // 
            // MenuItem_Product
            // 
            MenuItem_Product.DropDownItems.AddRange(new ToolStripItem[] { SubMenuItem_AddProduct, SubMenuItem_ProductSpecification, defectClassificationToolStripMenuItem });
            MenuItem_Product.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItem_Product.Image = Properties.Resources.box;
            MenuItem_Product.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItem_Product.Name = "MenuItem_Product";
            MenuItem_Product.Size = new Size(91, 24);
            MenuItem_Product.Text = "Products";
            // 
            // SubMenuItem_AddProduct
            // 
            SubMenuItem_AddProduct.ForeColor = Color.FromArgb(31, 41, 55);
            SubMenuItem_AddProduct.Image = Properties.Resources.product_management;
            SubMenuItem_AddProduct.ImageAlign = ContentAlignment.MiddleLeft;
            SubMenuItem_AddProduct.Name = "SubMenuItem_AddProduct";
            SubMenuItem_AddProduct.Size = new Size(229, 26);
            SubMenuItem_AddProduct.Text = "Product Management";
            // 
            // SubMenuItem_ProductSpecification
            // 
            SubMenuItem_ProductSpecification.ForeColor = Color.FromArgb(31, 41, 55);
            SubMenuItem_ProductSpecification.Image = Properties.Resources.clipboard;
            SubMenuItem_ProductSpecification.ImageAlign = ContentAlignment.MiddleLeft;
            SubMenuItem_ProductSpecification.Name = "SubMenuItem_ProductSpecification";
            SubMenuItem_ProductSpecification.Size = new Size(229, 26);
            SubMenuItem_ProductSpecification.Text = "Part Number Registration";
            // 
            // defectClassificationToolStripMenuItem
            // 
            defectClassificationToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            defectClassificationToolStripMenuItem.Image = Properties.Resources.hierarchy;
            defectClassificationToolStripMenuItem.Name = "defectClassificationToolStripMenuItem";
            defectClassificationToolStripMenuItem.Size = new Size(229, 26);
            defectClassificationToolStripMenuItem.Text = "Defect Classification";
            // 
            // MenuItem_Datasets
            // 
            MenuItem_Datasets.DropDownItems.AddRange(new ToolStripItem[] { SubMenuItem_AddDataset, SubMenuItem_TrainModel, SubMenuItem_Recipes, toolStripMenuItem5, importDatasetToolStripMenuItem, exportDatasetToolStripMenuItem });
            MenuItem_Datasets.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItem_Datasets.Image = Properties.Resources.database;
            MenuItem_Datasets.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItem_Datasets.Name = "MenuItem_Datasets";
            MenuItem_Datasets.Size = new Size(90, 24);
            MenuItem_Datasets.Text = "Datasets";
            // 
            // SubMenuItem_AddDataset
            // 
            SubMenuItem_AddDataset.ForeColor = Color.FromArgb(31, 41, 55);
            SubMenuItem_AddDataset.Image = Properties.Resources.binary_code;
            SubMenuItem_AddDataset.Name = "SubMenuItem_AddDataset";
            SubMenuItem_AddDataset.Size = new Size(205, 26);
            SubMenuItem_AddDataset.Text = "Dataset Management";
            // 
            // SubMenuItem_TrainModel
            // 
            SubMenuItem_TrainModel.ForeColor = Color.FromArgb(31, 41, 55);
            SubMenuItem_TrainModel.Image = Properties.Resources.cognition;
            SubMenuItem_TrainModel.Name = "SubMenuItem_TrainModel";
            SubMenuItem_TrainModel.Size = new Size(205, 26);
            SubMenuItem_TrainModel.Text = "Train Model";
            // 
            // SubMenuItem_Recipes
            // 
            SubMenuItem_Recipes.ForeColor = Color.FromArgb(31, 41, 55);
            SubMenuItem_Recipes.Image = Properties.Resources.recipe_book;
            SubMenuItem_Recipes.Name = "SubMenuItem_Recipes";
            SubMenuItem_Recipes.Size = new Size(205, 26);
            SubMenuItem_Recipes.Text = "Recipes";
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(202, 6);
            // 
            // importDatasetToolStripMenuItem
            // 
            importDatasetToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            importDatasetToolStripMenuItem.Image = Properties.Resources.download;
            importDatasetToolStripMenuItem.Name = "importDatasetToolStripMenuItem";
            importDatasetToolStripMenuItem.Size = new Size(205, 26);
            importDatasetToolStripMenuItem.Text = "Import Dataset";
            // 
            // exportDatasetToolStripMenuItem
            // 
            exportDatasetToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            exportDatasetToolStripMenuItem.Image = Properties.Resources.folder;
            exportDatasetToolStripMenuItem.Name = "exportDatasetToolStripMenuItem";
            exportDatasetToolStripMenuItem.Size = new Size(205, 26);
            exportDatasetToolStripMenuItem.Text = "Export Dataset";
            // 
            // MenuItem_Analytics
            // 
            MenuItem_Analytics.DropDownItems.AddRange(new ToolStripItem[] { overviewDashboardToolStripMenuItem, reportSeparator1, qualityAnalyticsToolStripMenuItem, defectAnalyticsToolStripMenuItem, yieldTrendsToolStripMenuItem, cycleTimeAnalyticsToolStripMenuItem, productionAnalyticsToolStripMenuItem, toolStripMenuItem1, partComparisonToolStripMenuItem });
            MenuItem_Analytics.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItem_Analytics.Image = Properties.Resources.analysis;
            MenuItem_Analytics.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItem_Analytics.Name = "MenuItem_Analytics";
            MenuItem_Analytics.Size = new Size(90, 24);
            MenuItem_Analytics.Text = "Analytics";
            // 
            // overviewDashboardToolStripMenuItem
            // 
            overviewDashboardToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            overviewDashboardToolStripMenuItem.Image = Properties.Resources.analysis1;
            overviewDashboardToolStripMenuItem.Name = "overviewDashboardToolStripMenuItem";
            overviewDashboardToolStripMenuItem.Size = new Size(202, 26);
            overviewDashboardToolStripMenuItem.Text = "Overview Dashboard";
            // 
            // reportSeparator1
            // 
            reportSeparator1.Name = "reportSeparator1";
            reportSeparator1.Size = new Size(199, 6);
            // 
            // qualityAnalyticsToolStripMenuItem
            // 
            qualityAnalyticsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            qualityAnalyticsToolStripMenuItem.Image = Properties.Resources.analytic2;
            qualityAnalyticsToolStripMenuItem.Name = "qualityAnalyticsToolStripMenuItem";
            qualityAnalyticsToolStripMenuItem.Size = new Size(202, 26);
            qualityAnalyticsToolStripMenuItem.Text = "Quality Analytics";
            // 
            // defectAnalyticsToolStripMenuItem
            // 
            defectAnalyticsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            defectAnalyticsToolStripMenuItem.Image = Properties.Resources.defect;
            defectAnalyticsToolStripMenuItem.Name = "defectAnalyticsToolStripMenuItem";
            defectAnalyticsToolStripMenuItem.Size = new Size(202, 26);
            defectAnalyticsToolStripMenuItem.Text = "Defect Analytics";
            // 
            // yieldTrendsToolStripMenuItem
            // 
            yieldTrendsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            yieldTrendsToolStripMenuItem.Image = Properties.Resources.prediction;
            yieldTrendsToolStripMenuItem.Name = "yieldTrendsToolStripMenuItem";
            yieldTrendsToolStripMenuItem.Size = new Size(202, 26);
            yieldTrendsToolStripMenuItem.Text = "Yield Trends";
            // 
            // cycleTimeAnalyticsToolStripMenuItem
            // 
            cycleTimeAnalyticsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            cycleTimeAnalyticsToolStripMenuItem.Image = Properties.Resources.exchange;
            cycleTimeAnalyticsToolStripMenuItem.Name = "cycleTimeAnalyticsToolStripMenuItem";
            cycleTimeAnalyticsToolStripMenuItem.Size = new Size(202, 26);
            cycleTimeAnalyticsToolStripMenuItem.Text = "Cycle Time Analytics";
            // 
            // productionAnalyticsToolStripMenuItem
            // 
            productionAnalyticsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            productionAnalyticsToolStripMenuItem.Image = Properties.Resources.production;
            productionAnalyticsToolStripMenuItem.Name = "productionAnalyticsToolStripMenuItem";
            productionAnalyticsToolStripMenuItem.Size = new Size(202, 26);
            productionAnalyticsToolStripMenuItem.Text = "Production Analytics";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(199, 6);
            // 
            // partComparisonToolStripMenuItem
            // 
            partComparisonToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            partComparisonToolStripMenuItem.Image = Properties.Resources.comparison;
            partComparisonToolStripMenuItem.Name = "partComparisonToolStripMenuItem";
            partComparisonToolStripMenuItem.Size = new Size(202, 26);
            partComparisonToolStripMenuItem.Text = "Part Comparison";
            // 
            // MenuItems_Reports
            // 
            MenuItems_Reports.DropDownItems.AddRange(new ToolStripItem[] { failureReportToolStripMenuItem1, inspectionReportToolStripMenuItem, dailyReportToolStripMenuItem, shiftReportToolStripMenuItem, lotTraceabilityToolStripMenuItem, qAVerificationToolStripMenuItem, toolStripMenuItem3, exportReportsToolStripMenuItem });
            MenuItems_Reports.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItems_Reports.Image = Properties.Resources.seo_report;
            MenuItems_Reports.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItems_Reports.Name = "MenuItems_Reports";
            MenuItems_Reports.Size = new Size(86, 24);
            MenuItems_Reports.Text = "Reports";
            // 
            // failureReportToolStripMenuItem1
            // 
            failureReportToolStripMenuItem1.ForeColor = Color.FromArgb(31, 41, 55);
            failureReportToolStripMenuItem1.Name = "failureReportToolStripMenuItem1";
            failureReportToolStripMenuItem1.Size = new Size(179, 22);
            failureReportToolStripMenuItem1.Text = "Failure Report";
            // 
            // inspectionReportToolStripMenuItem
            // 
            inspectionReportToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            inspectionReportToolStripMenuItem.Name = "inspectionReportToolStripMenuItem";
            inspectionReportToolStripMenuItem.Size = new Size(179, 22);
            inspectionReportToolStripMenuItem.Text = "Inspection Report";
            // 
            // dailyReportToolStripMenuItem
            // 
            dailyReportToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            dailyReportToolStripMenuItem.Name = "dailyReportToolStripMenuItem";
            dailyReportToolStripMenuItem.Size = new Size(179, 22);
            dailyReportToolStripMenuItem.Text = "Daily Report";
            // 
            // shiftReportToolStripMenuItem
            // 
            shiftReportToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            shiftReportToolStripMenuItem.Name = "shiftReportToolStripMenuItem";
            shiftReportToolStripMenuItem.Size = new Size(179, 22);
            shiftReportToolStripMenuItem.Text = "Shift Report";
            // 
            // lotTraceabilityToolStripMenuItem
            // 
            lotTraceabilityToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            lotTraceabilityToolStripMenuItem.Name = "lotTraceabilityToolStripMenuItem";
            lotTraceabilityToolStripMenuItem.Size = new Size(179, 22);
            lotTraceabilityToolStripMenuItem.Text = "Lot Traceability";
            // 
            // qAVerificationToolStripMenuItem
            // 
            qAVerificationToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            qAVerificationToolStripMenuItem.Name = "qAVerificationToolStripMenuItem";
            qAVerificationToolStripMenuItem.Size = new Size(179, 22);
            qAVerificationToolStripMenuItem.Text = "QA Verification";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(176, 6);
            // 
            // exportReportsToolStripMenuItem
            // 
            exportReportsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            exportReportsToolStripMenuItem.Name = "exportReportsToolStripMenuItem";
            exportReportsToolStripMenuItem.Size = new Size(179, 22);
            exportReportsToolStripMenuItem.Text = "Export Reports";
            // 
            // MenuItem_Settings
            // 
            MenuItem_Settings.DropDownItems.AddRange(new ToolStripItem[] { cameraSetupToolStripMenuItem, cameraSettingsToolStripMenuItem, databaseConfigurationToolStripMenuItem, toolStripMenuItem2, userManagementToolStripMenuItem, rolesAndPermissionToolStripMenuItem, toolStripMenuItem6, backupAndRestoreToolStripMenuItem, systemLogsToolStripMenuItem });
            MenuItem_Settings.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItem_Settings.Image = Properties.Resources.settings;
            MenuItem_Settings.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItem_Settings.Name = "MenuItem_Settings";
            MenuItem_Settings.Size = new Size(86, 24);
            MenuItem_Settings.Text = "Settings";
            // 
            // cameraSetupToolStripMenuItem
            // 
            cameraSetupToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            cameraSetupToolStripMenuItem.Name = "cameraSetupToolStripMenuItem";
            cameraSetupToolStripMenuItem.Size = new Size(214, 22);
            cameraSetupToolStripMenuItem.Text = "General Settings";
            // 
            // cameraSettingsToolStripMenuItem
            // 
            cameraSettingsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            cameraSettingsToolStripMenuItem.Name = "cameraSettingsToolStripMenuItem";
            cameraSettingsToolStripMenuItem.Size = new Size(214, 22);
            cameraSettingsToolStripMenuItem.Text = "Camera Configuration";
            // 
            // databaseConfigurationToolStripMenuItem
            // 
            databaseConfigurationToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            databaseConfigurationToolStripMenuItem.Name = "databaseConfigurationToolStripMenuItem";
            databaseConfigurationToolStripMenuItem.Size = new Size(214, 22);
            databaseConfigurationToolStripMenuItem.Text = "Database Configuration";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(211, 6);
            // 
            // userManagementToolStripMenuItem
            // 
            userManagementToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            userManagementToolStripMenuItem.Name = "userManagementToolStripMenuItem";
            userManagementToolStripMenuItem.Size = new Size(214, 22);
            userManagementToolStripMenuItem.Text = "User Management";
            // 
            // rolesAndPermissionToolStripMenuItem
            // 
            rolesAndPermissionToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            rolesAndPermissionToolStripMenuItem.Name = "rolesAndPermissionToolStripMenuItem";
            rolesAndPermissionToolStripMenuItem.Size = new Size(214, 22);
            rolesAndPermissionToolStripMenuItem.Text = "Roles and Permission";
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(211, 6);
            // 
            // backupAndRestoreToolStripMenuItem
            // 
            backupAndRestoreToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            backupAndRestoreToolStripMenuItem.Name = "backupAndRestoreToolStripMenuItem";
            backupAndRestoreToolStripMenuItem.Size = new Size(214, 22);
            backupAndRestoreToolStripMenuItem.Text = "Backup and Restore";
            // 
            // systemLogsToolStripMenuItem
            // 
            systemLogsToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            systemLogsToolStripMenuItem.Name = "systemLogsToolStripMenuItem";
            systemLogsToolStripMenuItem.Size = new Size(214, 22);
            systemLogsToolStripMenuItem.Text = "System Logs";
            // 
            // MenuItem_Help
            // 
            MenuItem_Help.DropDownItems.AddRange(new ToolStripItem[] { userManualToolStripMenuItem, troubleshootingToolStripMenuItem, toolStripMenuItem7, systemInformationToolStripMenuItem, aboutAVIToolStripMenuItem });
            MenuItem_Help.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItem_Help.Image = Properties.Resources.question;
            MenuItem_Help.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItem_Help.Name = "MenuItem_Help";
            MenuItem_Help.Size = new Size(67, 24);
            MenuItem_Help.Text = "Help";
            // 
            // userManualToolStripMenuItem
            // 
            userManualToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            userManualToolStripMenuItem.Name = "userManualToolStripMenuItem";
            userManualToolStripMenuItem.Size = new Size(188, 22);
            userManualToolStripMenuItem.Text = "User Manual";
            // 
            // troubleshootingToolStripMenuItem
            // 
            troubleshootingToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            troubleshootingToolStripMenuItem.Name = "troubleshootingToolStripMenuItem";
            troubleshootingToolStripMenuItem.Size = new Size(188, 22);
            troubleshootingToolStripMenuItem.Text = "Troubleshooting";
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(185, 6);
            // 
            // systemInformationToolStripMenuItem
            // 
            systemInformationToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            systemInformationToolStripMenuItem.Name = "systemInformationToolStripMenuItem";
            systemInformationToolStripMenuItem.Size = new Size(188, 22);
            systemInformationToolStripMenuItem.Text = "System Information";
            // 
            // aboutAVIToolStripMenuItem
            // 
            aboutAVIToolStripMenuItem.ForeColor = Color.FromArgb(31, 41, 55);
            aboutAVIToolStripMenuItem.Name = "aboutAVIToolStripMenuItem";
            aboutAVIToolStripMenuItem.Size = new Size(188, 22);
            aboutAVIToolStripMenuItem.Text = "About AVI";
            // 
            // MenuItems_Close
            // 
            MenuItems_Close.Alignment = ToolStripItemAlignment.Right;
            MenuItems_Close.ForeColor = Color.FromArgb(31, 41, 55);
            MenuItems_Close.Image = Properties.Resources.close;
            MenuItems_Close.ImageAlign = ContentAlignment.MiddleLeft;
            MenuItems_Close.Name = "MenuItems_Close";
            MenuItems_Close.Size = new Size(60, 24);
            MenuItems_Close.Text = "Exit";
            MenuItems_Close.Click += MenuItems_Close_Click;
            // 
            // RootPanel
            // 
            RootPanel.BackColor = Color.White;
            RootPanel.Dock = DockStyle.Fill;
            RootPanel.Location = new Point(0, 36);
            RootPanel.Name = "RootPanel";
            RootPanel.Size = new Size(1047, 588);
            RootPanel.TabIndex = 1;
            RootPanel.MouseDown += RootPanel_MouseDown;
            // 
            // StatusStripView
            // 
            StatusStripView.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3, toolStripStatusLabel4, toolStripStatusLabel5 });
            StatusStripView.Location = new Point(0, 624);
            StatusStripView.Name = "StatusStripView";
            StatusStripView.Size = new Size(1047, 22);
            StatusStripView.TabIndex = 2;
            StatusStripView.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.ForeColor = Color.Red;
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(136, 17);
            toolStripStatusLabel1.Text = "● Camera Disconnected ";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(0, 17);
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.ForeColor = Color.Red;
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(104, 17);
            toolStripStatusLabel3.Text = "● Database Offline";
            // 
            // toolStripStatusLabel4
            // 
            toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            toolStripStatusLabel4.Size = new Size(755, 17);
            toolStripStatusLabel4.Spring = true;
            // 
            // toolStripStatusLabel5
            // 
            toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            toolStripStatusLabel5.Size = new Size(37, 17);
            toolStripStatusLabel5.Text = "v1.0.0";
            // 
            // RootForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1047, 646);
            Controls.Add(RootPanel);
            Controls.Add(StatusStripView);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = menuStrip1;
            Name = "RootForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProductForm";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            StatusStripView.ResumeLayout(false);
            StatusStripView.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem MenuItem_Inspection;
        private ToolStripMenuItem MenuItem_Product;
        private ToolStripMenuItem MenuItem_Datasets;
        private ToolStripMenuItem MenuItem_Analytics;
        private ToolStripMenuItem MenuItems_Reports;
        private ToolStripMenuItem MenuItem_Settings;
        private ToolStripMenuItem cameraSetupToolStripMenuItem;
        private ToolStripMenuItem MenuItems_Close;
        private ToolStripMenuItem MenuItem_Help;
        private ToolStripMenuItem SubMenuItem_AddProduct;
        private ToolStripMenuItem SubMenuItem_ProductSpecification;
        private ToolStripMenuItem SubMenuItem_AddDataset;
        private ToolStripMenuItem SubMenuItem_TrainModel;
        private ToolStripMenuItem SubMenuItem_Recipes;
        private ToolStripMenuItem overviewDashboardToolStripMenuItem;
        private ToolStripSeparator reportSeparator1;
        private ToolStripMenuItem qualityAnalyticsToolStripMenuItem;
        private ToolStripMenuItem defectAnalyticsToolStripMenuItem;
        private ToolStripMenuItem yieldTrendsToolStripMenuItem;
        private ToolStripMenuItem cycleTimeAnalyticsToolStripMenuItem;
        private ToolStripMenuItem productionAnalyticsToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem partComparisonToolStripMenuItem;
        private ToolStripMenuItem failureReportToolStripMenuItem1;
        private ToolStripMenuItem inspectionReportToolStripMenuItem;
        private ToolStripMenuItem dailyReportToolStripMenuItem;
        private ToolStripMenuItem shiftReportToolStripMenuItem;
        private ToolStripMenuItem lotTraceabilityToolStripMenuItem;
        private ToolStripMenuItem qAVerificationToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripMenuItem exportReportsToolStripMenuItem;
        private ToolStripMenuItem automaticInspectionToolStripMenuItem;
        private ToolStripMenuItem manualInspectionToolStripMenuItem;
        private ToolStripMenuItem trialInspectionToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem4;
        private ToolStripMenuItem inspectionHistoryToolStripMenuItem;
        private ToolStripMenuItem defectClassificationToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem5;
        private ToolStripMenuItem importDatasetToolStripMenuItem;
        private ToolStripMenuItem exportDatasetToolStripMenuItem;
        private ToolStripMenuItem cameraSettingsToolStripMenuItem;
        private ToolStripMenuItem databaseConfigurationToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem userManagementToolStripMenuItem;
        private ToolStripMenuItem rolesAndPermissionToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem6;
        private ToolStripMenuItem backupAndRestoreToolStripMenuItem;
        private ToolStripMenuItem systemLogsToolStripMenuItem;
        private ToolStripMenuItem userManualToolStripMenuItem;
        private ToolStripMenuItem troubleshootingToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem7;
        private ToolStripMenuItem systemInformationToolStripMenuItem;
        private ToolStripMenuItem aboutAVIToolStripMenuItem;
        private Panel RootPanel;
        private StatusStrip StatusStripView;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private ToolStripStatusLabel toolStripStatusLabel4;
        private ToolStripStatusLabel toolStripStatusLabel5;
    }
}