using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NCarrera
    {
        private DCarrera dCarrera = new DCarrera();

        public List<Carrera> ListarTodo()
        {
            return dCarrera.ListarTodo();
        }
    }
}
