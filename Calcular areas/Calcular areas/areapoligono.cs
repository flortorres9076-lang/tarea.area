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
    public partial class areapoligono : Form
    {
        public areapoligono()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int lados = Convert.ToInt32(txtlados.Text);
            double longitud = Convert.ToDouble(txtlong.Text);
            double perimetro = lados * longitud;

            double apotema = lados * longitud / (2 * Math.Tan(Math.PI / lados));
            double area = (perimetro * apotema) / 2;
            txtresp.Text = area.ToString("F2");
            MessageBox.Show("La apotema es: " + apotema.ToString("F2"));
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtlados.Text = "";
            txtlong.Text = "";
            txtresp.Text = "";
            txtlados.Focus();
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
