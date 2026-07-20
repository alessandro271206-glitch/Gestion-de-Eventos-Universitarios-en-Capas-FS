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
    public partial class FormOpinion : Form
    {
        private NEvaluacion nEvaluacion=new NEvaluacion();
        private int usuarioid;
        private int instanciaid;
        private NAsistencia nAsistencia=new NAsistencia();
        public FormOpinion(int Usuarioid,int Intanciaid)
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Danos tu Opinión");
            this.usuarioid = Usuarioid;
            this.instanciaid = Intanciaid;
            MostrarDataGrid(nEvaluacion.ListarTodo(instanciaid));
        }
        private void MostrarDataGrid(List<Evaluacion> lista)
        {
            dgFeedbacks.DataSource = null;
            if (lista.Count > 0)
            {
                dgFeedbacks.DataSource = lista;
                dgFeedbacks.Columns["Asistencia"].Visible = false;
                


            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (cbCalificacion.Text == "" || tbFeedback.Text == "")
            {
                MessageBox.Show("Complete Todos los Campos");
                return;
            }



            Asistencia asistencia = nAsistencia.BuscarAsistencia(usuarioid, instanciaid);

            if (asistencia == null)
            {
                MessageBox.Show("No se encontró la asistencia.");
                return;
            }

            Evaluacion evaluacion = new Evaluacion()
            {
                calificacionEstrella = int.Parse(cbCalificacion.Text),
                comentarioFeedback = tbFeedback.Text,
                fechaEmision = DateTime.Now,
                asistenciaID = asistencia.asistenciaID





            };
            String mensaje = nEvaluacion.Registrar(evaluacion);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nEvaluacion.ListarTodo(instanciaid));

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
