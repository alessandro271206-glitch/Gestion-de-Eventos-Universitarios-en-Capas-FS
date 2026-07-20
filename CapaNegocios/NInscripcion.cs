using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class NInscripcion
    {
        private DInscripcion dInscripcion = new DInscripcion();
        public List<Inscripcion> ListarTodo(int ususarioid)
        {
            return dInscripcion.ListarTodo(ususarioid);
        }
        public String Registrar(Inscripcion inscripcion)
        {
            inscripcion.estadoInscripcion = "Confirmada";
            return dInscripcion.Registrar(inscripcion);
        }
        public String Eliminar(Inscripcion inscripcion)
        {
            return dInscripcion.Eliminar(inscripcion);
        }
        public List<Inscripcion> ListarPorFiltros(int idSede, string semestre)
        {
            // Validación para evitar consultas inválidas a la BD
            if (idSede <= 0 || string.IsNullOrEmpty(semestre))
            {
                return new List<Inscripcion>();
            }

            return dInscripcion.ListarPorFiltros(idSede, semestre);
        }
    }
}
