using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NEvento
    {
        DEvento dEvento= new DEvento();

        public List<Evento> ListarTodo()
        {
            return dEvento.ListarTodo();
        }
        public String Registrar(Evento evento)
        {
            evento.Eliminado = false;
            return dEvento.Registrar(evento);
        }
        public String EliminarLogico(Evento evento)
        {
            return dEvento.EliminarLogico(evento);
        }
        public String Modificar(Evento evento)
        {
            return dEvento.Modificar(evento);
        }
    }
}
