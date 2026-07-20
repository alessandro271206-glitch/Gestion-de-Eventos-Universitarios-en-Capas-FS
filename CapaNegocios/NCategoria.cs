using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NCategoria
    {
        private DCategoria dCategoria=new DCategoria();
        public List<Categoria> ListarTodo()
        {
            return dCategoria.ListarTodo();
        }
    }
}
