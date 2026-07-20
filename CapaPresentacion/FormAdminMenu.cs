using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FormAdminMenu : Form
    {
        public FormAdminMenu()
        {
            InitializeComponent();
            EstiloWeb.AplicarMenuPrincipal(this, "Panel de Administrador", "¡Bienvenido, Administrador!",
                label1, new Button[] { btnReporte1, btnReporte2, btnReporte3, btnReporte4, btnReporte5 }, btnSalir);
        }

        private void btnReporte1_Click(object sender, EventArgs e)
        {
            FormReporte1 reporte1 = new FormReporte1();
            reporte1.Show();
        }

        private void btnReporte2_Click(object sender, EventArgs e)
        {
            FormReporte2 reporte2 = new FormReporte2();
            reporte2.Show();
        }

        private void btnReporte3_Click(object sender, EventArgs e)
        {
            FormReporte3 reporte3 = new FormReporte3();
            reporte3.Show();
        }

        private void btnReporte4_Click(object sender, EventArgs e)
        {
            FormReporte4 reporte4 = new FormReporte4();
            reporte4.Show();
        }

        private void btnReporte5_Click(object sender, EventArgs e)
        {
            FormReporte5 reporte5 = new FormReporte5();
            reporte5.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
