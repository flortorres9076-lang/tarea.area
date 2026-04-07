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
    public partial class arearectangulo : Form
    {
        public arearectangulo()
        {
            InitializeComponent();
        }

        private void txtbase_TextChanged(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double baseValue = Convert.ToDouble(txtbase.Text);
            double altura = Convert.ToDouble(txtaltura.Text);
            double area = baseValue * altura;

            textBox3.Text = area.ToString();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtbase.Text = "";
            txtaltura.Text = "";
            textBox3.Text = "";
            txtbase.Focus();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
