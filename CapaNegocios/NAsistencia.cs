using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NAsistencia
    {
        private DAsistencia dAsistencia=new DAsistencia();
        public List<Asistencia> ListarTodo(int ususarioid)
        {
            return dAsistencia.ListarTodo(ususarioid);
        }
        public String Registrar(Asistencia asistencia)
        {
            return dAsistencia.Registrar(asistencia);
        }
        public List<InstanciaEvento> ListarEventosParaFeedback(int usuarioid)
        {
            return dAsistencia.ListarEventosParaFeedback(usuarioid);
        }
        public Asistencia BuscarAsistencia(int usuarioid, int instanciaid)
        {
            return dAsistencia.BuscarAsistencia(usuarioid, instanciaid);
        }
        public List<Asistencia> ListarPorFiltros(int idSede, string semestre)
        {
            if (idSede <= 0 || string.IsNullOrEmpty(semestre))
            {
                return new List<Asistencia>();
            }
            return dAsistencia.ListarPorFiltros(idSede, semestre);
        }
    }
}
