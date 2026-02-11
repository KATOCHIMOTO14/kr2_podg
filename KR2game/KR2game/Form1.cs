using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KR2game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Autoresation frm = new Autoresation();
            frm.ShowDialog();
        }

        private void контактыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Kontacts frm = new Kontacts();
            frm.ShowDialog();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены,что хотите выйти?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Environment.Exit(0);
            }
        }

        private void продукцияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Products frm = new Products();
            frm.ShowDialog();
        }
    }
}
