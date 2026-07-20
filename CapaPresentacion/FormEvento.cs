using CapaDatos;
using CapaNegocios;
using System;
using System.Collections;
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
    public partial class FormEvento : Form
    {
        private NEvento nEvento=new NEvento(); 
        private NCategoria nCategoria=new NCategoria();
        private NPonente nPonente = new NPonente();
        public FormEvento()
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Gestión de Eventos");
            MostrarComboboxCategoria(nCategoria.ListarTodo());
            MostrarComboboxPonente(nPonente.ListarTodo());
            MostrarDataGrid(nEvento.ListarTodo());
        }
        private void MostrarComboboxCategoria(List<Categoria> lista)
        {
            cbCategoria.DataSource = null;
            if (lista.Count > 0)
            {
                cbCategoria.DataSource = lista;
                cbCategoria.ValueMember = "categoriaID";
                cbCategoria.DisplayMember = "nombreCategoria";
            }
        }
        private void MostrarComboboxPonente(List<Ponente> lista)
        {
            cbPonente.DataSource = null;
            if (lista.Count > 0)
            {
                cbPonente.DataSource = lista;
                cbPonente.ValueMember = "ponenteID";
                cbPonente.DisplayMember = "nombre";
            }
        }
        private void MostrarDataGrid(List<Evento> lista)
        {
            dgEventos.DataSource = null;
            if (lista.Count > 0)
            {
                dgEventos.DataSource = lista;
                dgEventos.Columns["Categoria"].Visible = false;
                dgEventos.Columns["Ponente"].Visible = false;
                dgEventos.Columns["Eliminado"].Visible = false;
                dgEventos.Columns["InstanciaEvento"].Visible = false;

            }
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbTitulo.Text == "" || tbDescripcion.Text == "" || cbCategoria.Text == "" || cbPonente.Text == "" )
            {
                MessageBox.Show("Complete Todos los Campos");
                return;
            }
            int categoriaid = int.Parse(cbCategoria.SelectedValue.ToString());
            int ponenteid = int.Parse(cbPonente.SelectedValue.ToString());


            Evento evento = new Evento()
            {
                tituloPrincipal= tbTitulo.Text,
                descripcionEvento= tbDescripcion.Text,
                categoriaID= categoriaid,
                ponenteID= ponenteid
                
            };
            String mensaje = nEvento.Registrar(evento);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nEvento.ListarTodo());

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgEventos.SelectedRows[0];
            var eventoid = int.Parse(fila.Cells["eventoID"].Value.ToString());
            int categoriaid = int.Parse(fila.Cells["categoriaID"].Value.ToString());
            int ponenteid = int.Parse(fila.Cells["ponenteID"].Value.ToString());

            Evento evento = new Evento()
            {
                eventoID= eventoid,
                tituloPrincipal = tbTitulo.Text,
                descripcionEvento = tbDescripcion.Text,
                categoriaID = categoriaid,
                ponenteID = ponenteid

            };
            String mensaje = nEvento.Modificar(evento);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nEvento.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgEventos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgEventos.SelectedRows[0];
            var eventoid = int.Parse(fila.Cells["eventoID"].Value.ToString());
            int categoriaid = int.Parse(fila.Cells["categoriaID"].Value.ToString());
            int ponenteid = int.Parse(fila.Cells["ponenteID"].Value.ToString());

            Evento evento = new Evento()
            {
                eventoID = eventoid,
                tituloPrincipal = tbTitulo.Text,
                descripcionEvento = tbDescripcion.Text,
                categoriaID = categoriaid,
                ponenteID = ponenteid

            };
            String mensaje = nEvento.EliminarLogico(evento);
            MessageBox.Show(mensaje);

            MostrarDataGrid(nEvento.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInstanciaEvento_Click(object sender, EventArgs e)
        {
            FormInstanciaEvento form = new FormInstanciaEvento();
            form.Show();
        }
    }
}

