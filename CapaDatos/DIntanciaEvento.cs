using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DIntanciaEvento
    {
        public List<InstanciaEvento> ListarTodo()
        {
            List<InstanciaEvento> instanciaEventos = new List<InstanciaEvento>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    instanciaEventos = context.InstanciaEvento.ToList();
                }
                return instanciaEventos;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return instanciaEventos;

            }
        }
        public String Registrar(InstanciaEvento instanciaEvento)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    context.InstanciaEvento.Add(instanciaEvento);
                    context.SaveChanges();
                }
                return "Registro Exitosamente";
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }


        }
        public String Eliminar(InstanciaEvento instanciaEvento)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    InstanciaEvento instanciaEventoTemp = context.InstanciaEvento.Find(instanciaEvento.instanciaID);
                    context.InstanciaEvento.Remove(instanciaEventoTemp);
                    context.SaveChanges();

                }
                return "Eliminado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public String Modificar(InstanciaEvento instanciaEvento)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    InstanciaEvento instanciaEventoTemp = context.InstanciaEvento.Find(instanciaEvento.instanciaID);
                    instanciaEventoTemp.fechaHoraInicio=instanciaEvento.fechaHoraInicio;
                    instanciaEventoTemp.fechaHoraFin = instanciaEvento.fechaHoraFin;
                    instanciaEventoTemp.cuposTotal = instanciaEvento.cuposTotal;
                    instanciaEventoTemp.estadoPublicacion = instanciaEvento.estadoPublicacion;
                    instanciaEventoTemp.semestreAcademico = instanciaEvento.semestreAcademico;
                    instanciaEventoTemp.eventoID = instanciaEvento.eventoID;
                    instanciaEventoTemp.ambienteID = instanciaEvento.ambienteID;


                    context.SaveChanges();

                }
                return "Modificado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public List<InstanciaEvento> Filtro(String categoria)
        {
            List<InstanciaEvento> instanciaEventos = new List<InstanciaEvento>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    instanciaEventos = context.InstanciaEvento.Where(i=>i.Evento.Categoria.nombreCategoria.Equals(categoria)).ToList();
                }
                return instanciaEventos;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return instanciaEventos;

            }
        }
        public List<InstanciaEvento> ListarParaReporte2(int idSede, string semestre)
        {
            List<InstanciaEvento> instancias = new List<InstanciaEvento>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    instancias = context.InstanciaEvento
                        .Include("Evento.Categoria")
                        .Include("Inscripcion")
                        .Include("Ambiente")
                        .Where(i => i.Ambiente.sedeID == idSede && i.semestreAcademico == semestre)
                        .ToList();
                }
                return instancias;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return instancias;
            }
        }
    }
}
