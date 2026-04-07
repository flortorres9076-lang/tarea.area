using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.MonthCalendar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Calcular_areas
{
    public partial class arearombo : Form
    {
        public arearombo()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double d1 = Convert.ToDouble(txtd1.Text);
            double d2 = Convert.ToDouble(txtd2.Text);
            double area = (d1 * d2) / 2;
            txtresultado.Text = area.ToString();
        }

        private void btnborrar_Click(object sender, EventArgs e)
        {
            txtd1.Text = "";
            txtd2.Text = "";
            txtresultado.Text = "";
            txtd1.Focus();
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
