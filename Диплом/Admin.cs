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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Category category = new Category();
            category.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Operation operation = new Operation();
            operation.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Users users = new Users();
            users.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Postav postav = new Postav();
            postav.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            User user = new User();
            user.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TypOp typOp = new TypOp();
            typOp.ShowDialog();
        }
    }
}
