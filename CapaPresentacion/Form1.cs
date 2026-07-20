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
    public partial class Form1 : Form
    {
        private NUsuario nUsuario = new NUsuario();
        private NSede nSede = new NSede();
        private NCarrera nCarrera = new NCarrera();
        public Form1()
        {
            InitializeComponent();
            EstiloWeb.Aplicar(this, "Gestión de Usuarios");
            MostrarDataGrid(nUsuario.ListarTodo());
            MostrarComboboxSede(nSede.ListarTodo());
            MostrarComboboxCarrera(nCarrera.ListarTodo());
        }
        private void MostrarComboboxCarrera(List<Carrera> lista)
        {
            cbCarrera.DataSource = null;
            if (lista.Count > 0)
            {
                cbCarrera.DataSource = lista;
                cbCarrera.ValueMember = "carreraID";
                cbCarrera.DisplayMember = "nombreCarrera";
            }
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
        private void MostrarDataGrid(List<Usuario> lista)
        {
            dgUsuarios.DataSource = null;
            if (lista.Count > 0)
            {
                dgUsuarios.DataSource = lista;
                dgUsuarios.Columns["Carrera"].Visible = false;
                dgUsuarios.Columns["Inscripcion"].Visible = false;
                dgUsuarios.Columns["Eliminado"].Visible = false;
                dgUsuarios.Columns["Sede"].Visible = false;

            }
        }
       
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbCodigo.Text == "" || tbNombre.Text == "" || tbApellido.Text == "" || tbCorreo.Text == "" || tbContraseña.Text == "" || cbRoles.Text == "" || cbSede.Text == "" || cbCarrera.Text == "")
            {
                MessageBox.Show("Complete Todos los Campos");
                return;
            }
            int carreraid = int.Parse(cbCarrera.SelectedValue.ToString());
            int sedeid = int.Parse(cbSede.SelectedValue.ToString());


            Usuario usuario = new Usuario()
            {
                codigoAsignado = tbCodigo.Text,
                nombre = tbNombre.Text,
                apellido = tbApellido.Text,
                correoInstitucional = tbCorreo.Text,
                contrasenia = tbContraseña.Text,
                rolAcceso = cbRoles.Text,
                carreraID = carreraid,
                sedeID = sedeid
            };
            String mensaje = nUsuario.Registrar(usuario);
            MessageBox.Show(mensaje);
           
            MostrarDataGrid(nUsuario.ListarTodo());

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgUsuarios.SelectedRows[0];
            var usuarioid = int.Parse(fila.Cells["usuarioID"].Value.ToString());
            int carreraid = int.Parse(fila.Cells["carreraID"].Value.ToString());
            int sedeid = int.Parse(fila.Cells["sedeID"].Value.ToString());

            Usuario usuario = new Usuario()
            {
                usuarioID= usuarioid,
                codigoAsignado = tbCodigo.Text,
                nombre = tbNombre.Text,
                apellido = tbApellido.Text,
                correoInstitucional = tbCorreo.Text,
                contrasenia = tbContraseña.Text,
                rolAcceso = cbRoles.Text,
                carreraID = carreraid,
                sedeID = sedeid
            };
            String mensaje = nUsuario.Modificar(usuario);
            MessageBox.Show(mensaje);
            
            MostrarDataGrid(nUsuario.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe Seleccionar una Fila");
                return;

            }
            var fila = dgUsuarios.SelectedRows[0];
            int carreraid = int.Parse(fila.Cells["carreraID"].Value.ToString());
            int sedeid = int.Parse(fila.Cells["sedeID"].Value.ToString());
            var usuarioid = int.Parse(fila.Cells["usuarioID"].Value.ToString());

            Usuario usuario = new Usuario()
            {
                usuarioID = usuarioid,
                codigoAsignado = tbCodigo.Text,
                nombre = tbNombre.Text,
                apellido = tbApellido.Text,
                correoInstitucional = tbCorreo.Text,
                contrasenia = tbContraseña.Text,
                rolAcceso = cbRoles.Text,
                carreraID = carreraid,
                sedeID = sedeid
            };
            String mensaje = nUsuario.EliminarLogico(usuario);
            MessageBox.Show(mensaje);
            MostrarDataGrid(nUsuario.ListarTodo());
        }
    }
}
