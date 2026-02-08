using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VelocityAPI;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private readonly VelAPI VelAPI = new VelAPI();
        public Form1()
        {
            InitializeComponent();
            VelAPI.StartCommunication();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }


        private async void Inject()
        {
            try
            {
                var proc = Process.GetProcessesByName("RobloxPlayerBeta").FirstOrDefault();
                if (proc == null)
                {

                }
                if (VelAPI.IsAttached(proc.Id))
                {

                }
                await VelAPI.Attach(proc.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Injection failed: {ex.Message}", "Error");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Inject();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            VelAPI.Execute(richTextBox1.Text);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
