using AutomatedVisualInspection.WinForms.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AutomatedVisualInspection.WinForms.Forms
{
    public partial class RootForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        const int WM_NCLBUTTONDOWN = 0xA1;
        const int HTCAPTION = 0x2;


        public RootForm()
        {
            InitializeComponent();
        }

        private void DisplayForm(Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            RootPanel.Controls.Clear();
            RootPanel.Controls.Add(form);
            form.Show();
        }

        private void DisplayUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            RootPanel.Controls.Clear();
            RootPanel.Controls.Add(userControl);
            userControl.Show();
        }

        private void automaticInspectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AutomaticInspection automaticInspection = new AutomaticInspection();
            DisplayUserControl(automaticInspection);
        }



        private void MenuItems_Close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void RootPanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
    }
}
