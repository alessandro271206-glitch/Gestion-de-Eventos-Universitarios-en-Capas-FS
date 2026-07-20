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
    public partial class FormAmbiente : Form
    {
        private NAmbiente nAmbiente =new NAmbiente();
        private NSede nSede = new NSede();
        public FormAmbiente()
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Gestión de Ambientes");
            MostrarComboboxSede(nSede.ListarTodo());
            MostrarDataGrid(nAmbiente.ListarTodo());
        }
        private void MostrarComboboxSede(List<Sede> lista)
        {
            cbSede.DataSource = null;
            if (lista.Count > 0)
            {
                cbSede.DataSource = lista;
                cbSede.ValueMember = "sedeID";
                cbSede.DisplayMember = "nombreSede";
            }
        }
        private void MostrarDataGrid(List<Ambiente> lista)
        {
            dgAmbiente.DataSource = null;
            if (lista.Count > 0)
            {
                dgAmbiente.DataSource = lista;
                
                dgAmbiente.Columns["InstanciaEvento"].Visible = false;
                dgAmbiente.Columns["Eliminado"].Visible = false;
                dgAmbiente.Columns["Sede"].Visible = false;

            }
        }

        private void btnRegistrarAmbiente_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbCapacidadMaxima.Text == "" || cbSede.Text == "" )
            {
                MessageBox.Show("Complete Todos los Campos");
                return;
            }
            int sedeid = int.Parse(cbSede.SelectedValue.ToString());
            


            Ambiente ambiente = new Ambiente()
            {
                nombreAmbiente=tbNombre.Text,
                capacidadMaxima=int.Parse(tbCapacidadMaxima.Text),
                sedeID=sedeid,

            };
            String mensaje = nAmbiente.Registrar(ambiente);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nAmbiente.ListarTodo());
        }

        private void btnModificarAmbiente_Click(object sender, EventArgs e)
        {
            if (dgAmbiente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgAmbiente.SelectedRows[0];
            var ambienteid = int.Parse(fila.Cells["ambienteID"].Value.ToString());
            int sedeid = int.Parse(fila.Cells["sedeID"].Value.ToString());


            Ambiente ambiente = new Ambiente()
            {
                ambienteID = ambienteid,
                nombreAmbiente = tbNombre.Text,
                capacidadMaxima = int.Parse(tbCapacidadMaxima.Text),
                sedeID = sedeid,

            };
            String mensaje = nAmbiente.Modificar(ambiente);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nAmbiente.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgAmbiente.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgAmbiente.SelectedRows[0];
            var ambienteid = int.Parse(fila.Cells["ambienteID"].Value.ToString());
            int sedeid = int.Parse(fila.Cells["sedeID"].Value.ToString());


            Ambiente ambiente = new Ambiente()
            {
                ambienteID = ambienteid,
                nombreAmbiente = tbNombre.Text,
                capacidadMaxima = int.Parse(tbCapacidadMaxima.Text),
                sedeID = sedeid,

            };
            String mensaje = nAmbiente.EliminarLogico(ambiente);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nAmbiente.ListarTodo());

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
