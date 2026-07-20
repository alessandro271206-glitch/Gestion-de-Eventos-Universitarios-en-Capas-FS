using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NUsuario
    {
        private DUsuario dUsuario = new DUsuario();


        public List<Usuario> ListarTodo()
        {
            return dUsuario.ListarTodo();
        }
        public String Registrar(Usuario usuario)
        {
            usuario.Eliminado = false;
            return dUsuario.Registrar(usuario);
        }
        public String EliminarLogico(Usuario usuario)
        {
            return dUsuario.EliminarLogico(usuario);
        }
        public String Modificar(Usuario usuario)
        {
            return dUsuario.Modificar(usuario);
        }
    }
}
