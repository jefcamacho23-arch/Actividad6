using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejercicio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "Etiqueta1";
            label1.Text = "Etiqueta2";
            button1.Text = "Saludo";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "hola " + textBox1.Text;
            textBox1.Text = "";
           
        }

        private void label1_MouseHover(object sender, EventArgs e)
        {

        }
    }
}
