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
    public partial class FormIncripcionEvento : Form
    {
        private NIntanciaEvento instancia=new NIntanciaEvento();
        private NEvento evento=new NEvento();
        private NInscripcion nInscripcion=new NInscripcion();

        private int usuarioid;
        public FormIncripcionEvento(int Usuarioid)
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Inscripción a Eventos");
            this.usuarioid = Usuarioid;
            MostrarDataGrid(instancia.ListarTodo());
        }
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
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnFiltros_Click(object sender, EventArgs e)
        {


            if (chbCharla.Checked)
                MostrarDataGrid(instancia.Filtro("Charla"));

            if (chbConferencias.Checked)
                MostrarDataGrid(instancia.Filtro("Conferencia"));

            if (chbSeminarios.Checked)
                MostrarDataGrid(instancia.Filtro("Seminario"));



        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int idinstancia= int.Parse(tbIdEvento.Text);
            List<InstanciaEvento> instanciaEvento= instancia.ListarTodo().Where(i=>i.instanciaID.Equals(idinstancia)).ToList();
            MostrarDataGrid(instanciaEvento);
        }

        private void btnInscribirte_Click(object sender, EventArgs e)
        {
            if(dgEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Elige un Evento para Inscribirte");
                return;
            }
            var fila=dgEventos.SelectedRows[0];
            int instanciaid=int.Parse(fila.Cells["instanciaID"].Value.ToString());
            Inscripcion inscripcion = new Inscripcion()
            {
                fechaRegistro= DateTime.Now,
                estadoInscripcion="Confirmada",
                usuarioID=usuarioid,
                instanciaID= instanciaid


            };
            String Mensaje= nInscripcion.Registrar(inscripcion);
            MessageBox.Show(Mensaje);
            

        }
    }
}
