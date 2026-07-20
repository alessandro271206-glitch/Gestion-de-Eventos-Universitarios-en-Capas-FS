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
    public partial class btnInicioSesion : Form
    {
        private NInicioSesion nInicioSesion=new NInicioSesion();
        public btnInicioSesion()
        {
            InitializeComponent();
            EstiloWeb.AplicarLogin(this, "Sistema Prototipo", "Inicia sesión para continuar",
                label1, label2, tbCorreo, label3, tbContraseña, button1);
        }

        private void btnCoordinador_Click(object sender, EventArgs e)
        {
            
        }

        private void btnAdministrador_Click(object sender, EventArgs e)
        {

        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Usuario usuario = nInicioSesion.IniciarSesion(
                tbCorreo.Text,
                tbContraseña.Text);

            if (usuario != null)
            {
                
                int usuarioid = usuario.usuarioID;

                if (usuario.rolAcceso == "Administrador")
                {
                    FormAdminMenu formAdminMenu = new FormAdminMenu();
                    formAdminMenu.Show();
                }
                else if (usuario.rolAcceso == "Participante")
                {
                    btnDarTuOpinion menu = new btnDarTuOpinion(usuarioid);
                    menu.Show();
                }
                else if (usuario.rolAcceso == "Coordinador")
                {
                    MenuCoordinador menu = new MenuCoordinador();
                    menu.Show();
                }
            }
            else
            {
                MessageBox.Show("Correo o contraseña incorrectos.");
            }
        }
    }
}
