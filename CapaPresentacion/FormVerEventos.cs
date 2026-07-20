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
    public partial class FormVerEventos : Form
    {
        private int usuarioid;

        private NInscripcion nInscripcion=new NInscripcion();
        private NAsistencia nAsistencia=new NAsistencia();
        private void MostrarDataGrid(List<Inscripcion> lista)
        {
            dgMisInscripciones.DataSource = null;
            if (lista.Count > 0)
            {
                dgMisInscripciones.DataSource = lista;
                dgMisInscripciones.Columns["Asistencia"].Visible = false;
                dgMisInscripciones.Columns["InstanciaEvento"].Visible = false;
                dgMisInscripciones.Columns["Usuario"].Visible = false;


            }
        }
        public FormVerEventos(int Usuarioid)
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Mis Eventos");
            this.usuarioid = Usuarioid;
            MostrarDataGrid(nInscripcion.ListarTodo(usuarioid));
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCanselarAsistencia_Click(object sender, EventArgs e)
        {
            if (dgMisInscripciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgMisInscripciones.SelectedRows[0];
            var usuarioid = int.Parse(fila.Cells["usuarioID"].Value.ToString());
            int instanciaid = int.Parse(fila.Cells["instanciaID"].Value.ToString());
            int inscripcionid = int.Parse(fila.Cells["inscripcionID"].Value.ToString());
            DateTime fecha = DateTime.Parse(fila.Cells["fechaRegistro"].Value.ToString());
            String estado = fila.Cells["estadoInscripcion"].Value.ToString();



            Inscripcion inscripcion = new Inscripcion()
            {
                inscripcionID = inscripcionid,
                fechaRegistro= fecha,
                estadoInscripcion= estado,
                usuarioID= usuarioid,
                instanciaID= instanciaid


            };
            String mensaje = nInscripcion.Eliminar(inscripcion);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nInscripcion.ListarTodo(usuarioid));
        }

        private void btnConfirmarAsistencia_Click(object sender, EventArgs e)
        {
            if (dgMisInscripciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgMisInscripciones.SelectedRows[0];
            var usuarioid = int.Parse(fila.Cells["usuarioID"].Value.ToString());
            int instanciaid = int.Parse(fila.Cells["instanciaID"].Value.ToString());
            int inscripcionid = int.Parse(fila.Cells["inscripcionID"].Value.ToString());
            Asistencia asistencia = new Asistencia()
            {

                fechaHoraCheckIn=DateTime.Now,
                validacionPresencial=true,
                inscripcionID=inscripcionid,
                


            };
            String mensaje = nAsistencia.Registrar(asistencia);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nInscripcion.ListarTodo(usuarioid));

        }
    }
}
