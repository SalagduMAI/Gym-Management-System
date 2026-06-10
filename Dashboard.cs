using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace GYM_MS_powerGYM
{
    public partial class Dashboard : Form
    {
        UserControls.Members members = new UserControls.Members();
        UserControls.Coaches coaches = new UserControls.Coaches();
        UserControls.Classes classes = new UserControls.Classes();
        UserControls.Billing billing = new UserControls.Billing();

        public Dashboard()
        {
            InitializeComponent();
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you wanted to Exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label13.Text = "Members...";
            UserControls.Members members = new UserControls.Members();
            panelDash.Controls.Clear();
            panelDash.Controls.Add(members);
            members.Dock = DockStyle.Fill;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label13.Text = "Coaches...";
            UserControls.Coaches coaches = new UserControls.Coaches();
            panelDash.Controls.Clear();
            panelDash.Controls.Add(coaches);
            coaches.Dock = DockStyle.Fill;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label13.Text = "Classes...";
            UserControls.Classes classes = new UserControls.Classes();
            panelDash.Controls.Clear();
            panelDash.Controls.Add(classes);
            classes.Dock = DockStyle.Fill;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label13.Text = "Billing...";
            UserControls.Billing billing = new UserControls.Billing();
            panelDash.Controls.Clear();
            panelDash.Controls.Add(billing);
            billing.Dock = DockStyle.Fill;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Dashboard back = new Dashboard();
            this.Hide();
            back.Show();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            label13.Text = "Report...";
            UserControls.Report report = new UserControls.Report();
            panelDash.Controls.Clear();
            panelDash.Controls.Add(report);
            billing.Dock = DockStyle.Fill;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToLongDateString();
            label2.Text = DateTime.Now.ToLongTimeString();

        }

        //Drag Form....................................................................

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void Dashboard_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        /*...............................................................................

        protected override void WndProc(ref Message m)
        {
            const int WM_NCCALCSIZE = 0x0083;
            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return; // Prevent default processing
            }
            base.WndProc(ref m); // Call base class for default behavior
        } */
    }
}
