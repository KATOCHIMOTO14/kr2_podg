using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KR2game
{
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
        }

        private void Products_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            using (StreamReader sr1 = new StreamReader("game.txt", Encoding.UTF8))
            {
                string liniya;
                while ((liniya = sr1.ReadLine()) != null)
                {
                    string[] data = liniya.Split('|');
                    dataGridView1.Rows.Add(data);
                }
            }
        }
        public DataGridView GetDGV()
        {
            return dataGridView1;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
