using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DInicioSesion
    {
        public Usuario IniciarSesion(string correo, string contraseña)
        {
            using (var context = new GestionEventosAcademicosEntities1())
            {
                return context.Usuario.FirstOrDefault(u =>
                    u.correoInstitucional == correo &&
                    u.contrasenia == contraseña &&
                    u.Eliminado == false);
            }
        }
    }
}
