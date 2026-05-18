using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Диплом
{
    public partial class CaprchForm : Form
    {
        public CaprchForm()
        {
            InitializeComponent();
        }

        private string Captch;

        private void labelCaptch_Click(object sender, EventArgs e)
        {
            CreatCaptch();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            CreatCaptch();
        }

        private void textBoxCaptch_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCaptch.Text == Captch)
                Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreatCaptch();
        }

        private void CreatCaptch()
        {
            timer1.Stop();
            // ниже только одна строка
            string combination = "0123456789АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЯ";
            Captch = null;
            Random r = new Random();
            for (int i = 0; i < 5; i++)
            {
                Captch += combination[r.Next(combination.Length)];
            }
            labelCaptch.Text = Captch;
            timer1.Start();
        }

        private void CaprchForm_Load(object sender, EventArgs e)
        {

        }
    }
}
