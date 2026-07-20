using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NIntanciaEvento
    {
        private DIntanciaEvento dIntancia=new DIntanciaEvento();
        public List<InstanciaEvento> ListarTodo()
        {
            return dIntancia.ListarTodo();
        }
        public String Registrar(InstanciaEvento instanciaEvento)
        {
            return dIntancia.Registrar(instanciaEvento);
        }
        public String Eliminar(InstanciaEvento instanciaEvento)
        {
            return dIntancia.Eliminar(instanciaEvento);
        }
        public String Modificar(InstanciaEvento instanciaEvento)
        {
            return dIntancia.Modificar(instanciaEvento);
        }
        public List<InstanciaEvento> Filtro(String categoria)
        {
            return dIntancia.Filtro(categoria);
        }
        public List<InstanciaEvento> ListarParaReporte2(int idSede, string semestre)
        {
            if (idSede <= 0 || string.IsNullOrEmpty(semestre))
            {
                return new List<InstanciaEvento>();
            }
            return dIntancia.ListarParaReporte2(idSede, semestre);
        }
    }
}
