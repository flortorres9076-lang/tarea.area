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
    public partial class Frmcuadrado : Form
    {
        public Frmcuadrado()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double lado = Convert.ToDouble(txtlado.Text);
            double area = lado * lado;

            txtresultado.Text = area.ToString();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtlado.Text = "";
            txtresultado.Text = "";
            txtlado.Focus();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
