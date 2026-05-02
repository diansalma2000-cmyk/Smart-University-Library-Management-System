using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter Student or Admin");
                return;
            }
            string role = cmbRole.SelectedItem.ToString();
            if (role == "Admin")
            {
                Form3 f =new Form3();
                this.Hide();
                f.ShowDialog();
                this.Show();
            }
             if (role == "Student")
            {
                Form2 S = new Form2();
                this.Hide();
                S.ShowDialog();
                this.Show();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
