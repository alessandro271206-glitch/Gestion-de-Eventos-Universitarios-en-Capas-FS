using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NEvaluacion
    {
        private DEvaluacion devaluacion=new DEvaluacion();
        public List<Evaluacion> ListarTodo(int instanciaid)
        {
            return devaluacion.ListarTodo(instanciaid);
        }
        public String Registrar(Evaluacion evaluacion)
        {
            return devaluacion.Registrar(evaluacion);
        }

        public List<object> ListarPromediosPorCategoria(int idSede, string semestre)
        {
            // Validación defensiva
            if (idSede <= 0 || string.IsNullOrEmpty(semestre))
            {
                return new List<object>();
            }
            return devaluacion.ListarPromediosPorCategoria(idSede, semestre);
        }
    }
}
