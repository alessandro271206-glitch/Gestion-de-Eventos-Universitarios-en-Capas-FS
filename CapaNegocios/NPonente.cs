using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NPonente
    {
        DPonente dPonente= new DPonente();
        public List<Ponente> ListarTodo()
        {
            return dPonente.ListarTodo();
        }
    }
}
