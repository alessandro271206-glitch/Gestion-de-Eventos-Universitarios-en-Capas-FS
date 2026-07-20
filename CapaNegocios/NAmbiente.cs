using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NAmbiente
    {
        private DAmbiente dAmbiente=new DAmbiente();
        public List<Ambiente> ListarTodo()
        {
            return dAmbiente.ListarTodo();
        }
        public String Registrar(Ambiente ambiente)
        {
            return dAmbiente.Registrar(ambiente);
        }
        public String EliminarLogico(Ambiente ambiente)
        {
            return dAmbiente.EliminarLogico(ambiente);
        }
        public String Modificar(Ambiente ambiente)
        {
            return dAmbiente.Modificar(ambiente);
        }
    }
}
