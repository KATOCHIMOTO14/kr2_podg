using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KR2game
{
    public partial class Autoresation : Form
    {
        public Autoresation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin")
            {
                if (textBox2.Text == "QweR098")
                {
                    Close();
                }
            }
            else
            {
                MessageBox.Show("Ошибка. Неверные данные!");
            }

        }
    }
}

