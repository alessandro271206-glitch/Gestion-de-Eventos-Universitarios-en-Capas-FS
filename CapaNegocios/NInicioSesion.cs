using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NInicioSesion
    {
        
        
            DInicioSesion datos = new DInicioSesion();

            public Usuario IniciarSesion(string correo, string contraseña)
            {
                return datos.IniciarSesion(correo, contraseña);
            }
        
    }
}
