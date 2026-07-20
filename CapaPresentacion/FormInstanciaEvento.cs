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
    public partial class FormInstanciaEvento : Form
    {
        private NAmbiente nAmbiente= new NAmbiente();
        private NEvento nEvento= new NEvento();
        private NIntanciaEvento nInstancia= new NIntanciaEvento();
        public FormInstanciaEvento()
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Instancias de Evento");
            MostrarComboboxAmbiente(nAmbiente.ListarTodo());
            MostrarComboboxEvento(nEvento.ListarTodo());
            MostrarDataGrid(nInstancia.ListarTodo());
        }
        private void MostrarComboboxEvento(List<Evento> lista)
        {
            cbEvento.DataSource = null;
            if (lista.Count > 0)
            {
                cbEvento.DataSource = lista;
                cbEvento.ValueMember = "eventoID";
                cbEvento.DisplayMember = "tituloPrincipal";
            }
        }
        private void MostrarComboboxAmbiente(List<Ambiente> lista)
        {
            cbAmbiente.DataSource = null;
            if (lista.Count > 0)
            {
                cbAmbiente.DataSource = lista;
                cbAmbiente.ValueMember = "ambienteID";
                cbAmbiente.DisplayMember = "nombreAmbiente";
            }
        }
        private void MostrarDataGrid(List<InstanciaEvento> lista)
        {
            dgInstanciaEventos.DataSource = null;
            if (lista.Count > 0)
            {
                dgInstanciaEventos.DataSource = lista;
                dgInstanciaEventos.Columns["Ambiente"].Visible = false;
                dgInstanciaEventos.Columns["Evento"].Visible = false;
                dgInstanciaEventos.Columns["Inscripcion"].Visible = false;
                

            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbCupoTotales.Text == "" || cbAmbiente.Text == "" || cbEvento.Text == "" || cbSemestre.Text == ""||cbEstadoDePublicacion.Text=="")
            {
                MessageBox.Show("Complete Todos los Campos");
                return;
            }
            int eventoid = int.Parse(cbEvento.SelectedValue.ToString());
            int ambienteid = int.Parse(cbAmbiente.SelectedValue.ToString());


            InstanciaEvento instancia = new InstanciaEvento()
            {
                fechaHoraInicio= dtInicio.Value,
                fechaHoraFin= dtFin.Value,
                cuposTotal=int.Parse(tbCupoTotales.Text),
                cuposOcupados=0,
                estadoPublicacion=cbEstadoDePublicacion.Text,
                semestreAcademico=cbSemestre.Text,
                eventoID=eventoid,
                ambienteID=ambienteid


            };
            String mensaje = nInstancia.Registrar(instancia);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nInstancia.ListarTodo());

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgInstanciaEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgInstanciaEventos.SelectedRows[0];
            var eventoid = int.Parse(fila.Cells["eventoID"].Value.ToString());
            int ambienteid = int.Parse(fila.Cells["ambienteID"].Value.ToString());
            int instanciaid = int.Parse(fila.Cells["instanciaID"].Value.ToString());

            InstanciaEvento instancia = new InstanciaEvento()
            {
                instanciaID = instanciaid,
                fechaHoraInicio = dtInicio.Value,
                fechaHoraFin = dtFin.Value,
                cuposTotal = int.Parse(tbCupoTotales.Text),
                cuposOcupados = 0,
                estadoPublicacion = cbEstadoDePublicacion.Text,
                semestreAcademico = cbSemestre.Text,
                eventoID = eventoid,
                ambienteID = ambienteid


            };
            String mensaje = nInstancia.Modificar(instancia);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nInstancia.ListarTodo());

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgInstanciaEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgInstanciaEventos.SelectedRows[0];
            var eventoid = int.Parse(fila.Cells["eventoID"].Value.ToString());
            int ambienteid = int.Parse(fila.Cells["ambienteID"].Value.ToString());
            int instanciaid = int.Parse(fila.Cells["instanciaID"].Value.ToString());

            InstanciaEvento instancia = new InstanciaEvento()
            {
                instanciaID = instanciaid,
                fechaHoraInicio = dtInicio.Value,
                fechaHoraFin = dtFin.Value,
                cuposTotal = int.Parse(tbCupoTotales.Text),
                cuposOcupados = 0,
                estadoPublicacion = cbEstadoDePublicacion.Text,
                semestreAcademico = cbSemestre.Text,
                eventoID = eventoid,
                ambienteID = ambienteid


            };
            String mensaje = nInstancia.Eliminar(instancia);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nInstancia.ListarTodo());

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
