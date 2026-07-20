using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DEvaluacion
    {
        public List<Evaluacion> ListarTodo(int instanciaid)
        {
            List<Evaluacion> evaluaciones = new List<Evaluacion>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    evaluaciones = context.Evaluacion.Where(e => e.Asistencia.Inscripcion.InstanciaEvento.instanciaID.Equals(instanciaid)).ToList();
                }
                return evaluaciones;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return evaluaciones;

            }
        }
        public String Registrar(Evaluacion evaluacion)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    context.Evaluacion.Add(evaluacion);
                    context.SaveChanges();
                }
                return "Registro Exitosamente";
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }
        }
        public List<object> ListarPromediosPorCategoria(int idSede, string semestre)
        {
            using (var context = new GestionEventosAcademicosEntities1())
            {
                var query = context.Evaluacion
                    .Where(e => e.Asistencia.Inscripcion.InstanciaEvento.Ambiente.sedeID == idSede &&
                                e.Asistencia.Inscripcion.InstanciaEvento.semestreAcademico == semestre)
                    .GroupBy(e => e.Asistencia.Inscripcion.InstanciaEvento.Evento.Categoria.nombreCategoria)
                    .Select(g => new {
                        Categoria = g.Key,
                        Promedio = g.Average(e => (double)e.calificacionEstrella)
                    })
                    .ToList() // <- aquí se ejecuta la consulta SQL (esto sí lo soporta EF)
                    .Select(x => new Dictionary<string, object>
                    {
                { "Categoria", x.Categoria },
                { "Promedio", x.Promedio }
                    })
                    .ToList<object>(); // <- esto ya es en memoria, no toca la base de datos

                return query;
            }
        }
    }
}
