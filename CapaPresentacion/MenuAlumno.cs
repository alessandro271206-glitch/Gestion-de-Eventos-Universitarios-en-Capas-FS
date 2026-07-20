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
    public partial class btnDarTuOpinion : Form
    {
        private int usuarioid ;
        public btnDarTuOpinion(int Usuarioid)
        {
            InitializeComponent();
            EstiloWeb.AplicarMenuPrincipal(this, "Menú Alumno", "¡Bienvenido!",
                label1, new Button[] { btnInscripcion, btnMisInscripciones, btnConfirmarAsistencia });
            this.usuarioid = Usuarioid;
        }

        private void btnInscripcion_Click(object sender, EventArgs e)
        {
            FormIncripcionEvento form = new FormIncripcionEvento(usuarioid);
            form.Show();
        }

        private void btnMisInscripciones_Click(object sender, EventArgs e)
        {
            FormVerEventos form = new FormVerEventos(usuarioid);
            form.Show();
        }

        private void btnConfirmarAsistencia_Click(object sender, EventArgs e)
        {
            FormEventosParaFeedbacks form= new FormEventosParaFeedbacks(usuarioid);
            form.Show();
        }
    }
}
