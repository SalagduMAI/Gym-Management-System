using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GYM_MS_powerGYM
{
    public partial class Welcome : Form
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private void Welcome_Load(object sender, EventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.guna2ProgressBar1.Increment(2);

            if(guna2ProgressBar1.Value >= guna2ProgressBar1.Maximum)
            {
                timer1.Stop();
                this.Hide();
                Login login = new Login();
                login.Show();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.timer1.Start();
            
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
