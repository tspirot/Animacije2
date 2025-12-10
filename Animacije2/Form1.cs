using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Animacije2
{
    public partial class Form1 : Form
    {
        Random r = new Random();
        public Form1()
        {
            InitializeComponent();
        }
        private void PopuniProgessBar()
        {
            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                Thread.Sleep(r.Next(20, 50));
            }
        }
        private async Task PopuniProgessBarAsync()
        {
            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                await Task.Delay(r.Next(20, 50));
            }
        }
        private void PopuniListBox()
        {
            listBox1.Items.Clear();
            for (int i = 0; i <= 100; i++)
            {
                listBox1.Items.Add(i);
                Thread.Sleep(r.Next(20, 50));
            }
        }
        private async Task PopuniListBoxAsync()
        {
            listBox1.Items.Clear();
            for (int i = 0; i <= 100; i++)
            {
                listBox1.Items.Add(i);
                await Task.Delay(r.Next(20, 50));
            }
        }
        private void iscrtajKrugove()
        {
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            int sir = pictureBox1.Width;
            int vis = pictureBox1.Height;
            for (int i = 0; i <= 100; i++)
            {
                g.FillEllipse(Brushes.Blue,
                    sir / 2 - sir * i / 200,
                    vis / 2 - vis * i / 200,
                    sir * i / 100,
                    vis * i / 100
                    );
                Thread.Sleep(r.Next(20, 50));
            }
        }
        private async Task iscrtajKrugoveAsync()
        {
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            int sir = pictureBox1.Width;
            int vis = pictureBox1.Height;
            for (int i = 0; i <= 100; i++)
            {
                g.DrawEllipse(Pens.Blue,
                    sir / 2 - sir * i / 200,
                    vis / 2 - vis * i / 200,
                    sir * i / 100,
                    vis * i / 100
                    );
                await Task.Delay(r.Next(20, 50));
            }
        }
        private async Task iscrtajKrugoveAsync2()
        {
            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);
            int sir = pictureBox1.Width;
            int vis = pictureBox1.Height;
            for (int i = 0; i <= 100; i++)
            {
                g.DrawRectangle(Pens.Red,
                    sir / 2 - sir * i / 200,
                    vis / 2 - vis * i / 200,
                    sir * i / 100,
                    vis * i / 100
                    );
                await Task.Delay(r.Next(20, 50));
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "SINHRONO...";
            PopuniProgessBar();
            PopuniListBox();
            iscrtajKrugove();
            label1.Text = "CEKANJE...";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "ASINHRONO...";
            PopuniProgessBarAsync();
            PopuniListBoxAsync();
            iscrtajKrugoveAsync();
            label1.Text = "CEKANJE...";
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "ASINHRONO TASK...";
            Task t1 = PopuniProgessBarAsync();
            Task t2 = PopuniListBoxAsync();
            await Task.WhenAny(t1, t2);
            Task t3 = iscrtajKrugoveAsync();
            Task t4 = iscrtajKrugoveAsync2();
            label1.Text = "CEKANJE...";
        }
    }
}
