using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DEvento
    {
        public List<Evento> ListarTodo()
        {
            List<Evento> eventos = new List<Evento>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    eventos = context.Evento
                        .Where(e => e.Eliminado == false)
                        .ToList();
                }
                return eventos;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return eventos;

            }
        }
        public String Registrar(Evento evento)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    context.Evento.Add(evento);
                    context.SaveChanges();
                }
                return "Registro Exitosamente";
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }


        }
        public String EliminarLogico(Evento evento)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    Evento eventoTemp = context.Evento.Find(evento.eventoID);
                    eventoTemp.Eliminado = true;
                    context.SaveChanges();

                }
                return "Eliminado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public String Modificar(Evento evento)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    Evento eventoTemp = context.Evento.Find(evento.eventoID);
                    eventoTemp.tituloPrincipal = evento.tituloPrincipal;
                    eventoTemp.descripcionEvento= evento.descripcionEvento;
                    eventoTemp.categoriaID= evento.categoriaID;
                    eventoTemp.ponenteID = evento.ponenteID;
                    
                    context.SaveChanges();

                }
                return "Modificado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
