using CapaDatos;
using CapaNegocios;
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
    public partial class FormEventosParaFeedbacks : Form
    {
        private int usuarioid;
        public FormEventosParaFeedbacks(int Usuarioid)
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Confirmar Asistencia");
            this.usuarioid = Usuarioid;
            MostrarDataGrid(nAsistencia.ListarEventosParaFeedback(usuarioid));
        }
        private NAsistencia nAsistencia=new NAsistencia();
        private void MostrarDataGrid(List<InstanciaEvento> lista)
        {
            dgEventos.DataSource = null;
            if (lista.Count > 0)
            {
                dgEventos.DataSource = lista;
                dgEventos.Columns["Ambiente"].Visible = false;
                dgEventos.Columns["Evento"].Visible = false;
                dgEventos.Columns["Inscripcion"].Visible = false;


            }
        }
        private void btnFeedback_Click(object sender, EventArgs e)
        {
            if (dgEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgEventos.SelectedRows[0];
            
            int instanciaid = int.Parse(fila.Cells["instanciaID"].Value.ToString());


            FormOpinion form=new FormOpinion(usuarioid,instanciaid);
            form.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
