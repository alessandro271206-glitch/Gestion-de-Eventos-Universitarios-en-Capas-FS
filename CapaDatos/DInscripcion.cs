using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DInscripcion
    {
        public List<Inscripcion> ListarTodo(int ususarioid)
        {
            List<Inscripcion> inscripciones = new List<Inscripcion>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    inscripciones = context.Inscripcion.Where(i=>i.usuarioID.Equals(ususarioid)).Where(i=>i.estadoInscripcion.Equals("Confirmada")).ToList();
                }
                return inscripciones;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return inscripciones;

            }
        }
        public String Registrar(Inscripcion inscripcion)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    context.Inscripcion.Add(inscripcion);

                    context.SaveChanges();
                    InstanciaEvento instancia = context.InstanciaEvento.Find(inscripcion.instanciaID);

                    instancia.cuposOcupados = context.Inscripcion
                        .Count(i => i.instanciaID == inscripcion.instanciaID &&
                                    i.estadoInscripcion == "Confirmada");

                    context.SaveChanges();
                }
                return "Registro Exitosamente";
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }


        }
        public String Eliminar(Inscripcion inscripcion)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    Inscripcion inscripcionTemp = context.Inscripcion.Find(inscripcion.inscripcionID);
                    inscripcionTemp.estadoInscripcion ="Cancelada";
                    context.SaveChanges();
                    InstanciaEvento instancia = context.InstanciaEvento.Find(inscripcionTemp.instanciaID);

                    instancia.cuposOcupados = context.Inscripcion
                        .Count(i => i.instanciaID == inscripcionTemp.instanciaID &&
                                    i.estadoInscripcion == "Confirmada");

                    context.SaveChanges();

                }
                return "Eliminado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Inscripcion> ListarPorFiltros(int idSede, string semestre)
        {
            List<Inscripcion> lista = new List<Inscripcion>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    lista = context.Inscripcion
                        .Include("InstanciaEvento.Ambiente")
                        .Include("InstanciaEvento.Evento")
                        .Where(i => i.InstanciaEvento.Ambiente.sedeID == idSede &&
                                    i.InstanciaEvento.semestreAcademico == semestre)
                        .ToList();
                }
                return lista;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return lista;
            }
        }
    }
}
