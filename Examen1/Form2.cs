using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float Nota1 = float.Parse(textNota1.Text);
            float Nota2 = float.Parse(textNota2.Text);
            float Nota3 = float.Parse(textNota3.Text);
            float Nota4 = float.Parse(textNota4.Text);
            float Promedio = ((Nota1 + Nota2 + Nota3 + Nota4) / 4);
            MessageBox.Show("El R// es" + Promedio);
        }
    }
}
