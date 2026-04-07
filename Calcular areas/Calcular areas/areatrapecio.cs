using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calcular_areas
{
    public partial class areatrapecio : Form
    {
        public areatrapecio()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double baseMayor = Convert.ToDouble(textBox1.Text);
            double baseMenor = Convert.ToDouble(textBox2.Text);
            double altura = Convert.ToDouble(textBox3.Text);

            double area = ((baseMayor + baseMenor) * altura) /2;
            textBox4.Text = area.ToString();



        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox1.Focus();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
