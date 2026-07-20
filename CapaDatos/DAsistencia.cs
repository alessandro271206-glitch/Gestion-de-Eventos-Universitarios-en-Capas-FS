using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DAsistencia
    {

        public List<Asistencia> ListarTodo(int ususarioid)
        {
            List<Asistencia> asistencias = new List<Asistencia>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    asistencias = context.Asistencia.Where(i => i.Inscripcion.usuarioID.Equals(ususarioid)).ToList();
                }
                return asistencias;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return asistencias;

            }
        }
        public String Registrar(Asistencia asistencia)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    context.Asistencia.Add(asistencia);
                    context.SaveChanges();
                }
                return "Registro Exitosamente";
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }


        }
        public List<InstanciaEvento> ListarEventosParaFeedback(int usuarioid)
        {
            using (var context = new GestionEventosAcademicosEntities1())
            {
                return context.Asistencia
                              .Where(a => a.Inscripcion.usuarioID == usuarioid)
                              .Select(a => a.Inscripcion.InstanciaEvento)
                              .ToList();
            }
        }
        public Asistencia BuscarAsistencia(int usuarioid, int instanciaid)
        {
            using (var context = new GestionEventosAcademicosEntities1())
            {
                return context.Asistencia.FirstOrDefault(a =>
                    a.Inscripcion.usuarioID == usuarioid &&
                    a.Inscripcion.instanciaID == instanciaid);
            }
        }

        public List<Asistencia> ListarPorFiltros(int idSede, string semestre)
        {
            List<Asistencia> asistencias = new List<Asistencia>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    asistencias = context.Asistencia
                        .Include("Inscripcion.Usuario.Carrera")
                        .Include("Inscripcion.InstanciaEvento.Ambiente")
                        .Include("Inscripcion.InstanciaEvento.Evento.Categoria")
                        .Where(a => a.Inscripcion.InstanciaEvento.Ambiente.sedeID == idSede && a.Inscripcion.InstanciaEvento.semestreAcademico == semestre).ToList();
                }
                return asistencias;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return asistencias;
            }
        }
    }
}
