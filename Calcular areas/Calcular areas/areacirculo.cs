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
    public partial class areacirculo : Form
    {
        public areacirculo()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double radio = Convert.ToDouble(txtradio.Text);
            double area = Math.PI * Math.Pow(radio, 2);

            txtrespues.Text = area.ToString("F2");
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtradio.Text = "";
            txtrespues.Text = "";
            txtradio.Focus();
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
