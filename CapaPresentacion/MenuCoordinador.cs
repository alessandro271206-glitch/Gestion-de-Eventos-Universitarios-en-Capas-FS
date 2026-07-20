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
    public partial class MenuCoordinador : Form
    {
        public MenuCoordinador()
        {
            InitializeComponent();
            EstiloWeb.AplicarMenuPrincipal(this, "Menú Coordinador", "¡Bienvenido!",
                label1, new Button[] { btnSectorEvento, btnSectorUsuario, btnSectorAmbiente }, btnSalir);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSectorEvento_Click(object sender, EventArgs e)
        {
            FormEvento evento = new FormEvento();
            evento.Show();
        }

        private void btnSectorUsuario_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void btnSectorAmbiente_Click(object sender, EventArgs e)
        {
            FormAmbiente form = new FormAmbiente();
            form.Show();
        }
    }
}
